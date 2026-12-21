using UnityEngine;

public static class CameraShake
{
    private const float MinRadius = 0.1f;
    private const float MinAmplitude = 0.0001f;

    public static void Play(float amplitude, float duration)
    {
        if (amplitude < MinAmplitude || duration <= 0f)
            return;

        PlayerFollower follower = PlayerFollower.Instance;

        if (follower != null)
            follower.AddShake(amplitude, duration);
    }

    public static void PlayAt(Vector3 worldPosition, float amplitude, float radius, float duration)
    {
        PlayerFollower follower = PlayerFollower.Instance;

        if (follower == null)
            return;

        Vector3 difference = worldPosition - follower.FocusPosition;
        difference.y = 0f;
        float factor = Mathf.Clamp01(1f - difference.magnitude / Mathf.Max(MinRadius, radius));
        factor *= factor;

        if (factor <= 0f)
            return;

        Play(amplitude * factor, duration);
    }
}
