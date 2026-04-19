using System.Collections;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot.Collections;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Paladin.PaladinCode.Character;

namespace Paladin.PaladinCode.Cards;

[Pool(typeof(PaladinCardPool))]
public class Smite() : CustomCardModel(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            return (IEnumerable<DynamicVar>)new List<DynamicVar>(new[] { new DamageVar(16M, ValueProp.Move) });
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Smite smite = this;
        ArgumentNullException.ThrowIfNull((object) cardPlay.Target, "cardPlay.Target");
        AttackCommand attackCommand = await DamageCmd.Attack(smite.DynamicVars.Damage.BaseValue).FromCard((CardModel) smite).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != this.Owner || cardPlay.Card.Type != CardType.Attack)
            return Task.CompletedTask;
        this.reduceCostBy(3);
        return Task.CompletedTask;
    }

    private void reduceCostBy(int amount) => this.EnergyCost.AddThisTurnOrUntilPlayed(-amount);

    protected override void OnUpgrade()
    {
        
    }
}