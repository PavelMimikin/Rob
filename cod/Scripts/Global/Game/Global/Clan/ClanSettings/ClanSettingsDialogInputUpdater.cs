using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core.Updater;
using Game.Global.Clan.Model;
using Game.UI;
using Inputs;
using Network.Connections;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsDialogInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnCreate_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanSettingsDialogInputUpdater _003C_003E4__this;

			private string _003Cname_003E5__2;

			private string _003Ctag_003E5__3;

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
		private struct _003COnSave_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanSettingsDialogInputUpdater _003C_003E4__this;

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

		private readonly ClanSettingsDialogView _dialogView;

		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly int _emblemsPerPage;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanLocalization _clanLocalization;

		private readonly ICoinsReadonlyModel _coinsModel;

		private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler;

		private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler;

		private readonly ClanModel _clanModel;

		private readonly UserTimeModel _timeModel;

		private bool _isProcess;

		private bool _hasClan;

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

		public ClanSettingsDialogInputUpdater(GlobalModel globalModel, ClanSettingsDialogView dialogView, InputActions inputActions, ClanSettingsDialogModel dialogModel, ClickableItemsModel<int> emblemClickableItemsModel, int emblemsPerPage, IRoomConnections roomConnections, ClanLocalization clanLocalization, ICoinsReadonlyModel coinsModel)
		{
		}

		private void OnEmblemClicked(int index)
		{
		}

		private void OnCreateAndEdit()
		{
		}

		[AsyncStateMachine(typeof(_003COnCreate_003Ed__16))]
		private void OnCreate()
		{
		}

		[AsyncStateMachine(typeof(_003COnSave_003Ed__17))]
		private void OnSave()
		{
		}

		private void OnNextPage()
		{
		}

		private void OnPrevPage()
		{
		}

		private void OnClose()
		{
		}

		private bool IsEditingText()
		{
			return false;
		}

		private bool IsSubmitTriggered()
		{
			return false;
		}

		private bool IsInputFieldFocused()
		{
			return false;
		}
	}
}
