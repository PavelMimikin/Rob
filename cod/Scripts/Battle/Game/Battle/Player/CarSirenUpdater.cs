using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.EntityModel.Car;
using Game.Battle.Inputs;
using Network.Connection;

namespace Game.Battle.Player
{
	public class CarSirenUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarSirenUpdater _003C_003E4__this;

			public CarEntityModel carEntityModel;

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

		private readonly InputModel _carSirenInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IRoomConnection _roomConnection;

		private bool _isRequest;

		public CarSirenUpdater(InputModel carSirenInputModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__6))]
		private void SendMessage(CarEntityModel carEntityModel)
		{
		}
	}
}
