using Microsoft.Xna.Framework;
using System.Collections.Generic;

using LearningRPG.Components.Animation;

namespace LearningRPG.Interfaces;

public interface IAnimated
{
    public Dictionary<string, Animation> AnimationDictionary { get; }

    public float AnimationTimer { get; }
}