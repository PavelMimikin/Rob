using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.ContextActions;
using Game.Global.ModalDialog.TransferCoin;
using Game.UI;
using Inputs;
using Models.Models.Coins;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Realm;
using Network.Connections;
using UI.InputValidators;
using UnityEngine.Localization;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanDialogInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnClickAcceptRequest_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanDialogInputUpdater _003C_003E4__this;

			public int slot;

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
		private struct _003COnClickDeclineRequest_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanDialogInputUpdater _003C_003E4__this;

			public int slot;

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
		private struct _003COnLeaveConfirm_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanDialogInputUpdater _003C_003E4__this;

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
		private struct _003COnMakeLeaderConfirm_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanDialogInputUpdater _003C_003E4__this;

			public long memberPublicId;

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
		private struct _003COnTransferCoins_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanDialogInputUpdater _003C_003E4__this;

			public ModalTransferCoinModel modalTransferCoinModel;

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

		private readonly ClanDialogView _dialogView;

		private readonly InputActions _inputActions;

		private readonly ClanDialogModel _dialogModel;

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly IRoomConnections _roomConnections;

		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly ClanRankViewDescriptions _clanRankViewDescriptions;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler;

		private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler;

		private bool _isProgress;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			get
			{
				return null;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public ClanDialogInputUpdater(ClanDialogView dialogView, InputActions inputActions, ClanDialogModel dialogModel, GlobalModel globalModel, ClickableItemsModel<EnumValue<ClanMemberSlotDescription>> participantsClickableModel, ClickableListModel leaveClickableModel, ClickableItemsModel<int> requestAcceptsClickableModel, ClickableItemsModel<int> requestDeclinesClickableModel, ClickableItemsModel<EnumValue<ClanConquestObjectTypeDescription>> protectionsClickableModel, ClickableItemsModel<EnumValue<SectorDescription>> protectionsSectorsClickableModel, ClickableItemsModel<ProtectionContext> showdownsClickableModel, ClickableItemsModel<ProtectionContext> betsClickableModel, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, ICoinsReadonlyModel coinsModel, CoinsAccessModel coinsAccessModel, Func<bool> hasActiveVehicle, TextValidator validator)
		{
		}

		private void OnRemoveFromBlacklist()
		{
		}

		private void OnAddToBlackList()
		{
		}

		private void OnWhisper()
		{
		}

		private void OnTransferFinances()
		{
		}

		[AsyncStateMachine(typeof(_003COnTransferCoins_003Ed__19))]
		private void OnTransferCoins(ModalTransferCoinModel modalTransferCoinModel)
		{
		}

		private void OnInviteToParty()
		{
		}

		private void OnMakeALeader()
		{
		}

		[AsyncStateMachine(typeof(_003COnMakeLeaderConfirm_003Ed__22))]
		private void OnMakeLeaderConfirm(long memberPublicId)
		{
		}

		private void OnSetRights()
		{
		}

		private void OnKickOut()
		{
		}

		private void OnLeave()
		{
		}

		private bool CheckLeaveFromClan(out LocalizedString failReason)
		{
			failReason = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003COnLeaveConfirm_003Ed__27))]
		private void OnLeaveConfirm()
		{
		}

		private void ClearParticipant()
		{
		}

		private void OnClickParticipant(EnumValue<ClanMemberSlotDescription> slot)
		{
		}

		[AsyncStateMachine(typeof(_003COnClickAcceptRequest_003Ed__30))]
		private void OnClickAcceptRequest(int slot)
		{
		}

		[AsyncStateMachine(typeof(_003COnClickDeclineRequest_003Ed__31))]
		private void OnClickDeclineRequest(int slot)
		{
		}

		private void OnClose()
		{
		}

		private void CloseOrInfoOpen()
		{
		}

		private void CloseOrAppointmentsOpen()
		{
		}

		private void OnEdit()
		{
		}

		private bool IsInputFieldFocused()
		{
			return false;
		}
	}
}
