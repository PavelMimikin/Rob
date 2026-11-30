using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.CarControlOwner;
using Models.Models.TickDataModels.Car;
using Models.Models.VehicleSeats;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "controlOwner", "seats", "stateTickData" })]
	public class CarControllerControlOwnerSystem : System<ValueTuple<CarControlOwnerModel, VehicleSeatsModel, CarStateTickDataModel>>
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
}
