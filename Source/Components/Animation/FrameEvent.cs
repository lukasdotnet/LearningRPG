namespace LearningRPG.Components.Animation;

public struct FrameEvent(float timestamp, int frameIndex)
{
    public float TimeStamp = timestamp;
    public int FrameIndex = frameIndex;
}