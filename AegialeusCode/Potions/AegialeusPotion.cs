using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Aegialeus.AegialeusCode.Character;
using Aegialeus.AegialeusCode.Extensions;

namespace Aegialeus.AegialeusCode.Potions;

[Pool(typeof(AegialeusPotionPool))]
public abstract class AegialeusPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}