namespace LearningRPG.Components.Animation;

public class AnimationFrame(int index, int height, int width, float duration, bool transitionLerp)
{
    public int Index { get; private set; } = index;
    public int Height { get; private set; } = height;
    public int Width { get; private set; } = width;
    public float DurationInSeconds { get; private set; } = duration;
    public bool TransitionLerp { get; private set; } = transitionLerp;
}