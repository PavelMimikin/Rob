using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteraction;
using Models.Models.ProlongedInteractionHandler;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "prolongedInteractionModel" })]
	public class PredictFinishProlongedInteractionSystem : System<ValueTuple<int, ProlongedInteractionModel>>
	{
		private readonly CommonProlongedInteractionHandlersModel _commonProlongedInteractionHandlers;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		public PredictFinishProlongedInteractionSystem(CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
