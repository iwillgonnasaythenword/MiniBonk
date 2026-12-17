using System;
using System.Collections.Generic;
using UnityEngine;

namespace MiniBonk.Core
{
    public enum UpgradeType
    {
        SwordDamage,
        AttackSpeed,
        MoveSpeed,
        MaxHealthAndHeal,
        PickupMagnet,
        AddOrbitOrb,
        SlashRadius
    }

    [Serializable]
    public class UpgradeOption
    {
        public UpgradeType type;
        public string title;
        public string description;
        public float value;
        public Color accentColor;
    }

    public static class UpgradeCatalog
    {
        private static readonly List<UpgradeOption> AllOptions = new List<UpgradeOption>
        {
            new UpgradeOption
            {
                type = UpgradeType.SwordDamage,
                title = "Sharp Blade",
                description = "+25% Sword Slash Damage",
                value = 0.25f,
                accentColor = new Color(1f, 0.36f, 0.25f)
            },
            new UpgradeOption
            {
                type = UpgradeType.AttackSpeed,
                title = "Quick Strikes",
                description = "+18% Attack Speed",
                value = 0.18f,
                accentColor = new Color(0.15f, 0.85f, 1f)
            },
            new UpgradeOption
            {
                type = UpgradeType.MoveSpeed,
                title = "Wind Scarf",
                description = "+12% Move Speed",
                value = 0.12f,
                accentColor = new Color(0.35f, 0.9f, 0.45f)
            },
            new UpgradeOption
            {
                type = UpgradeType.MaxHealthAndHeal,
                title = "Vital Heart",
                description = "+25 Max HP & Heal 35 HP",
                value = 25f,
                accentColor = new Color(0.95f, 0.25f, 0.45f)
            },
            new UpgradeOption
            {
                type = UpgradeType.PickupMagnet,
                title = "Crystal Magnet",
                description = "+1.8m Pickup Magnet Radius",
                value = 1.8f,
                accentColor = new Color(0.25f, 0.72f, 1f)
            },
            new UpgradeOption
            {
                type = UpgradeType.AddOrbitOrb,
                title = "Energy Orb",
                description = "+1 Orbiting Energy Orb",
                value = 1f,
                accentColor = new Color(0.15f, 0.95f, 0.85f)
            },
            new UpgradeOption
            {
                type = UpgradeType.SlashRadius,
                title = "Wide Crescent",
                description = "+20% Sword Slash Reach",
                value = 0.20f,
                accentColor = new Color(1f, 0.78f, 0.18f)
            }
        };

        public static List<UpgradeOption> PickRandomChoices(int count)
        {
            List<UpgradeOption> pool = new List<UpgradeOption>(AllOptions);
            List<UpgradeOption> result = new List<UpgradeOption>();

            for (int i = 0; i < count && pool.Count > 0; i++)
            {
                int idx = UnityEngine.Random.Range(0, pool.Count);
                result.Add(pool[idx]);
                pool.RemoveAt(idx);
            }

            return result;
        }
    }
}
