using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;
using Verdant.Items.Verdant.Materials;

namespace Verdant.Items.Verdant.Food;

public class GrapecherryBrothBowl : FoodItem
{
    internal override Color[] ParticleColors => [new Color(19, 130, 105), new Color(150, 47, 75)];
    internal override Point Size => new(18, 24);
    internal override int BuffTime => 5 * 60 * 60;
    internal override int BuffType => BuffID.WellFed3;

    public override bool? UseItem(Player player)
    {
        player.AddBuff(BuffID.Endurance, BuffTime);
        return true;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<Grapecherry>().AddIngredient<LushLeaf>().AddIngredient<BowlFruit>().AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(GrapecherryBrothBowl))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.GrapecherryBrothBowl.", 2, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.GrapecherryBrothBowl.0").
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.GrapecherryBrothBowl.1"));
    }
}