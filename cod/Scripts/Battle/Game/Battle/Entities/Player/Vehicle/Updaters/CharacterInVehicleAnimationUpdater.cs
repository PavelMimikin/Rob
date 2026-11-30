using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.Time;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Car;
using Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Helicopter;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.InVehicle;
using Models.Models.WorldEntities;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class CharacterInVehicleAnimationUpdater : IUpdater
	{
		private class MissingVehicleReport
		{
			private const long _timeout = 10000L;

			private readonly BattleCharacterModel _characterModel;

			private readonly BattleCharacterModel _serverModel;

			private readonly IBattleCharacterStateModel _stateModel;

			private readonly InVehicleModel _inVehicleModel;

			private readonly IBattleEntitiesModel _battleEntitiesModel;

			private readonly WorldEntitiesModel _worldEntitiesModel;

			private readonly TimeModel _time;

			private readonly long _createdTs;

			[TupleElementNames(new string[] { "key", "value" })]
			private List<ValueTuple<string, object>> _report;

			private int _vehicleEntityId;

			private long _startTs;

			public MissingVehicleReport(BattleCharacterModel characterModel, BattleCharacterModel serverModel, BattleModel battleModel, IRegisterDisposable registerDisposable)
			{
			}

			public void Start(BattleCharacterState fromState)
			{
			}

			public void Update()
			{
			}

			private void Finish(string outcome)
			{
			}

			private bool IsVehicleFound()
			{
				return false;
			}

			private bool IsPlayer()
			{
				return false;
			}

			private float GetPlayerDistance()
			{
				return 0f;
			}

			private long GetServerTs()
			{
				return 0L;
			}
		}

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly MissingVehicleReport _missingVehicleReport;

		private BattleCharacterState _state;

		private readonly ICharacterInVehicleAnimationModel _inCarAnimationModel;

		private readonly ICharacterInVehicleAnimationModel _inHelicopterAnimationModel;

		private ICharacterInVehicleAnimationModel _vehicleAnimation;

		public CharacterInVehicleAnimationUpdater(CharacterAnimationView animationView, IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, WorldEntitiesModel worldEntitiesModel, BattleScreenContent content, INow now, BattleCharacterModel characterModel, BattleCharacterModel serverModel, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private ICharacterInVehicleAnimationModel GetVehicleAnimationModel()
		{
			return null;
		}

		private bool NeedAnimationForVehicleEnter()
		{
			return false;
		}
	}
}
