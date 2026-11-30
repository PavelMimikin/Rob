using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Framework.Ecs.Message;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.ModalDialog.TransferCoin;
using Game.Global.Sectors;
using Game.Shared.Models;
using Game.Shared.Models.Screens;
using Models.References.ClanBattle;
using Network.Connection;
using Network.Connections;
using UI;

namespace Game.Global.Clan.ClanBetDialog
{
	public class ClanBetButtonClickInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnApply_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanBetButtonClickInputUpdater _003C_003E4__this;

			public ModalTransferCoinModel modalTransferCoinModel;

			public ProtectionContext protectionContext;

			private Message _003Cmessage_003E5__2;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnCancelBet_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanBetButtonClickInputUpdater _003C_003E4__this;

			private Message _003Cmessage_003E5__2;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly ClanModel _clanModel;

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _regionUser;

		private readonly ScreenModel _parentScreen;

		private readonly ClickButtonView _clickButtonView;

		private readonly ClickButtonView _cancelButtonView;

		private readonly InputActions _inputActions;

		private readonly ProtectionContext _protectionContext;

		private readonly ClanLocalization _clanLocalization;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig;

		private readonly ScreenModel _screenModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ISetNow _now;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly Text<Money> _coinsLessThanMinimalBet;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly ClanConquestObjectTypeViewDescriptions _clanConquestObjectTypeViewDescriptions;

		private readonly ClanBattleCompetitorsTeamsSizeViewDescriptions _clanBattleCompetitorsTeamsSizeViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly List<IUpdater> _updaters;

		private bool _inProgress;

		public ClanBetButtonClickInputUpdater(GlobalModel globalModel, ScreenModel parentScreen, GlobalScreenContent globalScreenContent, ClickButtonView clickButtonView, ClickButtonView cancelButtonView, InputActions inputActions, ProtectionContext protectionContext, IRoomConnections roomConnections, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig)
		{
		}

		public void Update()
		{
		}

		private void OnClanBet()
		{
		}

		private void OnClanCancel()
		{
		}

		private void OnClanBetOrCancelImplementation()
		{
		}

		[AsyncStateMachine(typeof(_003COnCancelBet_003Ed__28))]
		private void OnCancelBet()
		{
		}

		[AsyncStateMachine(typeof(_003COnApply_003Ed__29))]
		private void OnApply(ProtectionContext protectionContext, ModalTransferCoinModel modalTransferCoinModel)
		{
		}
	}
}
