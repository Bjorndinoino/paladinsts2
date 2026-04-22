using System.Collections;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot.Collections;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Paladin.PaladinCode.Character;

namespace Paladin.PaladinCode.Cards;

[Pool(typeof(PaladinCardPool))]
public class Smite() : CustomCardModel(3, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>() { (CardTag)5 + 2 };

    }
    
        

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

        if (cardPlay.Card.Owner == this.Owner && cardPlay.Card.Tags.Contains((CardTag)7))
        {
            this.ResetCost();
            return Task.CompletedTask;
        }
        
        if (cardPlay.Card.Owner != this.Owner || cardPlay.Card.Type != CardType.Attack)
        {
            return Task.CompletedTask;
        }
        
        this.ReduceCost();
        return Task.CompletedTask;
    }

    private void ReduceCost() => this.EnergyCost.SetThisTurn(0);

    private void ResetCost() => this.EnergyCost.SetThisTurn(3);

    protected override void OnUpgrade()
    {
        
    }
}