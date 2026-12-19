using LearningRPG.Components;

namespace LearningRPG.Interfaces;

public interface IPhysicalParent
{
    public CoordinateFrame2D GlobalFrame { get; }
}