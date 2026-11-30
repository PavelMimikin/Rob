using ClientCore.Time;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Game.Shared;
using Inputs;
using Models.Models.CrouchSitDown;
using Models.Models.CrouchStandUp;
using Models.Models.HitBoxes;
using Models.Models.SphereCast;
using Network.Connection;

namespace Game.Battle.Inputs
{
	public class InputsUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IUpdater _updater;

		public InputsUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, DeviceModel deviceModel, TimeModel time, KeyboardMouseControlsSettingsModel controlsSettingsModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, IRoomConnection roomConnection, InputActions inputActions, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, IBattleUiView battleUiView, NetworkStatusModel networkStatusModel, InputHandlersManager inputHandlersManager, HitBoxesModel hitBoxesModel, SphereCastModel sphereCastModel)
		{
		}

		public void Update()
		{
		}
	}
}
