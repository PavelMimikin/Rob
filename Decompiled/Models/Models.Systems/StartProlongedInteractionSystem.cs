using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.ProlongedInteractionHandler;
using Models.Models.Request;
using Models.References;
using Models.References.Input;

namespace Models.Systems;

public class StartProlongedInteractionSystem : System<(int id, RequestModel<(ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int)> prolongedInteractionRequest)>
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
