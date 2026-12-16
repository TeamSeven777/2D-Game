using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace _2D_Game
{
    // Identifies a world item so it can be found again after a reload
    public readonly record struct WorldItemKey(Point Room, string Name, Vector2 Position);

    // Progress kept through a reset: logs, items, ammo, picked-up world items and explored map rooms
    public class GameProgress
    {
        private int logsInFire;
        private List<(IItem Item, int Amount)> items;
        private Dictionary<Tool, int> ammo;
        private HashSet<WorldItemKey> collectedWorldItems;
        private bool[,] visitedRooms;
        private List<Tuple<string,string>> scoreData;
        private TimeSpan stopwatch;

        private GameProgress() { }

        public static GameProgress Capture(Game1 game)
        {
            return new GameProgress
            {
                logsInFire = game.StateManager.LogsInFire,
                items = ItemInventory.Instance.items.Values.ToList(),
                ammo = WeaponInventory.Instance.GetKeys().ToDictionary(tool => tool, tool => WeaponInventory.Instance.GetAmmo(tool)),
                stopwatch = game.CurTime.Time,
                collectedWorldItems = game.roomManager.GetCollectedItemKeys(),
                visitedRooms = game.minimap.GetVisitedRooms(),
                scoreData = game.leaderboardData.GetData()
            };
        }

        // Call after the game reloads
        public void Restore(Game1 game)
        {
            game.StateManager.RestoreLogsInFire(logsInFire);

            foreach (var (item, amount) in items)
            {
                ItemInventory.Instance.Add(item, amount);
            }

            foreach (var (tool, count) in ammo)
            {
                if (WeaponInventory.Instance.HasKey(tool))
                {
                    WeaponInventory.Instance.SetAmmo(tool, count);
                }
            }

            game.roomManager.RemoveCollectedItems(collectedWorldItems);
            game.minimap.RestoreVisitedRooms(visitedRooms);
            game.leaderboardData.scores = scoreData;
            game.CurTime.Time = stopwatch;
        }
    }
}
