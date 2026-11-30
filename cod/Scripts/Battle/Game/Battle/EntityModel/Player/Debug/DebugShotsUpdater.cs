using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.DebugShots.IncomingDebugShotsModel;
using Core;
using Core.Updater;
using Models.Models.BattleCharacter;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugShotsUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendEnable_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebugShotsUpdater _003C_003E4__this;

			public bool isEnabled;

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

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IIncomingDebugShotsModel _incomingDebugShots;

		private readonly IRoomConnection _roomConnection;

		private readonly DebugShotsData _debugShotsData;

		private readonly DebugShotsView _view;

		private bool _previousIsEnabled;

		public DebugShotsUpdater(BattleScreenView battleScreenView, IBattleEntitiesModel battleEntitiesModel, IIncomingDebugShotsModel incomingDebugShots, IRegisterDisposable registerDisposable, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		private void AddNewClientShot(BattleCharacterModel model)
		{
		}

		private void ReceiveServerDebugShots()
		{
		}

		private GameObject[] GetGameObjects()
		{
			return null;
		}

		private void RecursiveClean(GameObject gameObject)
		{
		}

		private void DisableAllComponentsExceptTransform(GameObject gameObject)
		{
		}

		[AsyncStateMachine(typeof(_003CSendEnable_003Ed__13))]
		private void SendEnable(bool isEnabled)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
