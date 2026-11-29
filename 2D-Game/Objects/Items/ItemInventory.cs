
using System.Collections.Generic;
using System.Linq;
using _2D_Class;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _2D_Game
{
    public class ItemInventory
    {
        // Dictionary uses item name as the key, stores the item object + its amount
        public Dictionary<string, (IItem Item, int Amount)> items = new();

        private Room roomRef;
        private int selectedIndex = 0;
        private int totalSlots = 7;
        private double cooldownTimer = 0;

        private const double CooldownDuration = 0.2;

        public static ItemInventory instance = new ItemInventory();
        public static UseItemAnywhere useItemAnywhere = new UseItemAnywhere();

        public static ItemInventory Instance
        {
            get { return instance; }
        }

        public void Update(GameTime gameTime, Room room)
        {
            roomRef = room;

            if (cooldownTimer > 0)
            {
                cooldownTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            }
        }

        public void ItemUse()
        {
            useItemAnywhere.ItemUseHandling();
        }

        public void Next()
        {
            if (cooldownTimer > 0) return;

            selectedIndex = (selectedIndex + 1) % totalSlots;
            cooldownTimer = CooldownDuration;
        }

        public void Previous()
        {
            if (cooldownTimer > 0) return;

            selectedIndex = (selectedIndex - 1 + totalSlots) % totalSlots;
            cooldownTimer = CooldownDuration;
        }

        public int GetSelectedIndex() => selectedIndex;

        // Returns the item currently highlighted in the hotbar
        public IItem GetSelectedItem()
        {
            if (selectedIndex >= 0 && selectedIndex < items.Count)
            {
                return items.Values.ElementAt(selectedIndex).Item;
            }

            return null;
        }

        public void LoadContent(ContentManager content, Room room)
        {
            roomRef = room;
            items = new Dictionary<string, (IItem Item, int Amount)>();
        }

        // Adds an item or increases existing amount
        public void Add(IItem item, int amount)
        {
            if (item == null || amount <= 0)
                return;

            if (items.TryGetValue(item.Name, out var existing))
            {
                items[item.Name] = (existing.Item, existing.Amount + amount);
            }
            else
            {
                items.Add(item.Name, (item, amount));
            }
        }

        // Removes an item completely
        public void Remove(string item)
        {
            items.Remove(item);
        }

        // Changes the amount, removes if amount reaches zero
        public void ChangeValue(string item, int amount)
        {
            if (items.TryGetValue(item, out var existing))
            {
                int newAmount = existing.Amount + amount;

                if (newAmount > 0)
                {
                    items[item] = (existing.Item, newAmount);
                }
                else
                {
                    items.Remove(item);
                }
            }
        }

        public int GetItemCount(string item)
        {
            return items.TryGetValue(item, out var existing)
                ? existing.Amount
                : 0;
        }

        public List<IItem> GetKeys()
        {
            return items.Values.Select(x => x.Item).ToList();
        }

        public int GetItemAmount(IItem item)
        {
            if (item == null)
                return 0;

            return GetItemCount(item.Name);
        }

        public void RemoveFromWorld(WorldItem worldItem)
        {
            if (roomRef != null)
            {
                roomRef.Items.Remove(worldItem);
            }
        }
    }
}
