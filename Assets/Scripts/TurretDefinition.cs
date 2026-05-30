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

    [Header("VFX")]
    public GameObject MuzzleFlashPrefab;
    public GameObject ImpactPrefab;
    public BulletTrailDefinition TrailDefinition;
    public Material BeamMaterial;
    public Gradient ShotColor;

    [Header("Audio")]
    public AudioClip FireSfx;
    public AudioClip ImpactSfx;
    
    
    [Header("Placement")]
    public int TurretPriority = 0;

    [Header("Optional")]
    public GameObject BuildingPrefab;
    public int CostToBuild;
}

[CreateAssetMenu(fileName = "BulletTrailDefinition", menuName = "Factory/Bullet Trail Definition")]
public class BulletTrailDefinition : ScriptableObject
{
    public Material TrailMaterial;
    public AnimationCurve WidthCurve;
    public Gradient Color;
    public float Duration = 0.1f;
    public float Speed = 40f;
    public float MinVertexDistance = 0.05f;
}