using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Clan;
using Game.Global.ContextActions;
using Game.Global.FeatureToggles;
using Game.Global.Localization;
using Game.Global.Notification;
using Game.Global.Party;
using Game.Shared;
using Game.Shared.Models;
using Inputs;
using Models.References;
using Models.References.Realm;
using Network.Connection;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelDialogInputHandler : IInputHandler
	{
		private readonly GlobalModel _globalModel;

		private readonly RealmModel _realmModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PartyModel _partyModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly RealmInfoPanelDialogView _view;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly InputModel _surrenderToFedsInputModel;

		private readonly FeatureTogglesScriptableObject _featureToggles;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly LocationConnectionLimitNotifier _connectionLimitNotifier;

		private bool _isInProgress;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public InfoPanelDialogInputHandler(GlobalModel globalModel, RealmModel realmModel, InputActions inputActions, NetworkStatusModel networkStatusModel, IRoomConnection regionUser, RealmInfoPanelDialogView view, ClanLocalization clanLocalization, bool isMovableDialog, GlobalLocalizationKeys globalLocalizationKeys, FeatureTogglesScriptableObject featureToggles, GeneralContextActionRules contextActionRules)
		{
		}

		private void OnPrisonButtonClicked()
		{
		}

		private void OpenBuySettlementDialog()
		{
		}

		private void ReportSettlementName()
		{
		}

		private void CloseDialog()
		{
		}

		private void OnEnterButtonClicked()
		{
		}

		private void VisitLocation(PlaytestVisitCityMode cityMode)
		{
		}

		private void OnSoloButtonClicked()
		{
		}

		private void OnPartyButtonClicked()
		{
		}

		private bool TryNotifyConnectionLimit(bool isPartyEnter)
		{
			return false;
		}

		private bool IsSelfSettlement(SectorDescription sector, SettlementDescription settlement)
		{
			return false;
		}

		private void EnterBattleWithParty()
		{
		}

		private void EnterBattle(bool isPartyButton)
		{
		}
	}
}
