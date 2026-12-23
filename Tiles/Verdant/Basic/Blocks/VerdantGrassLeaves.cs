using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Items.Verdant.Food;
using Verdant.Items.Verdant.Materials;
using Verdant.Systems.TearRain;
using Verdant.Tiles.Verdant.Basic.Cut;
using Verdant.Tiles.Verdant.Basic.Mysteria;
using Verdant.Tiles.Verdant.Basic.Plants;
using Verdant.Tiles.Verdant.Basic.Puff;
using Verdant.Tiles.Verdant.Misc;
using Verdant.Tiles.Verdant.Trees;
using Verdant.World;

namespace Verdant.Tiles.Verdant.Basic.Blocks;

public class VerdantGrassLeaves : ModTile, IVerdantGrassTile
{
    private static List<string> CountsAsVerdantGrass = [];
    public static ReadOnlyCollection<int> VerdantGrassTypes { get; private set; }

    public static void AddGrass(string type) => CountsAsVerdantGrass.Add(type);

    internal static void FinalizeGrass()
    {
        List<int> types = [];

        foreach (var item in CountsAsVerdantGrass)
        {
            var split = item.Split('.');

            if (split.Length != 2)
                throw new Exception(nameof(CountsAsVerdantGrass) + " contains objects in formats outside of \"Mod.Name\"!");

            types.Add(ModContent.Find<ModTile>(split[0], split[1]).Type);
        }

        VerdantGrassTypes = new(types);
    }

    public override void SetStaticDefaults()
    {
        QuickTile.SetAll(this, 0, DustID.GrassBlades, SoundID.Grass, new Color(44, 160, 54), true, false);
        QuickTile.MergeWith(Type, ModContent.TileType<LushSoil>(), ModContent.TileType<VerdantPinkPetal>(), ModContent.TileType<VerdantRedPetal>(), 
            TileID.LivingWood, TileID.Stone, TileID.Dirt, TileID.Grass);

        Main.tileBrick[Type] = true;
        TileID.Sets.CanBeDugByShovel[Type] = true;

        MineResist = 0.5f;
        RegisterItemDrop(ModContent.ItemType<LushLeaf>());
    }

    public override void Unload() => CountsAsVerdantGrass = [];

    public override void NearbyEffects(int i, int j, bool closer)
    {
        bool topSlope = Main.tile[i, j].TopSlope || Main.tile[i, j].Slope == SlopeType.Solid;
        if ((!Framing.GetTileSafely(i, j + 1).HasTile || !Main.tileSolid[Framing.GetTileSafely(i, j + 1).TileType]) && Main.rand.NextBool(1945) && topSlope)
        {
            Vector2 position = (new Vector2(i, j + 1) * 16) - new Vector2(0, 2);
            Gore.NewGorePerfect(new EntitySource_TileUpdate(i, j), position, new Vector2(0, 0), ModContent.GoreType<Gores.Verdant.VerdantDroplet>(), 1f);
        }
    }

    public override void RandomUpdate(int i, int j) => StaticRandomUpdate(i, j);

    internal static bool StaticRandomUpdate(int i, int j)
    {
        Tile self = Framing.GetTileSafely(i, j);

        if (SpawnSpecial(i, j))
            return true;

        if (CheckGrave(i, j))
        {
            if (TileHelper.ValidTop(self) && !Framing.GetTileSafely(i, j - 1).HasTile && Main.rand.NextBool(3))
            {
                PlaceSynced(i, j - 1, ModContent.TileType<WhiteLily>(), (0, 3));
                return true;
            }
        }
        else if (CheckMysteriaMicrobiome(i, j))
        {
            MysteriaGrowth(i, j);
            return true;
        }
        else if (CheckPuffMicrobiome(i, j))
        {
            PuffGrowth(i, j);
            return true;
        }
        else if (NormalGrowth(i, j))
            return true;

        if (TileHelper.ValidBottom(self) && !Framing.GetTileSafely(i, j + 1).HasTile && Main.rand.NextBool(3))
        {
            int type = Main.hardMode ? ModContent.TileType<LightbulbVine>() : ModContent.TileType<VerdantVine>();

            if (Main.rand.NextBool(120))
                type = ModContent.TileType<GrapecherryVine>();

            WorldGen.PlaceTile(i, j + 1, type, true);

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j + 1, 1, TileChangeType.None);

            return true;
        }

        return false;
    }

    private static bool SpawnSpecial(int i, int j)
    {
        if (Main.rand.NextBool(250) && TearRainSystem.AnyRainingAt(j) && TileHelper.ValidBottom(i, j) && TileHelper.ValidBottom(i + 1, j) && !WorldGen.SolidTile(i, j + 1))
        {
            WorldGen.PlaceObject(i, j + 3, ModContent.TileType<TearPlant>(), true);
            return true;
        }

        if (Main.rand.NextBool(350) && TearRainSystem.AnyRainingAt(j) && TileHelper.ValidBottom(i, j) && !WorldGen.SolidTile(i, j + 1))
        {
            WorldGen.PlaceObject(i - 1, j + 1, ModContent.TileType<WaterPlant>(), true);
            return true;
        }

        if (ModContent.GetInstance<VerdantGenSystem>().apotheosisLocation is null)
            return false;

        Point16 apoth = ModContent.GetInstance<VerdantGenSystem>().apotheosisLocation.Value;

        if (Vector2.DistanceSquared(new(i, j), new(apoth.X, apoth.Y)) < 40 * 40 && Main.rand.NextBool(300) && Main.hardMode)
        {
            if (!Main.tile[i - 1, j].HasTile)
            {
                Tile tile = Main.tile[i - 1, j];
                tile.HasTile = true;
                tile.TileType = (ushort)ModContent.TileType<GreenCrystal>();

                WorldGen.TileFrame(i - 1, j);

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, i - 1, j, TileChangeType.None);

                return true;
            }

            if (!Main.tile[i + 1, j].HasTile)
            {
                Tile tile = Main.tile[i + 1, j];
                tile.HasTile = true;
                tile.TileType = (ushort)ModContent.TileType<GreenCrystal>();

                WorldGen.TileFrame(i + 1, j);

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, i + 1, j, TileChangeType.None);

                return true;
            }
        }

        return false;
    }

    internal static bool CheckGrave(int i, int j, float sizeMul = 1f)
    {
        int width = (int)(8 * sizeMul);
        int height = (int)(10 * sizeMul);

        for (int x = i - width; x < i + width; ++x)
            for (int y = j - height; y < j + height; ++y)
                if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == ModContent.TileType<Graves>())
                    return true;
        return false;
    }

    internal static bool CheckPuffMicrobiome(int i, int j, float sizeMul = 1f)
    {
        int width = (int)(10 * sizeMul);
        int height = (int)(14 * sizeMul);

        for (int x = i - width; x < i + width; ++x)
            for (int y = j - height; y < j + height; ++y)
                if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == ModContent.TileType<BigPuff>())
                    return true;
        return false;
    }

    internal static bool CheckMysteriaMicrobiome(int i, int j, float sizeMul = 1f)
    {
        int width = (int)(24 * sizeMul);
        int height = (int)(30 * sizeMul);

        for (int x = i - width; x < i + width; ++x)
            for (int y = j - height; y < j + height; ++y)
                if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == ModContent.TileType<MysteriaTree>())
                    return true;
        return false;
    }

    public static int Decor1x1Type(int i, int j, int defaultType, out int styleRange)
    {
        if (Main.tile[i, j].LiquidAmount > 0 && Main.tile[i, j].LiquidType == LiquidID.Water)
        {
            styleRange = 4;
            return ModContent.TileType<MossDecor1x1>();
        }

        if (Main.hardMode)
        {
            styleRange = 10;
            return ModContent.TileType<HardmodeDecor1x1>();
        }

        styleRange = 10;
        return defaultType;
    }

    public static int Decor1x1Type(int i, int j, out int styleRange) => Decor1x1Type(i, j, ModContent.TileType<VerdantDecor1x1>(), out styleRange);

    private static bool NormalGrowth(int i, int j)
    {
        Tile self = Framing.GetTileSafely(i, j);

        // Dropberry
        if (TearRainSystem.AnyRainingAt(j) && TileHelper.ValidTop(self) && !Framing.GetTileSafely(i, j + 1).HasTile && Main.rand.NextBool(150))
        {
            PlaceSynced(i, j + 1, ModContent.TileType<DropberryTile>(), (0, 3));
            return true;
        }

        // Decor 1x1
        if (TileHelper.ValidTop(self) && !Framing.GetTileSafely(i, j - 1).HasTile && Main.rand.NextBool(5))
        {
            PlaceSynced(i, j - 1, Decor1x1Type(i, j, out int style), (0, style - 1));
            return true;
        }

        //tile's left decor
        if (TileHelper.ValidLeft(self) && !Framing.GetTileSafely(i - 1, j).HasTile && Main.rand.NextBool(5))
        {
            PlaceSynced(i - 1, j, Decor1x1Type(i, j, ModContent.TileType<Decor1x1Right>(), out int style), (0, style - 1));
            return true;
        }

        //tile's right decor
        if (TileHelper.ValidRight(self) && !Framing.GetTileSafely(i + 1, j).HasTile && Main.rand.NextBool(5))
        {
            PlaceSynced(i + 1, j, Decor1x1Type(i, j, ModContent.TileType<Decor1x1Left>(), out int style), (0, style - 1));
            return true;
        }

        //decor 2x1
        if (TileHelper.ValidTop(self) && TileHelper.ValidTop(i + 1, j) && !Framing.GetTileSafely(i, j - 1).HasTile && !Framing.GetTileSafely(i + 1, j - 1).HasTile && Main.rand.NextBool(8))
        {
            WorldGen.PlaceTile(i, j - 1, ModContent.TileType<VerdantDecor2x1>(), true, false, -1, Main.rand.Next(6));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 3, TileChangeType.None);
            return true;
        }

        //lily
        if (TileHelper.ValidTop(self) && !Framing.GetTileSafely(i, j - 1).HasTile && Framing.GetTileSafely(i, j - 1).LiquidAmount > 150 && Main.rand.NextBool(3))
        {
            WorldGen.PlaceTile(i, j - 1, ModContent.TileType<VerdantLillie>(), true, false, -1, 0);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 1, TileChangeType.None);
            return true;
        }

        //bouncebloom
        bool baseBouncebloom = NPC.downedBoss1 && Main.rand.NextBool(150);
        if (baseBouncebloom && TileHelper.ValidTop(i, j) && TileHelper.ValidTop(i - 1, j) && TileHelper.ValidTop(i + 1, j) && Helper.AreaClear(i - 1, j - 2, 3, 2))
        {
            WorldGen.PlaceTile(i, j - 1, ModContent.TileType<Bouncebloom>(), true, false, -1, 0);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }

        //lightbulb
        if (Main.rand.NextBool(190) && TileHelper.ValidTop(self) && TileHelper.ValidTop(i + 1, j) && Helper.AreaClear(i, j - 2, 2, 2))
        {
            WorldGen.PlaceTile(i, j - 2, ModContent.TileType<VerdantLightbulb>(), true, false, -1, Main.rand.Next(3));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }

        //decor 2x2
        if (Main.rand.NextBool(15) && TileHelper.ValidTop(self) && TileHelper.ValidTop(i + 1, j) && Helper.AreaClear(i, j - 2, 2, 2))
        {
            WorldGen.PlaceTile(i, j - 2, ModContent.TileType<VerdantDecor2x2>(), true, false, -1, Main.rand.Next(8));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }

        //yellow sprout
        if (Main.hardMode && Main.rand.NextBool(30) && TileHelper.ValidTop(self) && TileHelper.ValidTop(i + 1, j) && Helper.AreaClear(i, j - 2, 2, 2))
        {
            WorldGen.PlaceTile(i, j - 2, ModContent.TileType<YellowSprouts>(), true, false, -1, Main.rand.Next(3));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }

        //blue stargazer
        if (!Main.dayTime && Main.rand.NextBool(60) && TileHelper.ValidTop(self) && TileHelper.ValidTop(i + 1, j) && Helper.AreaClear(i, j - 2, 2, 2))
        {
            WorldGen.PlaceTile(i, j - 2, ModContent.TileType<StargazerPlant>(), true, false, -1, Main.rand.Next(3));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }

        //decor 1x2
        if (Main.rand.NextBool(7) && TileHelper.ValidTop(self) && Helper.AreaClear(i, j - 2, 1, 2))
        {
            WorldGen.PlaceTile(i, j - 2, ModContent.TileType<VerdantDecor1x2>(), true, false, -1, Main.rand.Next(6));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 3, TileChangeType.None);
            return true;
        }

        //decor 1x3
        if (Main.rand.NextBool(8) && TileHelper.ValidTop(self) && Helper.AreaClear(i, j - 3, 1, 3))
        {
            WorldGen.PlaceTile(i, j - 3, ModContent.TileType<VerdantDecor1x3>(), true, false, -1, Main.rand.Next(7));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }

        //dye plants
        if (Main.rand.NextBool(50) && TileHelper.ValidTop(self) && TileHelper.ValidTop(i + 1, j) && Helper.AreaClear(i, j - 2, 2, 2))
        {
            WorldGen.PlaceTile(i, j - 2, ModContent.TileType<DyeBulbs>(), true, false, -1, Main.rand.Next(4));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 1, 5, TileChangeType.None);
            return true;
        }
        return false;
    }

    private static bool PuffGrowth(int i, int j)
    {
        Tile self = Framing.GetTileSafely(i, j);

        if (TileHelper.ValidTop(self))
        {
            //decor 1x2
            if (!Framing.GetTileSafely(i, j - 1).HasTile && !Framing.GetTileSafely(i, j - 2).HasTile && Main.rand.NextBool(6))
            {
                WorldGen.PlaceTile(i, j - 2, ModContent.TileType<PuffDecor1x2>(), true, false, -1, Main.rand.Next(3));
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, i, j - 2, 1, 2, TileChangeType.None);
                return true;
            }

            //decor 1x1 or wisplants
            if (!Framing.GetTileSafely(i, j - 1).HasTile && Main.rand.NextBool(3))
            {
                bool wisplant = Main.rand.NextBool(20);
                WorldGen.PlaceTile(i, j - 1, wisplant ? ModContent.TileType<Wisplant>() : ModContent.TileType<PuffDecor1x1>(), true, false, -1, wisplant ? 0 : Main.rand.Next(10));
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, i, j - 1, 1, TileChangeType.None);
                return true;
            }
        }

        if (TileHelper.ValidBottom(self) && !Framing.GetTileSafely(i, j + 1).HasTile && Main.rand.NextBool(3))
        {
            WorldGen.PlaceTile(i, j + 1, ModContent.TileType<PuffVine>(), true, false);

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j + 1, 1, TileChangeType.None);
            return true;
        }
        return false;
    }

    private static bool MysteriaGrowth(int i, int j)
    {
        Tile self = Framing.GetTileSafely(i, j);

        if (TileHelper.ValidTop(self) && !Framing.GetTileSafely(i, j - 1).HasTile)
        {
            if (Main.rand.NextBool(90)) // Mystuber
            {
                PlaceSynced(i, j - 1, ModContent.TileType<MystuberTile>(), (0, 3));
                return true;
            }

            if (Main.rand.NextBool(6)) //Decor 1x2
            {
                PlaceSynced(i, j - 2, ModContent.TileType<MysteriaDecor1x2>(), (0, 6));
                return true;
            }

            if (Main.rand.NextBool(3)) //Decor 1x1
            {
                PlaceSynced(i, j - 1, ModContent.TileType<MysteriaDecor1x1>(), (0, 9));
                return true;
            }
        }

        if (TileHelper.ValidBottom(self) && !Framing.GetTileSafely(i, j + 1).HasTile)
        {
            if (Main.rand.NextBool(2))
            {
                PlaceSynced(i, j + 1, Main.rand.NextBool(2) ? ModContent.TileType<MysteriaVineOrange>() : ModContent.TileType<MysteriaVinePurple>(), (0, 0));
                return true;
            }

            if (Main.rand.NextBool(10)) //Decor 1x1
            {
                PlaceSynced(i, j + 1, ModContent.TileType<MysteriaDecor1x1>(), (0, 9));
                return true;
            }
        }

        if (TileHelper.ValidLeft(self) && !Framing.GetTileSafely(i - 1, j).HasTile)
        {
            if (Main.rand.NextBool(3)) //Decor 1x1
            {
                PlaceSynced(i - 1, j, ModContent.TileType<MysteriaDecor1x1>(), (0, 9));
                return true;
            }
        }

        if (TileHelper.ValidRight(self) && !Framing.GetTileSafely(i + 1, j).HasTile)
        {
            if (Main.rand.NextBool(3)) //Decor 1x1
            {
                PlaceSynced(i + 1, j, ModContent.TileType<MysteriaDecor1x1>(), (0, 9));
                return true;
            }
        }
        return false;
    }

    public static void PlaceSynced(int i, int j, int type, (int min, int max) styleRange)
    {
        WorldGen.PlaceTile(i, j, type, true, false, -1, Main.rand.Next(styleRange.min, styleRange.max + 1));

        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendTileSquare(-1, i, j, TileChangeType.None);
    }

    internal static void ImpactEffects(Player player)
    {
        float repeats = player.velocity.Y / 1.2f;

        for (int i = 0; i < repeats; ++i)
        {
            var vel = new Vector2(Main.rand.NextFloat(-0.75f, 0.75f) + (player.velocity.X * 0.2f), -Main.rand.NextFloat(player.velocity.Y * 0.6f, player.velocity.Y * 1.1f) * 0.22f).RotatedByRandom(0.8f);
            Dust.NewDustPerfect(player.BottomLeft + new Vector2(Main.rand.Next(player.width), 0), DustID.GrassBlades, vel, 0, Color.Lime);
        }
    }
}