using System.Collections.Generic;
using UnityEngine;

public static class WeightedRandom
{
    public static T Choose<T>(List<T> options, List<float> weights)
    {
        float total = 0f;
        foreach (float w in weights) total += w;

        float roll = Random.Range(0f, total);
        float cumulative = 0f;

        for (int i = 0; i < options.Count; i++)
        {
            cumulative += weights[i];
            if (roll <= cumulative)
                return options[i];
        }

        return options[options.Count - 1]; // safety net for float rounding
    }
}