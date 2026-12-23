// 피해량·치명타와 별개로 공격마다 정하는 피격 반응
public enum HitStrength { Light, Heavy }

/// <summary>
/// 데미지 받을수 있는 오브젝트가 구현하는 인터페이스
/// </summary>
public interface IDamageable
{
    void TakeDamage(int damage, bool isCritical = false, HitStrength strength = HitStrength.Light);
}
