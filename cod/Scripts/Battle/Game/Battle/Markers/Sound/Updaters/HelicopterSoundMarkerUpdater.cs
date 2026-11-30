using Core;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Global;
using Models.Models.Vehicle;
using UnityEngine;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class HelicopterSoundMarkerUpdater : LODUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly VehicleModel _vehicleModel;

		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly SoundMarkerDescription _soundMarkerDescription;

		private readonly Transform _rootTransform;

		private readonly SoundMarkerModel _soundMarkerModel;

		public HelicopterSoundMarkerUpdater(GlobalModel globalModel, BattleModel battleModel, VehicleModel vehicleModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, VehicleEntityView editor, IRegisterDisposable registerDisposable)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
