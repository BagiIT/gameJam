public interface IEffectPlayable
{
    void PlayBurst(BurstEffectRequest request);
    void PlayAttached(AttachedEffectRequest request);
    void PlayLine(LineEffectRequest request);
}
