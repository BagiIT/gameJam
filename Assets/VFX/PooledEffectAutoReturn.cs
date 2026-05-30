using System.Collections;
using UnityEngine;

public class PooledEffectAutoReturn : MonoBehaviour
{
    private EffectService _owner;
    private EffectDefinition _definition;
    private GameObject _instance;
    private Coroutine _returnRoutine;

    public void Initialize(EffectService owner, EffectDefinition definition, GameObject instance)
    {
        _owner = owner;
        _definition = definition;
        _instance = instance;
    }

    public void ScheduleReturn(float delay)
    {
        CancelScheduledReturn();
        _returnRoutine = StartCoroutine(ReturnAfter(delay));
    }

    public void CancelScheduledReturn()
    {
        if (_returnRoutine != null)
        {
            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }
    }

    private IEnumerator ReturnAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        _owner.Release(_definition, _instance);
        _returnRoutine = null;
    }
}