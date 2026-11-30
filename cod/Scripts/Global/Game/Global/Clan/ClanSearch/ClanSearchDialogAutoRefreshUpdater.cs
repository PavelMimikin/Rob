using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Models.Replication.ClanSummaryDataCollectionSerializer;
using Network.Connections;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogAutoRefreshUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUpdateList_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanSearchDialogAutoRefreshUpdater _003C_003E4__this;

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

		private readonly ClanSearchDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly IRoomConnections _roomConnections;

		private readonly INow _now;

		private readonly IClanSummaryDataCollectionSerializer _serializer;

		public ClanSearchDialogAutoRefreshUpdater(ClanSearchDialogModel dialogModel, ClanModel clanModel, IRoomConnections roomConnections, INow now)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CUpdateList_003Ed__7))]
		private void UpdateList()
		{
		}
	}
}
