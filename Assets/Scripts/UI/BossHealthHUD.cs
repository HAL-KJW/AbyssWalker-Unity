using UnityEngine;
using UnityEngine.UI;

public class BossHealthHUD : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text bossName;
    [SerializeField] private BarUI bar;
    private EnemyHealth _health;

    private void OnEnable()
    {
        panel.SetActive(false);
        EnemyController.OnBossSpawned += Show;
        EnemyController.OnBossRemoved += HandleRemoved;
    }

    private void Start() => GameManager.Instance.OnStateChanged += HandleState;

    private void OnDisable()
    {
        EnemyController.OnBossSpawned -= Show;
        EnemyController.OnBossRemoved -= HandleRemoved;
        Unbind();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleState;
    }

    private void Show(EnemyHealth health, string title)
    {
        Unbind();
        _health = health;
        _health.OnHealthChanged += Refresh;
        bossName.text = title;
        panel.SetActive(true);
        Refresh(health.CurrentHealth, health.MaxHealth);
    }

    private void Refresh(int current, int max)
    {
        bar.SetValue(current, max);
        if (current == 0) Hide();
    }

    private void HandleState(GameState state)
    {
        if (state == GameState.GameOver || state == GameState.Cleared) Hide();
    }

    private void HandleRemoved(EnemyHealth health)
    {
        if (health == _health) Hide();
    }

    private void Hide()
    {
        panel.SetActive(false);
        Unbind();
    }

    private void Unbind()
    {
        if (_health != null) _health.OnHealthChanged -= Refresh;
        _health = null;
    }
}
