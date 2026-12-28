using BaseLib.Abstracts;
using Aegialeus.AegialeusCode.Extensions;
using Godot;

namespace Aegialeus.AegialeusCode.Character;

public class AegialeusPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Aegialeus.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}