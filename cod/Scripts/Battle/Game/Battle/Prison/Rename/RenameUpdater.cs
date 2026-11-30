using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Common;
using Game.Global;
using Game.Global.ModalDialog;
using Game.Global.Prison;
using Network.Connection;
using UI;
using UI.InputValidators;

namespace Game.Battle.Prison.Rename
{
	public class RenameUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendRename_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RenameUpdater _003C_003E4__this;

			public ModalDialogData dialogData;

			public string nickname;

			public ModalInputFieldModel inputField;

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

		private readonly InputModel _renameInputModel;

		private readonly IRoomConnection _userRoomConnection;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly PrisonLocalization _localization;

		private readonly NicknameValidationDescription _validationDescription;

		private readonly IDisposableContent<WhitespacesTrimInputValidator> _validatorContent;

		private bool _isDialogOpened;

		private bool _isSending;

		private bool _isWaitingResult;

		private bool _wasRenameStarted;

		private string _requestedNickname;

		public RenameUpdater(GlobalModel globalModel, InputModel renameInputModel, IRoomConnection userRoomConnection, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void OpenDialog()
		{
		}

		private bool CanSubmit()
		{
			return false;
		}

		private void Submit(ModalInputFieldModel inputField, ModalDialogData dialogData)
		{
		}

		[AsyncStateMachine(typeof(_003CSendRename_003Ed__17))]
		private void SendRename(string nickname, ModalInputFieldModel inputField, ModalDialogData dialogData)
		{
		}

		private void UpdateResult()
		{
		}

		private void FinishWaitingResult(Text notification)
		{
		}

		private void OnDialogClosed()
		{
		}

		private bool ValidateAdvice(string name, out IText error)
		{
			error = null;
			return false;
		}

		private bool ValidateFinal(string name, out IText error)
		{
			error = null;
			return false;
		}
	}
}
