using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Common;
using Game.Global.ModalDialog;
using Network.Connections;
using UI;
using UI.InputValidators;

namespace Game.Global.Clan.ClanDialog.Updater
{
	public class ClanInviteInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnInviteConfirm_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanInviteInputUpdater _003C_003E4__this;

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

		private const int _publicIdMinLength = 8;

		private static readonly int _publicIdMaxLength;

		private readonly GlobalModel _globalModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanLocalization _clanLocalization;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly IUpdater _clickUpdater;

		private readonly ModalInputFieldModel _modalInputField;

		private readonly string _originalValue;

		private bool _isProgress;

		public ClanInviteInputUpdater(GlobalModel globalModel, ClanDialogModel dialogModel, IRoomConnections roomConnections, ClanLocalization clanLocalization, ClickButtonView inviteButtonView, GlobalScreenContent globalScreenContent, TextValidator validator)
		{
		}

		private void OnInvite()
		{
		}

		private Action WrapInputConfirm(Action confirm, ModalInputFieldModel inputField)
		{
			return null;
		}

		private bool FinalValidation(string input, out IText error)
		{
			error = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003COnInviteConfirm_003Ed__15))]
		private void OnInviteConfirm()
		{
		}

		private void OnInviteCancel()
		{
		}

		public void Update()
		{
		}
	}
}
