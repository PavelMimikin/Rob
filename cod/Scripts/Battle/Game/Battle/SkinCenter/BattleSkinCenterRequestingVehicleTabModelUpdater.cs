using Core.Updater;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.Models.BattleCharacter;
using Models.Models.Plot;
using Models.Models.RegionUserSettlement;
using Models.References.Car;
using Models.References.Helicopter;

namespace Game.Battle.SkinCenter
{
	public class BattleSkinCenterRequestingVehicleTabModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly RegionUserSettlementModel _regionUserSettlementModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly SkinCenterLocalization _skinCenterLocalization;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly long _publicId;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		public BattleSkinCenterRequestingVehicleTabModelUpdater(SkinCenterDialogModel dialogModel, RegionUserSettlementModel regionUserSettlementModel, ModalDialogModel modalDialogModel, IBattleEntitiesModel battleEntitiesModel, BattleCharacterModel battleCharacterModel, SkinCenterLocalization skinCenterLocalization, long publicId, VehicleOwnersModel vehicleOwnersModel, GlobalLocalizationKeys globalLocalizationKeys)
		{
		}

		public void Update()
		{
		}

		private bool IsCurrentCarOutsideBase(PlotModel plotModel)
		{
			return false;
		}

		private bool HasCarOutsideBase(CarSlotDescription slot, PlotModel plotModel)
		{
			return false;
		}

		private bool IsCurrentHelicopterOutsideBase(PlotModel plotModel)
		{
			return false;
		}

		private bool HasHelicopterOutsideBase(HelicopterSlotDescription slot, PlotModel plotModel)
		{
			return false;
		}

		private void OnModalOk()
		{
		}

		private void OnModalCancel()
		{
		}
	}
}
