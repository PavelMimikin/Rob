using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core.Updater;
using Game.Common;
using Game.Global.Mail.Models;
using Game.Global.Mail.Views;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Game.UI;
using Inputs;
using Models.Models.Coins;
using Models.Models.Mail;
using Network.Connection;

namespace Game.Global.Mail.Updaters
{
	public class MailInputHandler : IInputHandler
	{
		[Flags]
		private enum ClaimIssues
		{
			None = 0,
			BlockedByLocation = 1,
			NotEnoughSpace = 2,
			RequestFailed = 4,
			NeedBankAccount = 8
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CClaimMail_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<ClaimIssues> _003C_003Et__builder;

			public MailModel mail;

			public MailInputHandler _003C_003E4__this;

			private ClaimIssues _003Cissues_003E5__2;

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
		private struct _003COnClaimButtonClicked_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MailInputHandler _003C_003E4__this;

			private TaskAwaiter<ClaimIssues> _003C_003Eu__1;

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
		private struct _003CRemoveMails_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MailInputHandler _003C_003E4__this;

			public List<int> mailIds;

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

		private readonly MailDialogModel _model;

		private readonly MailboxModel _mailboxModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly IRoomConnection _roomConnection;

		private readonly IMailClaimAttachmentsStrategy _claimAttachmentsStrategy;

		private readonly MailAttachmentOwnedSkins _ownedSkins;

		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly InputActions.BattleActions _actions;

		private bool _isInProgress;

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

		public MailInputHandler(GlobalModel globalModel, MailDialogModel model, MailDialogView view, ClickableItemsModel<int> clickableItemsModel, InputActions.BattleActions actions, MailboxModel mailboxModel, GlobalScreenContent globalScreenContent, MailAttachmentOwnedSkins ownedSkins, CoinsAccessModel coinsAccessModel, IRoomConnection roomConnection, IMailClaimAttachmentsStrategy claimAttachmentsStrategy, PointerButtonsItemModel tooltipItemsModel, TooltipModel tooltipModel)
		{
		}

		private void OnExitButtonClicked()
		{
		}

		private void OnMailClicked(int mailId)
		{
		}

		[AsyncStateMachine(typeof(_003COnClaimButtonClicked_003Ed__14))]
		private void OnClaimButtonClicked()
		{
		}

		[AsyncStateMachine(typeof(_003CClaimMail_003Ed__15))]
		private Task<ClaimIssues> ClaimMail(MailModel mail)
		{
			return null;
		}

		private void ShowClaimIssuesNotifications(ClaimIssues issues)
		{
		}

		private void OnRemoveButtonClicked()
		{
		}

		private void OnDeleteReadMailButtonClicked()
		{
		}

		[AsyncStateMachine(typeof(_003CRemoveMails_003Ed__19))]
		private void RemoveMails(List<int> mailIds)
		{
		}
	}
}
