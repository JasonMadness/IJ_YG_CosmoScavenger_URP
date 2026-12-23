#ifndef SPACESTATION_PBR_BASIC_INPUT_INCLUDED
#define SPACESTATION_PBR_BASIC_INPUT_INCLUDED

// NOTE: Keep this layout identical in every pass for SRP Batcher compatibility.
CBUFFER_START(UnityPerMaterial)
    float4 _Color;
    float4 _EmissionColor;
    float4 _MaskedColorA;
    float4 _MaskedColorB;
    float4 _MaskedColorC;
    float _Glossiness;
    float _Metallic;
    float _OcclusionStrength;
    float _EmissionFactor;
    float _BumpScale;
CBUFFER_END

TEXTURE2D(_MainTex);            SAMPLER(sampler_MainTex);
TEXTURE2D(_MetallicGlossMap);   SAMPLER(sampler_MetallicGlossMap);
TEXTURE2D(_EmissionMap);        SAMPLER(sampler_EmissionMap);
TEXTURE2D(_BumpMap);            SAMPLER(sampler_BumpMap);
TEXTURE2D(_ColorMask);          SAMPLER(sampler_ColorMask);

#endif // SPACESTATION_PBR_BASIC_INPUT_INCLUDED
