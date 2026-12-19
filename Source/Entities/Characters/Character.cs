using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using LearningRPG.Components;
using LearningRPG.Interfaces;

namespace LearningRPG.Entities.Characters;

public abstract class Character : Entity, IPhysicalParent
{
    public int Level { get; protected set; }
    public int MaxLevel { get; protected set; }
    public int Health { get; protected set; }
    public int MaxHealth => Level * 100;
    public int BaseHealthRegenRate => (int)Math.Ceiling(MaxHealth / 10.0);
    public int Experience { get; protected set; } = 0;
    public int ExperienceToLevelUp => Level * (Level + 1);
    public bool IsAlive => Health != 0;
    public CoordinateFrame2D LocalFrame =
        new(Vector2.Zero, Vector2.UnitX);
    public float Velocity = 300f;
    public CoordinateFrame2D GlobalFrame
    {
        get
        {
            IPhysicalParent physicalParent = (IPhysicalParent)Parent;
            CoordinateFrame2D parentFrame = physicalParent.GlobalFrame;
            return new CoordinateFrame2D(
                parentFrame.TransformPoint(LocalFrame.Position),
                parentFrame.TransformDirection(LocalFrame.LookVector2D)
            );
        }
    }

    public Character(int maxLevel, IPhysicalParent parent, int startingLevel = 1)
        : base((Entity)parent)
    {
        MaxLevel = Math.Max(1, maxLevel);
        Level = Math.Clamp(startingLevel, 1, MaxLevel);
        Health = MaxHealth;
    }

    public bool TryLevelUp(out int levelUpQuantity)
    {
        levelUpQuantity = 0;
        while (Experience >= ExperienceToLevelUp)
        {
            Experience -= ExperienceToLevelUp;
            Level++;
            levelUpQuantity++;
        }

        if (Level == MaxLevel)
            Experience = 0;
        return levelUpQuantity > 0;
    }

    public bool TryGainExperience(int amount, out int levels)
    {
        levels = 0;
        if (amount <= 0 || Level >= MaxLevel)
            return false;

        Experience += amount;
        return TryLevelUp(out levels);
    }

    public void LoseHealth(int amount)
    {
        Health = Math.Max(0, Health - Math.Max(amount, 0));
    }

    public void GainHealth(int amount)
    {
        Health += Math.Clamp(amount, 0, MaxHealth - Health);
    }
}
