using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.Request;
using Models.References;
using Models.References.Input;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "prolongedInteractionRequest", null, null, null })]
	public class StartProlongedInteractionSystem : System<ValueTuple<int, RequestModel<ValueTuple<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int>>>>
	{
		private readonly CommonProlongedInteractionHandlersModel _commonProlongedInteractionHandlers;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		public StartProlongedInteractionSystem(CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
