using System;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.ModalDialog;
using Game.Shared;
using Models.Models.RegionUserRealm;
using Models.Models.UserRegion;

namespace Game.Global
{
	public class SwitchRealmButtonInteractableUpdater : IUpdater
	{
		private readonly SwitchRealmDialogView _view;

		private readonly ModalInputFieldModel _searchRealmInputModel;

		private readonly SwitchRealmDialogModel _switchRealmDialog;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly RegionUserRealmModel _realmModel;

		private readonly UserRegionModel _regionModel;

		private readonly RealmsInfoModel _realmsInfoModel;

		private readonly INow _now;

		private readonly Action _validation;

		public SwitchRealmButtonInteractableUpdater(SwitchRealmDialogView view, ModalInputFieldModel searchRealmInputModel, SwitchRealmDialogModel switchRealmDialog, NetworkStatusModel networkStatusModel, RegionUserRealmModel realmModel, UserRegionModel regionModel, RealmsInfoModel realmsInfoModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
