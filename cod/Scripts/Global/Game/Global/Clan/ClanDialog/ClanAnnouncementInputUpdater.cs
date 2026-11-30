using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Network.Connections;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanAnnouncementInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnSave_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanAnnouncementInputUpdater _003C_003E4__this;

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

		private readonly ClanDialogModel _dialogModel;

		private readonly ClanAnnouncementView _view;

		private readonly IRoomConnections _roomConnections;

		private readonly ClanLocalization _clanLocalization;

		private readonly IUpdater _updaters;

		private bool _isProgress;

		public ClanAnnouncementInputUpdater(GlobalModel globalModel, ClanDialogModel dialogModel, ClanAnnouncementView view, InputActions inputs, IRoomConnections roomConnections, ClanLocalization clanLocalization)
		{
		}

		private void OnSwapEdit()
		{
		}

		private void OnEndEdit()
		{
		}

		[AsyncStateMachine(typeof(_003COnSave_003Ed__10))]
		private void OnSave()
		{
		}

		public void Update()
		{
		}
	}
}
