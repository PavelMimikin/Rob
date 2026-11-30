using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.Cheats;
using Network.Connections;

namespace Game.Battle
{
	public class SpawnHelicopterUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCheatSpawnHelicopter_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SpawnHelicopterUpdater _003C_003E4__this;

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

		private readonly IRoomConnections _roomConnections;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CheatSpawnHelicopterModel _cheatSpawnHelicopterModel;

		public SpawnHelicopterUpdater(IRoomConnections roomConnections, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CCheatSpawnHelicopter_003Ed__6))]
		private void CheatSpawnHelicopter()
		{
		}
	}
}
