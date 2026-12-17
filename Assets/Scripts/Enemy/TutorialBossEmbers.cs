using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class TutorialBossEmbers : MonoBehaviour
{
    [Header("포효 순간의 잔불")]
    [Tooltip("포효 시작부터 등을 펴기까지 걸리는 시간(초)")]
    [SerializeField, Min(0f)] private float burstDelay = 1.42f;
    [SerializeField, Min(0)] private int burstCount = 32;
    [SerializeField, Min(0f)] private float burstSize = 0.26f;
    [SerializeField] private Color burstColor = new(0.72f, 0.34f, 1f, 0.95f);

    private ParticleSystem _embers;
    private TutorialBossAttack _attack;
    private EnemyController _enemy;

    private void Awake()
    {
        _embers = GetComponent<ParticleSystem>();
        _attack = GetComponentInParent<TutorialBossAttack>();
        _enemy = GetComponentInParent<EnemyController>();
    }

    private void OnEnable()
    {
        _attack.OnMotion += HandleMotion;
        _enemy.OnDied += HandleDeath;
        _embers.Play(false);
    }

    private void OnDisable()
    {
        _attack.OnMotion -= HandleMotion;
        _enemy.OnDied -= HandleDeath;
        Extinguish();
    }

    private void HandleMotion(TutorialBossAttack.Motion motion, float duration)
    {
        if (motion == TutorialBossAttack.Motion.Enrage)
            StartCoroutine(Burst());
    }

    private IEnumerator Burst()
    {
        yield return new WaitForSeconds(burstDelay);
        _embers.Emit(new ParticleSystem.EmitParams
        {
            applyShapeToPosition = true,
            startSize = burstSize,
            startColor = burstColor
        }, burstCount);
    }

    private void HandleDeath(EnemyController enemy) => Extinguish();

    private void Extinguish()
    {
        StopAllCoroutines();
        _embers.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
