using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private const float TICK_TIMER_MAX = .2f;

    private int tick;
    private float tickTimer;

    public static Action<int> OnTick;
    public static Action<int> OnTick2;
    public static Action<int> OnTick3;
    public static Action<int> OnTick5;
    public static Action<int> OnTick10;

    private void Awake()
    {
        tick = 0;
        tickTimer = 0f;
    }

    private void Update()
    {
        if (MainBase.Instance != null && MainBase.Instance.CurrentState == State.GameOver)
            return;
        
        tickTimer += Time.deltaTime;

        while (tickTimer >= TICK_TIMER_MAX)
        {
            tickTimer -= TICK_TIMER_MAX;
            tick++;

            OnTick?.Invoke(tick);

            if (tick % 2 == 0)
                OnTick2?.Invoke(tick);

            if (tick % 3 == 0)
                OnTick3?.Invoke(tick);

            if (tick % 5 == 0)
                OnTick5?.Invoke(tick);

            if (tick % 10 == 0)
                OnTick10?.Invoke(tick);
        }
    }
}
