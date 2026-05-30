using UnityEngine;

public struct BurstEffectRequest
{
    public Vector3 Position;
    public Quaternion Rotation;
    public Transform Parent;
    public float? ReturnDelay;

    public BurstEffectRequest(Vector3 position, Quaternion rotation, Transform parent = null, float? returnDelay = null)
    {
        Position = position;
        Rotation = rotation;
        Parent = parent;
        ReturnDelay = returnDelay;
    }
}

public struct AttachedEffectRequest
{
    public Transform Parent;
    public Vector3 LocalPosition;
    public Quaternion LocalRotation;

    public AttachedEffectRequest(Transform parent, Vector3 localPosition, Quaternion localRotation)
    {
        Parent = parent;
        LocalPosition = localPosition;
        LocalRotation = localRotation;
    }
}

public struct LineEffectRequest
{
    public Vector3 Start;
    public Vector3 End;
    public Transform Parent;
    public float? ReturnDelay;

    public LineEffectRequest(Vector3 start, Vector3 end, Transform parent = null, float? returnDelay = null)
    {
        Start = start;
        End = end;
        Parent = parent;
        ReturnDelay = returnDelay;
    }
}