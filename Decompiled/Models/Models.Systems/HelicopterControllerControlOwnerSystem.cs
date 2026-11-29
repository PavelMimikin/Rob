using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.HelicopterControlOwner;
using Models.Models.VehicleSeats;

namespace Models.Systems;

public class HelicopterControllerControlOwnerSystem : System<(HelicopterControlOwnerModel controlOwner, VehicleSeatsModel seats)>
{
	private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

	public HelicopterControllerControlOwnerSystem(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
