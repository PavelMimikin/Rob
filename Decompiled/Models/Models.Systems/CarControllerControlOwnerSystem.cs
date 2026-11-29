using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.CarControlOwner;
using Models.Models.TickDataModels.Car;
using Models.Models.VehicleSeats;

namespace Models.Systems;

public class CarControllerControlOwnerSystem : System<(CarControlOwnerModel controlOwner, VehicleSeatsModel seats, CarStateTickDataModel stateTickData)>
{
	private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

	public CarControllerControlOwnerSystem(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
