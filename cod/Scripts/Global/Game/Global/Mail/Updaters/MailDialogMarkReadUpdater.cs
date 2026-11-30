using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global.Mail.Models;
using Models.Models.Mail;
using Network.Connection;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogMarkReadUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CMarkRead_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MailDialogMarkReadUpdater _003C_003E4__this;

			public int mailId;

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

		private readonly MailboxModel _mailboxModel;

		private readonly MailDialogModel _dialogModel;

		private readonly IRoomConnection _roomConnection;

		private int _wasSelectedMailId;

		public MailDialogMarkReadUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CMarkRead_003Ed__6))]
		private void MarkRead(int mailId)
		{
		}
	}
}
