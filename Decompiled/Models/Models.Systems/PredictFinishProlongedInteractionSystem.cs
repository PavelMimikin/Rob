using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteraction;
using Models.Models.ProlongedInteractionHandler;

namespace Models.Systems;

public class PredictFinishProlongedInteractionSystem : System<(int id, ProlongedInteractionModel prolongedInteractionModel)>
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
