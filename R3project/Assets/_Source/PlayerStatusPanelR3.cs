using System.Collections;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerStatusPanelR3 : MonoBehaviour
{
    [SerializeField] private PlayerStatusConfig config;

    [Header("Texts")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text manaText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text medkitsText;
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private TMP_Text warningText;

    [Header("Buttons")]
    [SerializeField] private Button healButton;
    [SerializeField] private Button castSpellButton;

    [Header("Debug Buttons")]
    [SerializeField] private Button damageButton;
    [SerializeField] private Button restoreManaButton;
    [SerializeField] private Button addCoinsButton;
    [SerializeField] private Button addMedkitButton;

    [Header("Panels")]
    [SerializeField] private GameObject warningObject;
    [SerializeField] private GameObject gameOverPanel;

    private PlayerStatusModel _model;
    private readonly CompositeDisposable _disposables = new();
    private Coroutine _cooldownCoroutine;

    private void Awake()
    {
        _model = new PlayerStatusModel(config);

        BindTexts();
        BindButtons();
        BindPanels();
        BindColors();
    }

    private void OnDestroy()
    {
        if (_cooldownCoroutine != null)
            StopCoroutine(_cooldownCoroutine);

        _disposables.Dispose();
        _model?.Dispose();

        if (healButton != null) healButton.onClick.RemoveAllListeners();
        if (castSpellButton != null) castSpellButton.onClick.RemoveAllListeners();
        if (damageButton != null) damageButton.onClick.RemoveAllListeners();
        if (restoreManaButton != null) restoreManaButton.onClick.RemoveAllListeners();
        if (addCoinsButton != null) addCoinsButton.onClick.RemoveAllListeners();
        if (addMedkitButton != null) addMedkitButton.onClick.RemoveAllListeners();
    }

    private void BindTexts()
    {
        if (hpText != null)
        {
            _model.Hp
                .Select(hp => $"HP: {hp}/{config.maxHp}")
                .Subscribe(value => hpText.text = value)
                .AddTo(_disposables);
        }

        if (manaText != null)
        {
            _model.Mana
                .Select(mana => $"Mana: {mana}/{config.maxMana}")
                .Subscribe(value => manaText.text = value)
                .AddTo(_disposables);
        }

        if (coinsText != null)
        {
            _model.Coins
                .Select(coins => $"Coins: {coins}")
                .Subscribe(value => coinsText.text = value)
                .AddTo(_disposables);
        }

        if (medkitsText != null)
        {
            _model.Medkits
                .Select(count => $"Medkits: {count}")
                .Subscribe(value => medkitsText.text = value)
                .AddTo(_disposables);
        }

        if (cooldownText != null)
        {
            _model.SpellCooldownRemainingSeconds
                .Select(seconds => seconds > config.minValue ? $"Cooldown: {seconds}s" : "Cooldown: Ready")
                .Subscribe(value => cooldownText.text = value)
                .AddTo(_disposables);
        }

        if (warningText != null)
        {
            _model.LowHpWarning
                .Select(show => show ? "Warning: Low HP" : string.Empty)
                .Subscribe(value => warningText.text = value)
                .AddTo(_disposables);
        }
    }

    private void BindButtons()
    {
        if (healButton != null)
        {
            _model.CanHeal
                .Subscribe(canHeal => healButton.interactable = canHeal)
                .AddTo(_disposables);

            healButton.onClick.AddListener(_model.Heal);
        }

        if (castSpellButton != null)
        {
            _model.CanCastSpell
                .Subscribe(canCast => castSpellButton.interactable = canCast)
                .AddTo(_disposables);

            castSpellButton.onClick.AddListener(OnCastSpellClicked);
        }

        if (damageButton != null)
            damageButton.onClick.AddListener(() => _model.Damage(config.debugDamageAmount));

        if (restoreManaButton != null)
            restoreManaButton.onClick.AddListener(() => _model.RestoreMana(config.debugManaRestoreAmount));

        if (addCoinsButton != null)
            addCoinsButton.onClick.AddListener(() => _model.AddCoins(config.debugCoinsGainAmount));

        if (addMedkitButton != null)
            addMedkitButton.onClick.AddListener(() => _model.AddMedkits(config.debugMedkitsGainAmount));
    }

    private void BindPanels()
    {
        if (warningObject != null)
        {
            _model.LowHpWarning
                .Subscribe(show => warningObject.SetActive(show))
                .AddTo(_disposables);
        }

        if (gameOverPanel != null)
        {
            _model.ShowGameOver
                .Subscribe(show => gameOverPanel.SetActive(show))
                .AddTo(_disposables);
        }
    }

    private void BindColors()
    {
        if (hpText != null)
        {
            _model.LowHpWarning
                .CombineLatest(_model.IsAlive, (warning, alive) =>
                {
                    if (!alive) return config.deadHpColor;
                    return warning ? config.lowHpColor : config.normalHpColor;
                })
                .Subscribe(color => hpText.color = color)
                .AddTo(_disposables);
        }

        if (manaText != null)
        {
            _model.Mana
                .Select(mana => mana < config.spellManaCost ? config.insufficientManaColor : config.normalManaColor)
                .Subscribe(color => manaText.color = color)
                .AddTo(_disposables);
        }
    }

    private void OnCastSpellClicked()
    {
        bool castSuccess = _model.CastSpell();
        if (!castSuccess)
            return;

        if (_cooldownCoroutine != null)
            StopCoroutine(_cooldownCoroutine);

        _cooldownCoroutine = StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        while (_model.SpellCooldownRemainingSeconds.Value > config.minValue)
        {
            yield return new WaitForSeconds(1f);
            _model.TickCooldown();
        }

        _cooldownCoroutine = null;
    }
}