using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using Verdant.Items.Verdant.Blocks.Misc;
using Verdant.Items.Verdant.Blocks.Mysteria;
using Verdant.Items.Verdant.Blocks.Plants;
using Verdant.Items.Verdant.Materials;
using Verdant.Items.Verdant.Misc;

using IEntry = Terraria.ModLoader.AbstractNPCShop.Entry;
using ShopEntry = Terraria.ModLoader.NPCShop.Entry;

namespace Verdant.NPCs;

class ExtraDryadShop() : AbstractNPCShop(NPCID.Dryad, "VerdantShop")
{
    public override IEnumerable<IEntry> ActiveEntries => _storedEntries ??= GenerateEntries();

    private IEnumerable<IEntry> _storedEntries = null;

    public static List<IEntry> GenerateEntries()
    {
        List<IEntry> shop = [];

        shop.Add(new ShopEntry(ModContent.ItemType<PlainMicrocosm>()));
        shop.Add(new ShopEntry(ModContent.ItemType<LightbulbSeeds>()));
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<WaterberryBushItem>()) { shopCustomPrice = Item.buyPrice(0, 0, 15, 0) }));
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<LushGrassSeeds>()) { shopCustomPrice = Item.buyPrice(0, 0, 0, 50) }));
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<Lightbulb>()) { shopCustomPrice = Item.buyPrice(0, 0, 5, 0) }));
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<PuffMaterial>()) { shopCustomPrice = Item.buyPrice(0, 0, 18, 0) }, Condition.TimeNight));

        var inVerdant = new Condition("Mods.Verdant.Condition.InVerdant", () => Main.LocalPlayer.GetModPlayer<VerdantPlayer>().ZoneVerdant);
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<ApotheoticPaintingItem>()) { shopCustomPrice = Item.buyPrice(0, 5, 0, 0) }, inVerdant));
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<LightbulbPaintingItem>()) { shopCustomPrice = Item.buyPrice(0, 5, 0, 0) }, inVerdant));
        shop.Add(new ShopEntry(new Item(ModContent.ItemType<MysteriaAcorn>()) { shopCustomPrice = Item.buyPrice(0, 0, 5, 0) }, Condition.Hardmode));
        return shop;
    }

    public override void FillShop(ICollection<Item> items, NPC npc)
    {
        foreach (var entry in ActiveEntries)
        {
            if (entry.Conditions.Any(x => !x.IsMet()))
                continue;

            items.Add(entry.Item.Clone());
        }
    }

    public override void FillShop(Item[] items, NPC npc, out bool overflow)
    {
        overflow = false;
        int index = 0;

        foreach (var entry in ActiveEntries)
        {
            if (entry.Conditions.Any(x => !x.IsMet()))
                continue;

            items[index] = entry.Item.Clone();
            index++;

            if (index >= items.Length)
            {
                overflow = true;
                break;
            }
        }
    }
}

class VerdantVendorNPC : GlobalNPC
{
    private static bool _hover = false;

    public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.Dryad || entity.type == NPCID.WitchDoctor;

    public override void Load()
    {
        MonoModHooks.Add(typeof(NPCShopDatabase).GetMethod("Initialize"), AddDryadInit);
        On_Main.DrawNPCChatButtons += AddDryadUIChat;
    }

    private static void AddDryadInit(Action orig)
    {
        orig();
        new ExtraDryadShop().Register();
    }

    private void AddDryadUIChat(On_Main.orig_DrawNPCChatButtons orig, int superColor, Color chatColor, int numLines, string focusText, string focusText3)
    {
        const string ShopName = "Terraria/Dryad/VerdantShop";

        orig(superColor, chatColor, numLines, focusText, focusText3);

        if (!NPCShopDatabase.TryGetNPCShop(ShopName, out var shop))
            return;

        if (Main.LocalPlayer.talkNPC < 0)
            return;

        NPC dryad = Main.npc[Main.LocalPlayer.talkNPC];

        if (dryad.type != NPCID.Dryad)
            return;

        string text = Language.GetTextValue("Mods.Verdant.LushShop");
        Vector2 texSize = ChatManager.GetStringSize(FontAssets.MouseText.Value, text, Vector2.One);
        Vector2 pos = new(130 + (Main.screenWidth - 800) / 2 + TextureAssets.ChatBack.Width() - texSize.X, 130 + numLines * 30);
        int colNum = (Main.mouseTextColor * 2 + 255) / 3;
        Color color2 = new(colNum, colNum, colNum, colNum);
        float scale = 0.9f;
        Color backCol = Color.Black;

        if (Main.MouseScreen.Between(pos, pos + texSize) && !PlayerInput.IgnoreMouseInterface)
        {
            Player player = Main.LocalPlayer;
            player.mouseInterface = true;
            player.releaseUseItem = false;
            scale *= 1.2f;
            backCol = Color.Brown;

            if (!_hover)
                SoundEngine.PlaySound(SoundID.MenuTick);

            _hover = true;

            if (Main.mouseLeft)
            {
                Main.playerInventory = true;
                Main.stackSplit = 9999;
                Main.npcChatText = "";
                Main.SetNPCShopIndex(1);
                Main.instance.shop[Main.npcShop].SetupShop(ShopName, dryad);
                SoundEngine.PlaySound(SoundID.MenuTick);
            }
        }
        else
        {
            if (_hover)
                SoundEngine.PlaySound(SoundID.MenuTick);

            _hover = false;
        }

        ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, text, pos + texSize / 2f, chatColor, backCol, 0f, texSize / 2f, new Vector2(scale));
    }
}
