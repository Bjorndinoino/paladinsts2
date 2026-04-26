using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Paladin.PaladinCode.Powers;

public class AuraOfProtectionPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        AuraOfProtectionPower aura = this;
            aura.Flash();
            if (player != aura.Owner.Player)
                return;
            Decimal num = await CreatureCmd.GainBlock(aura.Owner, (Decimal) aura.Amount, ValueProp.Unpowered, (CardPlay) null);
    }

}