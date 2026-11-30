using AK.Wwise;
using Core.Updater;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Vehicles.Views;
using Models.Models.PlotCarModel;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class CarUpgradesAnimationAndSoundsUpdater : IUpdater
	{
		private readonly VehicleEntityView _vehicleEntityEntityEditor;

		private readonly int _vehicleId;

		private readonly CarEntityModel _carModel;

		private readonly PlotCarModel _plotCarModel;

		private readonly bool _isPlot;

		private readonly GameObject _viewSoundEmitter;

		private readonly Event _carHoodEvent;

		private readonly Switch _hoodOpenedSwitch;

		private readonly Switch _hoodClosedSwitch;

		private bool _isOpen;

		private bool _waitingWhileHoodClosed;

		public CarUpgradesAnimationAndSoundsUpdater(VehicleEntityView vehicleEntityEntityEditor, int vehicleId, CarEntityModel carModel, PlotCarModel plotCarModel, bool isPlot, GameObject viewSoundEmitter, Event carHoodEvent, Switch hoodOpenedSwitch, Switch hoodClosedSwitch)
		{
		}

		public void Update()
		{
		}

		private bool IsHoodOpened(int id)
		{
			return false;
		}
	}
}
