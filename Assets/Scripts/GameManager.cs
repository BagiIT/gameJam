using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private const float TICK_TIMER_MAX = .2f;

    private int tick;
    private float tickTimer;

    public static Action<int> OnTick;
    public static Action<int> OnTick5;
    private void Awake()
    {
        tick = 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tickTimer += Time.deltaTime;
        if (tickTimer >= TICK_TIMER_MAX)
        {
            tickTimer -= TICK_TIMER_MAX;
            tick++;
            if (OnTick != null)
            {
                OnTick?.Invoke(tick);
            }

            if (tick % 5 == 0)
            {
                OnTick5?.Invoke(tick);
            }
            
        }
    }
}
