using BaseLib.Abstracts;
using BaseLib.Extensions;
using Paladin.PaladinCode.Extensions;
using Godot;

namespace Paladin.PaladinCode.Powers;

public abstract class PaladinPower : CustomPowerModel
{
    //Loads from Paladin/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}