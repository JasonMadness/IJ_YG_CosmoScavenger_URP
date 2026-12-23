Shader "Sci-Fi Space Station/PBR Basic" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_Glossiness ("Smoothness", Range(0,2)) = 1.0

		_Metallic ("Metallic", Range(0,1)) = 0.0
		_MetallicGlossMap("Metallic (RGB) Gloss (A)", 2D) = "black" {}

		_OcclusionStrength("Occlusion Strength", Range(0.0, 1.0)) = 1.0

		_EmissionColor("Emission Color", Color) = (1,1,1,1)
		_EmissionMap("Emissive", 2D) = "black" {}
		_EmissionFactor("Emissive Factor", Float) = 1.0

		_BumpScale("Normal Factor", Float) = 1.0
		_BumpMap("Normal Map", 2D) = "bump" {}

		//Colormask Values
		_ColorMask("Color Mask  (RGB)", 2D) = "black" {}
		_MaskedColorA ("Masked Color 1 (R)", Color) = (1,0,0,1)
		_MaskedColorB ("Masked Color 2 (G)", Color) = (0,1,0,1)
		_MaskedColorC ("Masked Color 3 (B)", Color) = (0,0,1,1)
	}

	SubShader {
		Tags {
			"RenderType" = "Opaque"
			"RenderPipeline" = "UniversalPipeline"
			"UniversalMaterialType" = "Lit"
			"IgnoreProjector" = "True"
			"Queue" = "Geometry"
		}
		LOD 200

		// ------------------------------------------------------------------
		// Forward pass (URP)
		// ------------------------------------------------------------------
		Pass {
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForward" }

			ZWrite On
			Cull Back

			HLSLPROGRAM
			#pragma target 3.0

			#pragma vertex vert
			#pragma fragment frag

			// Universal Pipeline keywords
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION

			// Unity defined keywords
			#pragma multi_compile_fog

			// GPU instancing
			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "SpaceStation_PBR_BasicInput.hlsl"

			struct Attributes {
				float4 positionOS : POSITION;
				float3 normalOS   : NORMAL;
				float4 tangentOS  : TANGENT;
				float2 uv         : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings {
				float4 positionCS : SV_POSITION;
				float2 uv         : TEXCOORD0;
				float3 positionWS : TEXCOORD1;
				half3  normalWS   : TEXCOORD2;
				half4  tangentWS  : TEXCOORD3;
				half   fogFactor  : TEXCOORD4;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			Varyings vert(Attributes input) {
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);

				VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
				VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);

				output.positionCS = positionInputs.positionCS;
				output.positionWS = positionInputs.positionWS;
				output.normalWS = normalInputs.normalWS;
				output.tangentWS = half4(normalInputs.tangentWS, input.tangentOS.w * GetOddNegativeScale());
				output.uv = input.uv;
				output.fogFactor = ComputeFogFactor(positionInputs.positionCS.z);
				return output;
			}

			half4 frag(Varyings input) : SV_Target {
				UNITY_SETUP_INSTANCE_ID(input);

				float2 uv = input.uv;

				// Albedo with color mask recoloring
				half4 albedo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * _Color;

				half4 colorMask = SAMPLE_TEXTURE2D(_ColorMask, sampler_ColorMask, uv);
				half3 finalMaskedColors = (_MaskedColorA.rgb * colorMask.r)
					+ (_MaskedColorB.rgb * colorMask.g)
					+ (albedo.rgb * _MaskedColorC.rgb * colorMask.b);
				albedo.rgb = lerp(albedo.rgb, finalMaskedColors, colorMask.r + colorMask.g + colorMask.b);

				// Metallic / smoothness / occlusion
				half4 metallicGloss = SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, uv);
				half metallic = _Metallic * metallicGloss.r;
				half smoothness = _Glossiness * metallicGloss.a;
				half occlusion = lerp(1.0h, metallicGloss.b, _OcclusionStrength);

				// Normal map
				half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);
				float sgn = input.tangentWS.w;
				float3 bitangent = sgn * cross(input.normalWS.xyz, input.tangentWS.xyz);
				half3x3 tangentToWorld = half3x3(input.tangentWS.xyz, bitangent, input.normalWS.xyz);

				// Emission
				half3 emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, uv).rgb
					* _EmissionColor.rgb * _EmissionFactor;

				InputData inputData = (InputData)0;
				inputData.positionWS = input.positionWS;
				inputData.positionCS = input.positionCS;
				inputData.normalWS = TransformTangentToWorld(normalTS, tangentToWorld);
				inputData.normalWS = NormalizeNormalPerPixel(inputData.normalWS);
				inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
				inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
				inputData.fogCoord = input.fogFactor;
				inputData.vertexLighting = half3(0, 0, 0);
				inputData.bakedGI = SampleSH(inputData.normalWS);
				inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
				inputData.shadowMask = half4(1, 1, 1, 1);

				SurfaceData surfaceData = (SurfaceData)0;
				surfaceData.albedo = albedo.rgb;
				surfaceData.metallic = metallic;
				surfaceData.specular = half3(0, 0, 0);
				surfaceData.smoothness = smoothness;
				surfaceData.normalTS = normalTS;
				surfaceData.emission = emission;
				surfaceData.occlusion = occlusion;
				surfaceData.alpha = 1.0h;

				half4 color = UniversalFragmentPBR(inputData, surfaceData);
				color.rgb = MixFog(color.rgb, inputData.fogCoord);
				color.a = 1.0h;
				return color;
			}
			ENDHLSL
		}

		// ------------------------------------------------------------------
		// Shadow caster pass
		// ------------------------------------------------------------------
		Pass {
			Name "ShadowCaster"
			Tags { "LightMode" = "ShadowCaster" }

			ZWrite On
			ZTest LEqual
			ColorMask 0
			Cull Back

			HLSLPROGRAM
			#pragma target 3.0

			#pragma vertex ShadowVert
			#pragma fragment ShadowFrag

			#pragma multi_compile_instancing
			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
			#include "SpaceStation_PBR_BasicInput.hlsl"

			float3 _LightDirection;
			float3 _LightPosition;

			struct ShadowAttributes {
				float4 positionOS : POSITION;
				float3 normalOS   : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct ShadowVaryings {
				float4 positionCS : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			ShadowVaryings ShadowVert(ShadowAttributes input) {
				ShadowVaryings output = (ShadowVaryings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);

				float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
				float3 normalWS = TransformObjectToWorldNormal(input.normalOS);

				#if _CASTING_PUNCTUAL_LIGHT_SHADOW
					float3 lightDirectionWS = normalize(_LightPosition - positionWS);
				#else
					float3 lightDirectionWS = _LightDirection;
				#endif

				float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));

				#if UNITY_REVERSED_Z
					positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
				#else
					positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
				#endif

				output.positionCS = positionCS;
				return output;
			}

			half4 ShadowFrag(ShadowVaryings input) : SV_TARGET {
				UNITY_SETUP_INSTANCE_ID(input);
				return 0;
			}
			ENDHLSL
		}

		// ------------------------------------------------------------------
		// Depth only pass
		// ------------------------------------------------------------------
		Pass {
			Name "DepthOnly"
			Tags { "LightMode" = "DepthOnly" }

			ZWrite On
			ColorMask R
			Cull Back

			HLSLPROGRAM
			#pragma target 3.0

			#pragma vertex DepthOnlyVert
			#pragma fragment DepthOnlyFrag

			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "SpaceStation_PBR_BasicInput.hlsl"

			struct DepthAttributes {
				float4 positionOS : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct DepthVaryings {
				float4 positionCS : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			DepthVaryings DepthOnlyVert(DepthAttributes input) {
				DepthVaryings output = (DepthVaryings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);

				output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
				return output;
			}

			half DepthOnlyFrag(DepthVaryings input) : SV_TARGET {
				UNITY_SETUP_INSTANCE_ID(input);
				return input.positionCS.z;
			}
			ENDHLSL
		}

		// ------------------------------------------------------------------
		// Depth + normals pass (used by SSAO / decals / depth-normals texture)
		// ------------------------------------------------------------------
		Pass {
			Name "DepthNormals"
			Tags { "LightMode" = "DepthNormals" }

			ZWrite On
			Cull Back

			HLSLPROGRAM
			#pragma target 3.0

			#pragma vertex DepthNormalsVert
			#pragma fragment DepthNormalsFrag

			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
			#include "SpaceStation_PBR_BasicInput.hlsl"

			struct DepthNormalsAttributes {
				float4 positionOS : POSITION;
				float3 normalOS   : NORMAL;
				float4 tangentOS  : TANGENT;
				float2 uv         : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct DepthNormalsVaryings {
				float4 positionCS : SV_POSITION;
				half3  normalWS   : TEXCOORD0;
				half4  tangentWS  : TEXCOORD1;
				float2 uv         : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			DepthNormalsVaryings DepthNormalsVert(DepthNormalsAttributes input) {
				DepthNormalsVaryings output = (DepthNormalsVaryings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);

				output.positionCS = TransformObjectToHClip(input.positionOS.xyz);

				VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);
				output.normalWS = NormalizeNormalPerVertex(normalInputs.normalWS);
				output.tangentWS = half4(NormalizeNormalPerVertex(normalInputs.tangentWS), input.tangentOS.w * GetOddNegativeScale());
				output.uv = input.uv;
				return output;
			}

			half4 DepthNormalsFrag(DepthNormalsVaryings input) : SV_TARGET {
				UNITY_SETUP_INSTANCE_ID(input);

				half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
				float sgn = input.tangentWS.w;
				float3 bitangent = sgn * cross(input.normalWS.xyz, input.tangentWS.xyz);
				half3x3 tangentToWorld = half3x3(input.tangentWS.xyz, bitangent, input.normalWS.xyz);

				float3 normalWS = NormalizeNormalPerPixel(TransformTangentToWorld(normalTS, tangentToWorld));
				return half4(normalWS, 0.0);
			}
			ENDHLSL
		}
	}

	FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
