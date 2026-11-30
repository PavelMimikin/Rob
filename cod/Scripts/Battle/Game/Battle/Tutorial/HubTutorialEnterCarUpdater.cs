using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Party;
using Game.Global.Tutorial;
using Models.Models.Vehicle;

namespace Game.Battle.Tutorial
{
	public class HubTutorialEnterCarUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly PartyModel _partyModel;

		[TupleElementNames(new string[] { "marker", "mapMarker" })]
		private readonly Dictionary<VehicleModel, ValueTuple<DefaultMarkerModel, IMapMarkerModel>> _vehicleMarkers;

		private readonly Dictionary<int, VehicleEntityView> _vehicleEntityViews;

		private readonly HashSet<VehicleModel> _toRemove;

		private bool _isActive;

		public HubTutorialEnterCarUpdater(TutorialModel tutorialModel, BattleModel battleModel, PartyModel partyModel, Dictionary<int, VehicleEntityView> vehicleEntityViews, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void TrackPossibleCarsToGetIn()
		{
		}

		private bool IsFriendlyVehicle(VehicleModel vehicle, PlayerEntityModel player)
		{
			return false;
		}

		private void RemoveMarkers()
		{
		}
	}
}
