using System.Numerics;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Request;
using Models.Models.WorldModel.TeleportWorld;

namespace Models.Systems;

public class TeleportSystem : System<(int id, RequestModel<(Vector3 Position, Vector3 LookDirection)> teleportRequest)>
{
	private readonly TeleportWorldModel _teleportWorldModel;

	private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

	public TeleportSystem(TeleportWorldModel teleportWorldModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
