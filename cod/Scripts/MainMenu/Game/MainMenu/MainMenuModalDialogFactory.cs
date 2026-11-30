using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AK.Wwise;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Game.Common;
using Game.Global;
using Game.Global.ModalDialog;
using Network.Connection;
using UI;
using UI.InputValidators;
using UnityEngine;

namespace Game.MainMenu
{
	public class MainMenuModalDialogFactory
	{
		public enum EditNicknameMode
		{
			Cancel = 0,
			Back = 1
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnNicknameSubmit_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MainMenuModalDialogFactory _003C_003E4__this;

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
		private struct _003CSetNickname_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<bool> _003C_003Et__builder;

			public MainMenuModalDialogFactory _003C_003E4__this;

			public string nickname;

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

		private readonly MainMenuModel _mainMenuModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly MainMenuScreenContent _mainMenuScreenContent;

		private readonly InputActions _inputActions;

		private readonly IRoomConnection _userRoomConnection;

		private readonly ModalInputFieldModel _nicknameInputField;

		private readonly NicknameValidationDescription _nicknameValidationDescription;

		private readonly Event _mainClick;

		private readonly GameObject _objectEventView;

		private bool _inProgress;

		private ModalDialogData _editNicknameDataModel;

		private Action _onNicknameSubmittedAction;

		private string _nicknameDraft;

		public MainMenuModalDialogFactory(GlobalModel globalModel, GameObject objectEventView, MainMenuModel mainMenuModel, GlobalScreenContent globalScreenContent, MainMenuScreenContent mainMenuScreenContent, InputActions inputActions, IRoomConnection userRoomConnection, WhitespacesTrimInputValidator inputValidator)
		{
		}

		public void ShowEarlyAccessDialog(Action onCloseAction)
		{
		}

		private void JoinDiscord()
		{
		}

		private bool NotifyValidator(string name, out IText error)
		{
			error = null;
			return false;
		}

		private bool FinalValidator(string name, out IText error)
		{
			error = null;
			return false;
		}

		public void ShowEditNickname(EditNicknameMode editNicknameMode, Action onNicknameSubmittedAction = null, Action onCancelAction = null)
		{
		}

		[AsyncStateMachine(typeof(_003COnNicknameSubmit_003Ed__20))]
		private void OnNicknameSubmit()
		{
		}

		[AsyncStateMachine(typeof(_003CSetNickname_003Ed__21))]
		private IAwaiter<bool> SetNickname(string nickname)
		{
			return null;
		}

		public void ShowQuitDialog()
		{
		}

		private void PlayClickSound()
		{
		}

		private void Quit()
		{
		}
	}
}
