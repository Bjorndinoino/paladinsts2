using System.Collections;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot.Collections;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Paladin.PaladinCode.Character;
using Paladin.PaladinCode.Powers;

namespace Paladin.PaladinCode.Cards;

[Pool(typeof(PaladinCardPool))]
public class AuraOfProtection() : CustomCardModel(0, CardType.Power, CardRarity.Basic, TargetType.AllAllies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            return (IEnumerable<DynamicVar>)new List<DynamicVar>(new[] { new PowerVar<AuraOfProtectionPower>(8M)});
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        AuraOfProtection aura = this;
        await CreatureCmd.TriggerAnim(aura.Owner.Creature, "Cast", aura.Owner.Character.CastAnimDelay);
        foreach (Creature creature in aura.CombatState.GetTeammatesOf(aura.Owner.Creature)
                     .Where<Creature>((Func<Creature, bool>)(c => c != null && c.IsAlive && c.IsPlayer)))
        { 
            await PowerCmd.Apply<AuraOfProtectionPower>(choiceContext, creature,
                aura.DynamicVars["AuraOfProtectionPower"].BaseValue,
                aura.Owner.Creature,
                (CardModel)aura);
        }
    }

    protected override void OnUpgrade()
    {
        
    }
}