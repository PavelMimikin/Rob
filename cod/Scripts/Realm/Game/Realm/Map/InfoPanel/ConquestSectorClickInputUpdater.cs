using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.Global.ModalDialog;
using Game.Shared.Models;
using Models.References.Realm;
using Network.Connection;
using UI;

namespace Game.Realm.Map.InfoPanel
{
	public class ConquestSectorClickInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendCancelBet_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ConquestSectorClickInputUpdater _003C_003E4__this;

			public SectorDescription sectorDescription;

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

		private readonly RealmModel _realmModel;

		private readonly IRoomConnection _regionUser;

		private readonly ClanLocalization _clanLocalization;

		private readonly ClickButtonView _clickButtonView;

		private readonly Action _onOpenConquestDialog;

		private readonly InputActions _inputActions;

		private readonly ClanModel _clanModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private bool _isInProgress;

		public ConquestSectorClickInputUpdater(GlobalModel globalModel, RealmModel realmModel, IRoomConnection regionUser, ClanLocalization clanLocalization, ClickButtonView clickButtonView, Action onOpenConquestDialog, InputActions inputActions)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendCancelBet_003Ed__13))]
		private void SendCancelBet(SectorDescription sectorDescription)
		{
		}
	}
}
