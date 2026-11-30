using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Vehicles;
using Models.Models.Helicopter;
using Models.Models.InVehicle;
using Models.Models.VehicleSeats;
using Models.Models.WorldEntities;

namespace Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel
{
	public class CharacterInHelicopterAnimationModel : ICharacterInVehicleAnimationModel
	{
		private const float _changeSpeed = 3f;

		private readonly CharacterAnimationView _animationView;

		private readonly VehicleSeatTypeViewDescriptions _seatTypeViewDescriptions;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InVehicleModel _inVehicleModel;

		private HelicopterModel _helicopter;

		private bool _isDriver;

		private float _yaw;

		private float _pitch;

		private float _roll;

		public CharacterInHelicopterAnimationModel(CharacterAnimationView animationView, VehicleSeatTypeViewDescriptions seatTypeViewDescriptions, WorldEntitiesModel worldEntitiesModel, InVehicleModel inVehicleModel)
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

		private bool TryGetVehicle(out HelicopterModel helicopterModel)
		{
			helicopterModel = null;
			return false;
		}

		private int GetSeatType(VehicleSeatsModel seats)
		{
			return 0;
		}
	}
}
