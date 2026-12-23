using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Core;

namespace Verdant.Tiles.Verdant;

#nullable enable

public class Flowers
{
    public readonly struct FlowerInfo(CheckDelegate check, OffsetsAtDelegate index, PollinateDelegate? pollination)
    {
        public readonly CheckDelegate IsValid = check;
        public readonly OffsetsAtDelegate OffsetsAt = index;
        public readonly PollinateDelegate? Pollination = pollination;
    }

    public delegate bool CheckDelegate(int i, int j);
    public delegate Vector2[] OffsetsAtDelegate(int i, int j);
    public delegate void PollinateDelegate(int i, int j);

    private static readonly Vector2[][] VanillaOffsets = [[new Vector2(8)], [new Vector2(16, 8)]];

    public static Dictionary<int, FlowerInfo> FlowerIDs { get; private set; } = null!;

    public static void Load(Mod mod)
    {
        var types = AssemblyManager.GetLoadableTypes(mod.Code).Where(x => !x.IsAbstract && typeof(IFlowerTile).IsAssignableFrom(x));
        FlowerIDs = [];

        LoadVanillaFlowers();

        foreach (var type in types)
        {
            ModTile tile = mod.Find<ModTile>(type.Name);
            IFlowerTile flowerTile = (tile as IFlowerTile)!;

            FlowerIDs.Add(tile.Type, new FlowerInfo(flowerTile.IsFlower, flowerTile.OffsetAt, flowerTile.OnPollenate));
        }
    }

    private static void LoadVanillaFlowers()
    {
        FlowerIDs.Add(TileID.Plants, new FlowerInfo((i, j) => // Normal grass plants
        {
            int frameX = Main.tile[i, j].TileFrameX / 18;

            return frameX == 6 || frameX == 7 || frameX >= 9;
        }, (i, j) => VanillaOffsets[0], null));

        FlowerIDs.Add(TileID.Sunflower, new FlowerInfo((i, j) => true, (i, j) => VanillaOffsets[1], null)); // Sunflower

        FlowerIDs.Add(TileID.JunglePlants, new FlowerInfo((i, j) => // Jungle grass plants
        {
            int frameX = Main.tile[i, j].TileFrameX / 18;

            return frameX == 6 || frameX == 7 || frameX >= 9;
        }, (i, j) => VanillaOffsets[0], null));

        FlowerIDs.Add(TileID.Plants2, new FlowerInfo((i, j) => (Main.tile[i, j].TileFrameX / 18) >= 6, (i, j) => VanillaOffsets[0], null)); // Tall normal plants
        FlowerIDs.Add(TileID.JunglePlants2, new FlowerInfo((i, j) => (Main.tile[i, j].TileFrameX / 18) >= 6, (i, j) => VanillaOffsets[0], null)); // Tall jungle plants
        FlowerIDs.Add(TileID.BloomingHerbs, new FlowerInfo((i, j) => true, (i, j) => VanillaOffsets[0], null)); // Blooming herbs

        FlowerIDs.Add(TileID.HallowedPlants, new FlowerInfo((i, j) => // Hallowed grass plants
        {
            int frameX = Main.tile[i, j].TileFrameX / 18;

            return frameX == 4 || frameX == 6 || frameX == 7 || frameX >= 10;
        }, (i, j) => VanillaOffsets[0], null));
    }

    public static bool AddCrossmodFlower(object[] objs)
    {
        if (objs.Length is not 3 and not 4)
            throw new ArgumentException("AddFlower must be given at least 3 parameters (+ 1 optional) " +
                "(int type, Func<int, int, bool> hasFlowerFunc, Func<int, int, Vector2[]> flowerOffsetFunc, Action<int, int> onPollenate)!");

        if (objs[0] is not int type)
            throw new ArgumentException("AddFlower parameter 0 must be an int (type)!");

        if (objs[1] is not Func<int, int, bool> hasFlowerFunc)
            throw new ArgumentException("AddFlower parameter 1 must be a Func<int, int, bool> (hasFlowerFunc)!");

        if (objs[2] is not Func<int, int, Vector2[]> flowerOffsetFunc)
            throw new ArgumentException("AddFlower parameter 2 must be a Func<int, int, Vector2[]> (flowerOffsetFunc)!");

        Action<int, int>? onPollen = null;

        if (objs.Length == 4)
        {
            if (objs[3] is not Action<int, int> onPollenate)
                throw new ArgumentException("AddFlower parameter 3 must be a Action<int, int> (onPollenate)!");
            else
                onPollen = onPollenate;
        }

        FlowerIDs.Add(type, new FlowerInfo(Unsafe.As<CheckDelegate>(hasFlowerFunc), Unsafe.As<OffsetsAtDelegate>(flowerOffsetFunc), Unsafe.As<PollinateDelegate>(onPollen)));
        return true;
    }
}
