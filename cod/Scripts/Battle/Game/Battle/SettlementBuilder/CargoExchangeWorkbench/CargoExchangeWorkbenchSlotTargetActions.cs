using System.Runtime.CompilerServices;
using Core.Pool;
using Framework.Core.Now;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.InteractRaycast;
using Models.Models.Settlement;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench
{
	public class CargoExchangeWorkbenchSlotTargetActions
	{
		private readonly int _slotEntityId;

		private readonly int _cargoExchangeWorkbenchEntityId;

		private readonly CargoExchangeWorkbenchSlotModel _slotModel;

		private readonly CargoExchangeWorkbenchViewDescriptions _workbenchViewDescriptions;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly InputActions _inputActions;

		private readonly BattleInputModel _battleInputModel;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly SettlementModel _settlementModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly ClanModel _clanModel;

		private readonly INow _now;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly UpdaterPool _updaterPool;

		[CompilerGenerated]
		private readonly TargetAction _003CTakeAction_003Ek__BackingField;

		public TargetAction TakeAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeAction_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchSlotTargetActions(int slotEntityId, GlobalModel globalModel, BattleModel battleModel, int cargoExchangeWorkbenchEntityId, CargoExchangeWorkbenchSlotModel slotModel, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool)
		{
		}

		private void TakeCargoAction()
		{
		}

		private static bool IsClanMemberOwnerOfPlotSlot(int entityId, ClanModel clanModel, WorldEntitiesModel worldEntitiesModel, SettlementModel settlementModel)
		{
			return false;
		}

		private void TakeCargoActionInternal(int slotEntityId)
		{
		}

		private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id)
		{
		}
	}
}
