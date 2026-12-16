using System;
using UnityEngine;

public class RewardedAdService : MonoBehaviour
{
    public const string UpgradeRerollPlacement = "upgrade_reroll";

    [SerializeField] private bool _simulateSuccess = true;

    public void ShowRewarded(string placementId, Action<bool> onCompleted)
    {
        Debug.Log($"[{nameof(RewardedAdService)}] Заглушка рекламы '{placementId}': {(_simulateSuccess ? "успех" : "отказ")}.");
        onCompleted?.Invoke(_simulateSuccess);
    }
}
