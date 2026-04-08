using System;
using R3;
using UnityEngine;

public sealed class PlayerStatusModel : IDisposable
{
    private readonly PlayerStatusConfig _config;

    private readonly ReadOnlyReactiveProperty<bool> _isAlive;
    private readonly ReadOnlyReactiveProperty<bool> _lowHpWarning;
    private readonly ReadOnlyReactiveProperty<bool> _showGameOver;
    private readonly ReadOnlyReactiveProperty<bool> _canHeal;
    private readonly ReadOnlyReactiveProperty<bool> _spellOnCooldown;
    private readonly ReadOnlyReactiveProperty<bool> _canCastSpell;

    public ReactiveProperty<int> Hp { get; }
    public ReactiveProperty<int> Mana { get; }
    public ReactiveProperty<int> Coins { get; }
    public ReactiveProperty<int> Medkits { get; }
    public ReactiveProperty<int> SpellCooldownRemainingSeconds { get; }

    public ReadOnlyReactiveProperty<bool> IsAlive => _isAlive;
    public ReadOnlyReactiveProperty<bool> LowHpWarning => _lowHpWarning;
    public ReadOnlyReactiveProperty<bool> ShowGameOver => _showGameOver;
    public ReadOnlyReactiveProperty<bool> CanHeal => _canHeal;
    public ReadOnlyReactiveProperty<bool> SpellOnCooldown => _spellOnCooldown;
    public ReadOnlyReactiveProperty<bool> CanCastSpell => _canCastSpell;

    public PlayerStatusModel(PlayerStatusConfig config)
    {
        _config = config;

        Hp = new ReactiveProperty<int>(config.startHp);
        Mana = new ReactiveProperty<int>(config.startMana);
        Coins = new ReactiveProperty<int>(config.startCoins);
        Medkits = new ReactiveProperty<int>(config.startMedkits);
        SpellCooldownRemainingSeconds = new ReactiveProperty<int>(config.minValue);

        _isAlive = Hp
            .Select(hp => hp > _config.deathHpThreshold)
            .ToReadOnlyReactiveProperty();

        _lowHpWarning = Hp
            .Select(hp =>
            {
                int lowHpBorder = Mathf.CeilToInt(_config.maxHp * _config.lowHpFraction);
                return hp > _config.deathHpThreshold && hp < lowHpBorder;
            })
            .ToReadOnlyReactiveProperty();

        _showGameOver = _isAlive
            .Select(alive => !alive)
            .ToReadOnlyReactiveProperty();

        _spellOnCooldown = SpellCooldownRemainingSeconds
            .Select(seconds => seconds > _config.minValue)
            .ToReadOnlyReactiveProperty();

        _canHeal = Hp
            .CombineLatest(Medkits, _isAlive, (hp, medkits, alive) =>
                alive &&
                medkits >= _config.medkitsPerHeal &&
                hp < _config.maxHp)
            .ToReadOnlyReactiveProperty();

        _canCastSpell = Mana
            .CombineLatest(_isAlive, _spellOnCooldown, (mana, alive, onCooldown) =>
                alive &&
                mana >= _config.spellManaCost &&
                !onCooldown)
            .ToReadOnlyReactiveProperty();
    }

    public void Damage(int amount)
    {
        if (!_isAlive.CurrentValue)
            return;

        int safeAmount = Mathf.Abs(amount);
        Hp.Value = Mathf.Clamp(Hp.Value - safeAmount, _config.minValue, _config.maxHp);
    }

    public void Heal()
    {
        if (!_canHeal.CurrentValue)
            return;

        Medkits.Value = Mathf.Max(_config.minValue, Medkits.Value - _config.medkitsPerHeal);
        Hp.Value = Mathf.Clamp(Hp.Value + _config.healAmount, _config.minValue, _config.maxHp);
    }

    public void RestoreMana(int amount)
    {
        int safeAmount = Mathf.Abs(amount);
        Mana.Value = Mathf.Clamp(Mana.Value + safeAmount, _config.minValue, _config.maxMana);
    }

    public void AddCoins(int amount)
    {
        int safeAmount = Mathf.Abs(amount);
        Coins.Value = Mathf.Max(_config.minValue, Coins.Value + safeAmount);
    }

    public void AddMedkits(int amount)
    {
        int safeAmount = Mathf.Abs(amount);
        Medkits.Value = Mathf.Max(_config.minValue, Medkits.Value + safeAmount);
    }

    public bool CastSpell()
    {
        if (!_canCastSpell.CurrentValue)
            return false;

        Mana.Value = Mathf.Clamp(Mana.Value - _config.spellManaCost, _config.minValue, _config.maxMana);
        Coins.Value = Mathf.Max(_config.minValue, Coins.Value + _config.spellCoinReward);
        Hp.Value = Mathf.Clamp(Hp.Value - _config.spellHpCost, _config.minValue, _config.maxHp);

        SpellCooldownRemainingSeconds.Value = _config.spellCooldownSeconds;
        return true;
    }

    public void TickCooldown()
    {
        if (SpellCooldownRemainingSeconds.Value <= _config.minValue)
            return;

        SpellCooldownRemainingSeconds.Value =
            Mathf.Max(_config.minValue, SpellCooldownRemainingSeconds.Value - 1);
    }

    public void ResetCooldown()
    {
        SpellCooldownRemainingSeconds.Value = _config.minValue;
    }

    public void Dispose()
    {
        Hp.Dispose();
        Mana.Dispose();
        Coins.Dispose();
        Medkits.Dispose();
        SpellCooldownRemainingSeconds.Dispose();

        _isAlive.Dispose();
        _lowHpWarning.Dispose();
        _showGameOver.Dispose();
        _canHeal.Dispose();
        _spellOnCooldown.Dispose();
        _canCastSpell.Dispose();
    }
}