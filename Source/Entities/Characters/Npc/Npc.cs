using LearningRPG.Interfaces;
using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG.Entities.Characters.Npc;

public class Npc(int maxLevel, IPhysicalParent parent, int startingLevel = 1) : Character(maxLevel, parent, startingLevel)
{
    
}