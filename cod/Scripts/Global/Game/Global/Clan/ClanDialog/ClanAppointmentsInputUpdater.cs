using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.UI;
using Network.Connections;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanAppointmentsInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnter_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanAppointmentsInputUpdater _003C_003E4__this;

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
		private struct _003COnCancelBet_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanAppointmentsInputUpdater _003C_003E4__this;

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

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly ClanDialogModel _dialogModel;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanLocalization _clanLocalization;

		private readonly PartyLocalization _partyLocalization;

		private readonly Func<bool> _hasActiveVehicle;

		private readonly InputActions _inputActions;

		private readonly IUpdater _updater;

		private bool _inProgress;

		public ClanAppointmentsInputUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClanDialogModel dialogModel, ClickableItemsModel<ProtectionContext> showdownsClickableModel, ClickableItemsModel<ProtectionContext> betsClickableModel, IRoomConnections roomConnections, Func<bool> hasActiveVehicle, InputActions inputActions)
		{
		}

		private void OnClickShowdownEnter(ProtectionContext protectionContext)
		{
		}

		[AsyncStateMachine(typeof(_003CEnter_003Ed__12))]
		private void Enter(ProtectionContext protectionContext)
		{
		}

		private void OnClickBetCancel(ProtectionContext protectionContext)
		{
		}

		[AsyncStateMachine(typeof(_003COnCancelBet_003Ed__14))]
		private void OnCancelBet(ProtectionContext protectionContext)
		{
		}

		public void Update()
		{
		}
	}
}
