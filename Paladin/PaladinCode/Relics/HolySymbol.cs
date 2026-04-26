using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Powers;
using Paladin.PaladinCode.Character;

namespace Paladin.PaladinCode.Relics;
[Pool(typeof(PaladinRelicPool))]
public sealed class HolySymbol : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            return (IEnumerable<DynamicVar>) new List<DynamicVar>(new DynamicVar[2]
            {
                (DynamicVar) new PowerVar<StrengthPower>("Strength", 1M),
                (DynamicVar) new PowerVar<DexterityPower>("Dexterity", 1M)
            });
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        HolySymbol holySymbol = this;
        if (holySymbol.Owner.Creature.IsDead)
            return;
        if (cardPlay.Card.Type == CardType.Power && cardPlay.Card.Owner == this.Owner)
        {
            await CommonActions.Apply<StrengthPower>(this.Owner.Creature,
                (CardModel)null, 1M, false  );
            await CommonActions.Apply<DexterityPower>(this.Owner.Creature,
                (CardModel)null, 1M, false  );
        }

    }
}