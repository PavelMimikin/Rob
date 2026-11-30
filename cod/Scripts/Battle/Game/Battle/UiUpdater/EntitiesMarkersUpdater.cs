using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.UiUpdater.EntityMarkerModel;
using Game.Global.Party;

namespace Game.Battle.UiUpdater
{
	public class EntitiesMarkersUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IUpdater _updater;

		private bool _isPlayerInsideVehicle;

		private List<CopVehicleEntityMarkerModel> _copVehicleMarkerModels;

		public EntitiesMarkersUpdater(BattleModel battleModel, IRegisterDisposable registerDisposable, MapMarkerType mapMarkerType, IEnumerable<IEntityMarkerModel> markerModels, PartyModel partyModel)
		{
		}

		public void Update()
		{
		}

		private void CheckPlayerCarHasPoliceRadioUpgrade()
		{
		}

		private void SetEnableRadioUpgradeInCar(bool enable)
		{
		}
	}
}
