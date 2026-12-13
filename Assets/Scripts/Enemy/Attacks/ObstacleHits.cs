using System.Collections.Generic;
using UnityEngine;

/// <summary>플레이어 판정과 별개로 한 공격에 장애물마다 한 번만 피해를 준다.</summary>
internal sealed class ObstacleHits
{
    private static readonly Collider[] Buffer = new Collider[32];
    private static int _mask;
    private readonly HashSet<Collider> _hit = new();

    public void Begin()
    {
        if (_mask == 0) _mask = LayerMask.GetMask("Destructible");
        _hit.Clear();
    }

    public void Box(Vector3 center, Vector3 halfSize, Quaternion rotation, int damage)
    {
        int count = Physics.OverlapBoxNonAlloc(center, halfSize, Buffer, rotation, _mask, QueryTriggerInteraction.Ignore);
        Apply(count, damage);
    }

    public void Circle(Vector3 center, float radius, int damage)
    {
        int count = Physics.OverlapSphereNonAlloc(center, radius, Buffer, _mask, QueryTriggerInteraction.Ignore);
        Apply(count, damage);
    }

    private void Apply(int count, int damage)
    {
        for (int i = 0; i < count; i++)
        {
            var collider = Buffer[i];
            if (_hit.Add(collider) && collider.TryGetComponent(out DestructibleObstacle obstacle))
                obstacle.TakeDamage(damage);
        }
    }
}
