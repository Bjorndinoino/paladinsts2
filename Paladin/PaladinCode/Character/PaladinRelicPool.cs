using BaseLib.Abstracts;
using Paladin.PaladinCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Models;
using Paladin.PaladinCode.Relics;

namespace Paladin.PaladinCode.Character;

public class PaladinRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => Paladin.Color;

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
    
    protected override IEnumerable<CustomRelicModel> GenerateAllRelics()
    {
        // ISSUE: object of a compiler-generated type is created
        return (IEnumerable<CustomRelicModel>) new List<CustomRelicModel>(new CustomRelicModel[1]
        {
            (CustomRelicModel) ModelDb.Relic<HolySymbol>()
        });
    }
}