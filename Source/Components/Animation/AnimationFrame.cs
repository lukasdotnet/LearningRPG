namespace LearningRPG.Components.Animation;

public class AnimationFrame(int index, int height, int width, bool transitionLerp)
{
    public int Index { get; private set; } = index;
    public int Height { get; private set; } = height;
    public int Width { get; private set; } = width;
    private float _durationInSeconds;
    public float DurationInSeconds { get
        {
            return _durationInSeconds;
        }
        private set
        {
            _durationInSeconds = value * 60;
        }}
    public bool TransitionLerp { get; private set; } = transitionLerp;

    public void SetAnimationDuration(float duration)
    {
        DurationInSeconds = duration;
    }
}