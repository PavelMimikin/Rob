using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inputs;
using Models.References;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Player
{
	public class PingMarkerInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PingMarkerInputUpdater _003C_003E4__this;

			public PingMarkTypeDescription type;

			public Vector3 pos;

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

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly InputModel _pingInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly PingMarkerCollidersModel _pingMarkerCollidersModel;

		private readonly IRoomConnection _roomConnection;

		private readonly RaycastHit[] _hitResults;

		private bool _isProgress;

		private readonly int _layerMaskRaycast;

		public PingMarkerInputUpdater(BattleModel battleModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__11))]
		private void SendMessage(PingMarkTypeDescription type, Vector3 pos)
		{
		}
	}
}
