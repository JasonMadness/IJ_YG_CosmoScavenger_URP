using UnityEngine;

public static class DamageFlash
{
    private const float ReferenceDamage = 20f;
    private const float MinAlpha = 0.18f;
    private const float MaxAlpha = 0.5f;

    private static DamageFlashView _view;

    public static void Play(float damage)
    {
        if (_view == null)
        {
            GameObject viewObject = new GameObject("[DamageFlash]");
            Object.DontDestroyOnLoad(viewObject);
            _view = viewObject.AddComponent<DamageFlashView>();
            _view.Initialize();
        }

        float ratio = Mathf.Clamp01(damage / ReferenceDamage);
        _view.Play(Mathf.Lerp(MinAlpha, MaxAlpha, ratio));
    }
}
