using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Systems.UI;
using Verdant.Tiles;

namespace Verdant.Items;

public class QuickItem
{
    /// <summary>Sets the defaults of an item to a basic item that places a block.</summary>
    /// <param name="i">Item to set the defaults of.</param>
    /// <param name="w">Width of the item.</param>
    /// <param name="h">Height of the item.</param>
    /// <param name="tile">Tile ID to place.</param>
    /// <param name="consumable">If the item is consumable. Defaults to true.</param>
    /// <param name="placeStyle">The placeStyle of the item. Defaults to -1, which skips setting it.</param>
    /// <param name="rarity">Rarity of the item. Defaults to <see cref="ItemRarityID.White"/>.</param>
    /// <param name="price">Price of the item.</param>
    public static void SetBlock(ModItem i, int w, int h, int tile, bool consumable = true, int placeStyle = -1, int rarity = ItemRarityID.White, int maxStack = -1, int createStyle = 0, bool autoReuse = true, int price = 0)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.createTile = tile;
        i.Item.placeStyle = createStyle;
        i.Item.useTurn = true;
        i.Item.autoReuse = autoReuse;
        i.Item.useAnimation = 15;
        i.Item.useTime = 10;
        i.Item.maxStack = maxStack == -1 ? Item.CommonMaxStack : maxStack;
        i.Item.useStyle = ItemUseStyleID.Swing;
        i.Item.consumable = consumable;
        i.Item.rare = rarity;
        i.Item.value = price;

        if (placeStyle != -1)
            i.Item.placeStyle = placeStyle;
    }

    /// <summary>Sets the defaults of an item to a basic item that places a wall.</summary>
    /// <param name="i">Item to set the defaults of.</param>
    /// <param name="w">Width of the item.</param>
    /// <param name="h">Height of the item.</param>
    /// <param name="wall">Wall ID to place.</param>
    /// <param name="consumable">If the item is consumable. Defaults to true.</param>
    public static void SetWall(ModItem i, int w, int h, int wall, bool consumable = true)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.createWall = wall;
        i.Item.useTurn = true;
        i.Item.autoReuse = true;
        i.Item.useAnimation = 15;
        i.Item.useTime = 7;
        i.Item.maxStack = Item.CommonMaxStack;
        i.Item.useStyle = ItemUseStyleID.Swing;
        i.Item.consumable = consumable;
    }

    public static void SetStaff(ModItem i, int w, int h, int shoot, int use, int damage, int mana, float speed = 5f, float kB = 2f, int rarity = 1)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.useAnimation = use;
        i.Item.useTime = use;
        i.Item.shootSpeed = speed;
        i.Item.knockBack = kB;
        i.Item.damage = damage;
        i.Item.shoot = shoot;
        i.Item.rare = rarity;
        i.Item.mana = mana;
        i.Item.noMelee = true;
        i.Item.useStyle = ItemUseStyleID.Swing;
        i.Item.DamageType = DamageClass.Magic;
    }

    public static void SetMinion(ModItem i, int w, int h, int shoot, int damage, int mana, int rarity = 1)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.useAnimation = 16;
        i.Item.useTime = 16;
        i.Item.shootSpeed = 0f;
        i.Item.knockBack = 1f;
        i.Item.damage = damage;
        i.Item.shoot = shoot;
        i.Item.rare = rarity;
        i.Item.mana = mana;
        i.Item.noMelee = true;
        i.Item.useStyle = ItemUseStyleID.Swing;
        i.Item.DamageType = DamageClass.Summon;
        i.Item.UseSound = SoundID.Item44;
    }

    /// <summary>
    /// Sets a ModItem to default to a critter item.
    /// </summary>
    /// <param name="i"></param>
    /// <param name="w"></param>
    /// <param name="h"></param>
    /// <param name="npcType"></param>
    /// <param name="rarity"></param>
    /// <param name="bait"></param>
    /// <param name="price">Price of the item. Defaults to 7 silver 50 copper.</param>
    public static void SetCritter(ModItem i, int w, int h, int npcType, int rarity = 0, int bait = 5, int price = -1)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.useAnimation = 16;
        i.Item.useTime = 16;
        i.Item.damage = 0;
        i.Item.rare = rarity;
        i.Item.maxStack = Item.CommonMaxStack;
        i.Item.noUseGraphic = true;
        i.Item.noMelee = false;
        i.Item.useStyle = ItemUseStyleID.Swing;
        i.Item.bait = bait;
        i.Item.makeNPC = (short)npcType;
        i.Item.autoReuse = true;
        i.Item.consumable = true;
        i.Item.value = price == -1 ? Item.buyPrice(silver: 7, copper: 50) : price;
    }

    public static void SetMaterial(ModItem i, int w, int h, int rarity = 0, int maxStack = 999, bool consumable = false, int value = 0, bool noUseGraphic = false)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.useAnimation = 16;
        i.Item.useTime = 16;
        i.Item.damage = 0;
        i.Item.rare = rarity;
        i.Item.maxStack = maxStack;
        i.Item.value = value;
        i.Item.noMelee = true;
        i.Item.noUseGraphic = noUseGraphic;
        i.Item.useStyle = ItemUseStyleID.Swing;
        i.Item.autoReuse = true;
        i.Item.consumable = consumable;
    }

    public static void SetFishingRod(ModItem i, int w, int h, int fish, int shoot, float shootSpeed, int rarity = 0)
    {
        i.Item.width = w;
        i.Item.height = h;
        i.Item.useAnimation = 16;
        i.Item.useTime = 16;
        i.Item.damage = 0;
        i.Item.knockBack = 0f;
        i.Item.rare = rarity;
        i.Item.maxStack = 1;
        i.Item.shootSpeed = shootSpeed;
        i.Item.shoot = shoot;
        i.Item.noMelee = true;
        i.Item.fishingPole = fish;
        i.Item.autoReuse = true;
        i.Item.consumable = false;
    }

    public static void SetLightPet(ModItem i, int w, int h, int rarity = 0)
    {
        i.Item.CloneDefaults(ItemID.ShadowOrb);
        i.Item.width = w;
        i.Item.height = h;
        i.Item.rare = rarity;
    }

    /// <summary>Adds a recipe to the mod given the following items and tiles.</summary>
    /// <param name="item">Item to use as a result.</param>
    /// <param name="mod">Mod to use to add to.</param>
    /// <param name="tile">Tile to use for crafting. -1 means no tile is used. Defaults to -1.</param>
    /// <param name="resultStack">Stack created with this crafting recipe. Defaults to 1.</param>
    /// <param name="ingredients">Ingredients to use. Formatted as a (int, int) pair.</param>
    public static void AddRecipe(ModItem item, int tile = -1, int resultStack = 1, params (int, int)[] ingredients)
    {
        if (ingredients.Length <= 0)
            throw new ArgumentException("Ingredents array is empty.", nameof(ingredients));

        Recipe r = Recipe.Create(item.Type, resultStack);
        for (int i = 0; i < ingredients.Length; ++i)
            r.AddIngredient(ingredients[i].Item1, ingredients[i].Item2);

        if (tile != -1) 
            r.AddTile(tile);
        r.Register();
    }

    /// <summary>Adds a recipe to the mod given the following items and tiles.</summary>
    /// <param name="id">Item ID to use as a result.</param>
    /// <param name="mod">Mod to use to add to.</param>
    /// <param name="tile">Tile to use for crafting. -1 means no tile is used. Defaults to -1.</param>
    /// <param name="resultStack">Stack created with this crafting recipe. Defaults to 1.</param>
    /// <param name="ingredients">Ingredients to use. Formatted as a (int, int) pair.</param>
    public static void AddRecipe(int id, int tile = -1, int resultStack = 1, params (int, int)[] ingredients)
    {
        if (ingredients.Length <= 0)
            throw new ArgumentException("Ingredents array is empty.", "ingredients");

        Recipe r = Recipe.Create(id, resultStack);
        for (int i = 0; i < ingredients.Length; ++i)
            r.AddIngredient(ingredients[i].Item1, ingredients[i].Item2);
        if (tile != -1) r.AddTile(tile);
        r.Register();
    }

    public static bool CanCritterSpawnCheck() => !Framing.GetTileSafely(Main.MouseWorld).HasTile || !Main.tileSolid[Framing.GetTileSafely(Main.MouseWorld).TileType];

    public static void ToggleBookUI(string title, float titleScale, object[] body)
    {
        if (ModContent.GetInstance<UISystem>().BookInterface.CurrentState is not null)
		{
            SoundEngine.PlaySound(SoundID.MenuClose);
            ModContent.GetInstance<UISystem>().BookInterface.SetState(null);
        }
        else
        {
            List<object> newBody = new();

            foreach (object item in body)
            {
                if (item is string text)
                {
                    string[] split = text.Split("\n");

                    Array.ForEach(split, x => newBody.Add(x));
                }
                else
                    newBody.Add(item);
            }

            body = newBody.ToArray();

            SoundEngine.PlaySound(SoundID.MenuOpen);
            ModContent.GetInstance<UISystem>().BookInterface.SetState(new BookState(title, titleScale, body));
        }
    }

    public static bool RopePlaceCheck(int createTile)
    {
        static bool Valid(int x, int y)
        {
            Tile check = Main.tile[x, y];
            return check.HasTile && (!Main.tileCut[check.TileType] || Main.tileRope[check.TileType]);
        }

        var m = Main.MouseWorld.ToTileCoordinates();
        Tile tile = Main.tile[m];

        if (tile.HasTile && !Main.tileRope[tile.TileType] || !Valid(m.X, m.Y - 1) && !Valid(m.X, m.Y + 1))
            return false;

        if (!tile.HasTile)
            return true;
        else
        {
            int x = (int)(Main.MouseWorld.X / 16f);
            int y = (int)(Main.MouseWorld.Y / 16f);

            while (Main.tile[x, y].HasTile && Main.tileRope[Main.tile[x, y].TileType])// == Item.createTile)
                y++;

            if (!Main.tile[x, y].HasTile)
                return true;

            y--;
            while (Main.tile[x, y].HasTile)
                y--;

            if (!Main.tile[x, y].HasTile && Main.tileRope[Main.tile[x, y + 1].TileType])// == Item.createTile)
            {
                TileHelper.SyncedPlace(x, y, createTile, false);
                return true;
            }
            else
                return false;
        }
    }
}
