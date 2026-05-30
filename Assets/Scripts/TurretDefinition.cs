using UnityEngine;

[CreateAssetMenu(fileName = "TurretDefinition", menuName = "Factory/Turret Definition")]
public class TurretDefinition : BaseDefinition
{
    [Header("Combat")]
    public float Range = 5f;
    public int Damage = 1;
    public float FireCooldown = 1f;
    public float RotateSpeed = 360f;

    [Header("Ammo")]
    public ItemDefinition AmmoItem;
    public int AmmoPerShot = 1;
    public int DefaultLoadedAmmo = 0;
    public int MaxLoadedAmmo = 20;
    public bool AutoRefill = true;
    public int RefillAmountPerCycle = 5;
    public float RefillCooldown = 1f;

    [Header("Placement")]
    public int TurretPriority = 0;

    [Header("Optional")]
    public GameObject BuildingPrefab;
    public int CostToBuild;
}