using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.UI;
using Game.Shared.Models;
using Inputs;
using Models.Models.RegionUserSettlement;
using Network.Connections;
using UI;

namespace Game.Battle.EntityModel.Plot.RentDialog
{
	public class RentPlotInfoDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendBuyPlotMessage_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RentPlotInfoDialogInputHandler _003C_003E4__this;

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
		private struct _003CSendMoveBaseMessage_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RentPlotInfoDialogInputHandler _003C_003E4__this;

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

		private readonly RentPlotDialogModel _dialogModel;

		private readonly InputActions _inputActions;

		private readonly IRoomConnections _roomConnections;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly GlobalLocalizationKeys _globalLocalization;

		private readonly LocationNotificationKeys _locationNotificationKeys;

		private readonly INow _now;

		private bool _isSendingMessage;

		private readonly CompositeButtonView _submitButton;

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

		public RentPlotInfoDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, RentPlotDialogModel dialogModel, InputActions inputActions, RentPlotInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, PointerButtonsItemModel itemsForTooltipModel, BattleScreenContent battleScreenContent)
		{
		}

		private void OnRent()
		{
		}

		[AsyncStateMachine(typeof(_003CSendBuyPlotMessage_003Ed__13))]
		private void SendBuyPlotMessage()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMoveBaseMessage_003Ed__14))]
		private void SendMoveBaseMessage()
		{
		}

		private void CloseModalDialog()
		{
		}

		private void CloseDialog()
		{
		}
	}
}
