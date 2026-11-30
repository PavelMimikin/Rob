using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Entities.Car;
using Game.Global.SkinCenter.Customization.Models;
using Models.Models.InVehicle;
using UnityEngine;

namespace Game.Battle.Entities.Player.Vehicle.Updaters
{
	public class CharacterConstrictByRoof : IUpdater
	{
		private readonly InVehicleModel _inVehicleModel;

		private readonly CharacterCustomizationModel _customizationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IReadOnlyDictionary<int, CarEntityView> _carViews;

		public CharacterConstrictByRoof(InVehicleModel inVehicleModel, CharacterCustomizationModel customizationModel, IBattleEntitiesModel battleEntitiesModel, IReadOnlyDictionary<int, CarEntityView> carViews)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<Vector3, Vector3> GetActualPositionAndNormal()
		{
			return default(ValueTuple<Vector3, Vector3>);
		}
	}
}
