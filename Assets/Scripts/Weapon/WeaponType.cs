/// <summary>
/// 무기 종류 (강화 카드 필터링, 런타임 스탯 구분용)
/// </summary>
public enum WeaponType
{
    Pistol,
    Rifle,
    Shotgun,
    Sniper,
    Dagger,
    Katana,
    Blunt,
    Knuckle
}

/// <summary>
/// 장착 슬롯 (총 1 + 근접 1 고정)
/// </summary>
public enum WeaponSlot
{
    Ranged,
    Melee
}

/// <summary>
/// 무기별 회피 방식 (손에 든 무기가 결정)
/// </summary>
public enum DodgeType
{
    Roll,
    Dash
}
