using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global.SkinCenter.Model;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.Models.Plot;
using Models.Models.RegionUserSettlement;
using Models.Models.Settlement;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Location;

namespace Game.Battle.SkinCenter
{
	public class BattleSkinCenterConfirmationAvailableModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly PlayerEntityModel _playerEntityModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly RegionUserSettlementModel _regionUserSettlementModel;

		private readonly SettlementModel _battleSettlementModel;

		private readonly SkinCenterLocalization _skinCenterLocalization;

		private readonly SkinsCheatStateModel _skinsCheatStateModel;

		private readonly LocationDescription _locationDescription;

		private readonly BattleModeDescription _battleMode;

		private PlotSlotDescription _plotSlot;

		private PlotModel _plotModel;

		public BattleSkinCenterConfirmationAvailableModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, PlayerEntityModel playerEntityModel, WorldEntitiesModel worldEntitiesModel, RegionUserSettlementModel regionUserSettlementModel, SettlementModel battleSettlementModel, SkinCenterLocalization skinCenterLocalization, SkinsCheatStateModel skinsCheatStateModel, LocationDescription locationDescription, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}
	}
}
