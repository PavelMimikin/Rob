using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global.ModalDialog;
using Game.Shared.Models;
using Game.UI;
using Inputs;
using Models.References.Clan;
using Network.Connections;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogInputUpdater : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnClickSearch_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanSearchDialogInputUpdater _003C_003E4__this;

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
		private struct _003COnJoin_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanSearchDialogInputUpdater _003C_003E4__this;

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
		private struct _003COnSendRequest_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanSearchDialogInputUpdater _003C_003E4__this;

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

		private readonly ClanSearchDialogView _dialogView;

		private readonly ClanSearchDialogModel _dialogModel;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanLocalization _clanLocalization;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler;

		private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler;

		private bool _isInProgress;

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

		public ClanSearchDialogInputUpdater(GlobalModel globalModel, ClanSearchDialogView dialogView, InputActions inputActions, ClanSearchDialogModel dialogModel, ClickableItemsModel<string> clickableItems, IRoomConnections roomConnections, ClanLocalization clanLocalization, ModalInputFieldModel clanSearchInputFieldModel)
		{
		}

		private void OnChangeLanguage(int index)
		{
		}

		private void OnOnlyOpenedToggle(bool openedOnly)
		{
		}

		private void UpdateParametersFilter(bool openedOnly, ClanLanguageDescription language)
		{
		}

		private static bool IsMatch(bool openedOnly, ClanLanguageDescription language, ClanPreviewModel model)
		{
			return false;
		}

		private void OnClickClan(string id)
		{
		}

		private void OnSearchValueChanged()
		{
		}

		[AsyncStateMachine(typeof(_003COnClickSearch_003Ed__16))]
		private void OnClickSearch()
		{
		}

		private void OnClickSearchWithSound()
		{
		}

		[AsyncStateMachine(typeof(_003COnJoin_003Ed__18))]
		private void OnJoin()
		{
		}

		[AsyncStateMachine(typeof(_003COnSendRequest_003Ed__19))]
		private void OnSendRequest()
		{
		}

		private void OnClose()
		{
		}

		private bool IsInputFieldFocused()
		{
			return false;
		}
	}
}
