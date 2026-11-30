using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Entities.Car;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Helicopter.Views;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InVehicle;
using Models.Models.VehicleSeats;

namespace Game.Battle.Entities.BattleCharacter.InVehicle
{
	public class CharacterInVehicleIKUpdater : IUpdater
	{
		private readonly CharacterWithWeaponAnimationView _characterAnimationView;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly InVehicleModel _inVehicle;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IReadOnlyDictionary<int, CarEntityView> _carViews;

		private readonly IReadOnlyDictionary<int, HelicopterEntityView> _helicViews;

		private bool _isIKSetup;

		public CharacterInVehicleIKUpdater(CharacterWithWeaponAnimationView characterAnimationView, IBattleCharacterStateModel stateModel, InVehicleModel inVehicle, IBattleEntitiesModel battleEntitiesModel, IReadOnlyDictionary<int, CarEntityView> carViews, IReadOnlyDictionary<int, HelicopterEntityView> helicViews)
		{
		}

		public void Update()
		{
		}

		private void SetupInCarIK()
		{
		}

		private void SetupInHelicopterIK()
		{
		}

		private void SetupIK(VehicleAnimationView vehicleAnimationView, VehicleSeatsModel seatsModel)
		{
		}
	}
}
