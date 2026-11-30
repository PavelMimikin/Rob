using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Vehicles;
using Models.Models.Car;
using Models.Models.InVehicle;
using Models.Models.VehicleSeats;
using Models.Models.WorldEntities;

namespace Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel
{
	public class CharacterInCarAnimationModel : ICharacterInVehicleAnimationModel
	{
		private const float _directionXCoef = 3f;

		private const float _directionZCoef = 4f;

		private readonly CharacterAnimationView _animationView;

		private readonly VehicleSeatTypeViewDescriptions _vehicleSeatTypeViewDescriptions;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly INow _now;

		private CarModel _car;

		private bool _isDriver;

		private float _lookDirectionX;

		private float _lookDirectionZ;

		public CharacterInCarAnimationModel(CharacterAnimationView animationView, VehicleSeatTypeViewDescriptions vehicleSeatTypeViewDescriptions, WorldEntitiesModel worldEntitiesModel, InVehicleModel inVehicleModel, INow now)
		{
		}

		public void OnVehicleEnter(bool hasAnim)
		{
		}

		public void OnVehicleLeave()
		{
		}

		public void OnUpdate()
		{
		}

		private bool TryGetVehicle(out CarModel carModel)
		{
			carModel = null;
			return false;
		}

		private int GetSeatType(VehicleSeatsModel seats)
		{
			return 0;
		}
	}
}
