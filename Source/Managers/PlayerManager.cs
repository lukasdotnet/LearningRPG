using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using LearningRPG.Entities.Characters.Player;
using LearningRPG.Components.Animation;

namespace LearningRPG.Managers;

public static class PlayerManager
{
    private static List<Player> _players { get; } = [];

    public static void Update(GameTime gameTime)
    {
        foreach (Player player in _players)
        {
            player.Update(gameTime);
        }
    }

    public static void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        foreach (Player player in _players)
        {
            player.Draw(gameTime, spriteBatch);
        }
    }

    public static void Register(Player player)
    {
        if (_players.Contains(player)) return;

        _players.Add(player);
    }

    public static void Unregister(Player player)
    {
        if (!_players.Contains(player)) return;

        _players.Remove(player);
    }

    public static void RegisterAnimation(Player player, string name, Animation animation)
    {
        player.RegisterAnimation(name, animation); 
    }
}