using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Items.Verdant.Blocks.Plants;
using Verdant.Items.Verdant.Food;

namespace Verdant.Tiles.Verdant.Basic.Plants;

public class GrapecherryVine : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = false;
        Main.tileCut[Type] = true;
        Main.tileMergeDirt[Type] = false;
        Main.tileBlockLight[Type] = false;

        TileID.Sets.IsVine[Type] = true;

        AddMapEntry(new Color(29, 112, 73));

        DustType = DustID.Grass;
        HitSound = SoundID.Grass;
    }

    public override void NumDust(int i, int j, bool fail, ref int num) => num = 3;
    public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY) => offsetY = -2;

    public override void RandomUpdate(int i, int j)
    {
        if (!Main.tile[i, j + 1].HasTile && Main.rand.NextBool(16) && WorldGen.GrowMoreVines(i, j))
            TileHelper.SyncedPlace(i, j + 1, Type, true);
    }

    public override IEnumerable<Item> GetItemDrops(int i, int j)
    {
        if (Main.rand.NextBool(2))
            yield return new Item(ModContent.ItemType<Grapecherry>());

        int plr = Player.FindClosest(new Vector2(i, j) * 16, 16, 16);

        if (plr == -1)
            yield break;

        Player player = Main.player[plr];

        if (player.active && !player.dead && player.GetModPlayer<VerdantPlayer>().expertPlantGuide)
            yield return new Item(ModContent.ItemType<VineRopeItem>());
    }

    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        if (Main.tile[i, j + 1].TileType == Type)
            WorldGen.KillTile(i, j + 1, false, false, noItem);
    }

    public override void NearbyEffects(int i, int j, bool closer)
    {
        if (!Main.tile[i, j - 1].HasTile)
            WorldGen.KillTile(i, j);
    }

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        if (!TileHelper.GetVisualInfo(i, j, out Color color, out Texture2D tex))
            return false;

        Tile t = Framing.GetTileSafely(i, j);
        float sine = (float)Math.Sin((i + j) * MathHelper.ToRadians(20) + Main.GameUpdateCount * 0.02f) * 1f;

        if (Main.tile[i, j - 1].TileType != Type)
            sine = 0;
        else if (Main.tile[i, j - 2].TileType != Type)
            sine *= 0.33f;
        else if (Main.tile[i, j - 3].TileType != Type)
            sine *= 0.67f;

        Vector2 drawPos = TileHelper.TileCustomPosition(i, j, new Vector2(sine, 2));
        Rectangle src = new(t.TileFrameX, t.TileFrameY, 16, 16);
        spriteBatch.Draw(tex, drawPos, src, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        return false;
    }
}