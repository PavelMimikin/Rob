using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Framework.Value.Values;
using Game.Battle;
using Game.Global;
using Game.Global.Cinematic;
using Game.Global.EpicOnlineServices;
using Game.Global.Models;
using Game.Shared;
using GameStates;
using Models.Models.RegionUserBattleRoom;
using Network.Connection;

namespace Game.Network
{
	public class BattleReadyForInitUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadyForInit_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattleReadyForInitUpdater _003C_003E4__this;

			private bool _003CisReconnectToActiveSession_003E5__2;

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

		private const long _plotUnderConstructionCooldown = 1000L;

		private readonly GameModel _gameModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly ConnectGameLoggerModel _connectGameLoggerModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly RoomConnectionInfo _roomConnectionInfo;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly EosAntiCheatModel _eosAntiCheatModel;

		private readonly StartGameModel _startGameModel;

		private readonly IntroCinematicModel _introCinematicModel;

		private readonly INow _now;

		private bool _inProcess;

		private bool _isReady;

		private long _cooldownEndTs;

		public BattleReadyForInitUpdater(GameModel gameModel, IRoomConnection roomConnectionsBattle, ConnectGameLoggerModel connectGameLoggerModel)
		{
		}

		public void Update()
		{
		}

		private bool IsStartGameIntroInProgress()
		{
			return false;
		}

		private bool IsConnectedToOtherRoom()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CReadyForInit_003Ed__19))]
		private void ReadyForInit()
		{
		}

		private static bool IsAlreadyReadyOnServer(IValue reason)
		{
			return false;
		}
	}
}
