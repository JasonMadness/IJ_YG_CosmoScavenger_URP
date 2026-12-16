using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class WaveEnemyComposition
{
    private const int ArchetypeCount = 4;
    private const float UsedRemainder = -1f;

    private static readonly EnemyArchetype[] Archetypes =
    {
        EnemyArchetype.Grunt,
        EnemyArchetype.Runner,
        EnemyArchetype.Brute,
        EnemyArchetype.Shooter
    };

    [SerializeField] private int _gruntWeight = 1;
    [SerializeField] private int _runnerWeight;
    [SerializeField] private int _bruteWeight;
    [SerializeField] private int _shooterWeight;

    public WaveEnemyComposition()
    {
    }

    public WaveEnemyComposition(int gruntWeight, int runnerWeight, int bruteWeight, int shooterWeight)
    {
        _gruntWeight = Mathf.Max(0, gruntWeight);
        _runnerWeight = Mathf.Max(0, runnerWeight);
        _bruteWeight = Mathf.Max(0, bruteWeight);
        _shooterWeight = Mathf.Max(0, shooterWeight);
    }

    public static WaveEnemyComposition Default => new WaveEnemyComposition();

    public void BuildSpawnOrder(int total, List<EnemyArchetype> result)
    {
        if (result == null)
            return;

        result.Clear();

        if (total <= 0)
            return;

        int[] weights = GetWeights();
        int totalWeight = 0;

        for (int i = 0; i < weights.Length; i++)
            totalWeight += weights[i];

        if (totalWeight <= 0)
        {
            Add(result, EnemyArchetype.Grunt, total);
            return;
        }

        int[] counts = DistributeCounts(weights, total, totalWeight);

        for (int i = 0; i < counts.Length; i++)
            Add(result, Archetypes[i], counts[i]);

        Shuffle(result);
    }

    private static int[] DistributeCounts(int[] weights, int total, int totalWeight)
    {
        int[] counts = new int[ArchetypeCount];
        float[] remainders = new float[ArchetypeCount];
        int assigned = 0;

        for (int i = 0; i < ArchetypeCount; i++)
        {
            float exact = (float)total * weights[i] / totalWeight;
            counts[i] = Mathf.FloorToInt(exact);
            remainders[i] = exact - counts[i];
            assigned += counts[i];
        }

        int remainder = total - assigned;

        while (remainder > 0)
        {
            int bestIndex = -1;

            for (int i = 0; i < ArchetypeCount; i++)
            {
                if (remainders[i] < 0f)
                    continue;

                if (bestIndex < 0 || remainders[i] > remainders[bestIndex])
                    bestIndex = i;
            }

            if (bestIndex < 0)
                bestIndex = FirstPositiveWeightIndex(weights);

            if (bestIndex < 0)
                break;

            counts[bestIndex]++;
            remainders[bestIndex] = UsedRemainder;
            remainder--;
        }

        return counts;
    }

    private static int FirstPositiveWeightIndex(int[] weights)
    {
        for (int i = 0; i < weights.Length; i++)
        {
            if (weights[i] > 0)
                return i;
        }

        return -1;
    }

    private static void Add(List<EnemyArchetype> result, EnemyArchetype archetype, int count)
    {
        for (int i = 0; i < count; i++)
            result.Add(archetype);
    }

    private static void Shuffle(List<EnemyArchetype> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            EnemyArchetype temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    private int[] GetWeights()
    {
        return new[]
        {
            Mathf.Max(0, _gruntWeight),
            Mathf.Max(0, _runnerWeight),
            Mathf.Max(0, _bruteWeight),
            Mathf.Max(0, _shooterWeight)
        };
    }
}
