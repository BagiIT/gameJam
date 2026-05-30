using UnityEngine;

[CreateAssetMenu(menuName = "VFX/Effect Definition", fileName = "EffectDefinition")]
public class EffectDefinition : ScriptableObject
{
    public string effectId;
    public EffectPlaybackType playbackType = EffectPlaybackType.Burst;
    public GameObject prefab;
    [Min(1)] public int defaultPoolSize = 8;
    public bool collectionCheck = false;
    public bool expandable = true;
    [Min(0.05f)] public float fallbackReturnDelay = 1f;
}