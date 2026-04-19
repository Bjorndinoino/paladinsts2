using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Paladin.PaladinCode.Character;
using Paladin.PaladinCode.Extensions;
using Godot;

namespace Paladin.PaladinCode.Relics;

[Pool(typeof(PaladinRelicPool))]
public abstract class PaladinRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}