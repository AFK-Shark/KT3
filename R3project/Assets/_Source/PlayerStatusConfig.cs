using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatusConfig", menuName = "R3/Player Status Config")]
public sealed class PlayerStatusConfig : ScriptableObject
{
    [Header("Start Values")]
    [Min(0)] public int startHp = 100;
    [Min(0)] public int startMana = 60;
    [Min(0)] public int startCoins = 0;
    [Min(0)] public int startMedkits = 2;

    [Header("Limits")]
    [Min(1)] public int maxHp = 100;
    [Min(1)] public int maxMana = 100;
    [Min(0)] public int minValue = 0;

    [Header("Thresholds")]
    [Range(0f, 1f)] public float lowHpFraction = 0.25f;
    [Min(0)] public int deathHpThreshold = 0;

    [Header("Heal")]
    [Min(1)] public int healAmount = 25;
    [Min(1)] public int medkitsPerHeal = 1;

    [Header("Spell")]
    [Min(1)] public int spellManaCost = 20;
    [Min(1)] public int spellCooldownSeconds = 5;
    [Min(0)] public int spellCoinReward = 10;
    [Min(0)] public int spellHpCost = 10;

    [Header("Debug Actions")]
    [Min(1)] public int debugDamageAmount = 15;
    [Min(1)] public int debugManaRestoreAmount = 25;
    [Min(1)] public int debugCoinsGainAmount = 5;
    [Min(1)] public int debugMedkitsGainAmount = 1;

    [Header("Colors")]
    public Color normalHpColor = Color.white;
    public Color lowHpColor = Color.yellow;
    public Color deadHpColor = Color.red;
    public Color normalManaColor = Color.white;
    public Color insufficientManaColor = new Color(1f, 0.55f, 0.55f);
}