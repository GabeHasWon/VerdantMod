using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;

namespace Verdant.Items.Verdant.Food;

public class HoneyedMystuberBowl : FoodItem
{
    internal override Color[] ParticleColors => [new Color(91, 90, 79), new Color(168, 114, 45)];
    internal override Point Size => new(34, 32);
    internal override int BuffTime => 5 * 60 * 60;

    public override bool? UseItem(Player player)
    {
        if (player.ItemAnimationJustStarted)
            player.QuickSpawnItem(player.GetSource_ItemUse(Item), ModContent.ItemType<LushBowl>());

        player.AddBuff(BuffID.Lifeforce, BuffTime);
        return true;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<Mystuber>().AddIngredient<HoneyNuggets>().AddIngredient<LushBowl>().AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(HoneyedMystuberBowl))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.HoneyedMystuberBowl.", 2, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.HoneyedMystuberBowl.0").
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.HoneyedMystuberBowl.1"));
    }
}