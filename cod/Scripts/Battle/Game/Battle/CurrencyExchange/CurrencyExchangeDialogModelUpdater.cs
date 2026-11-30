using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Network.Connections;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRequestInfo_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CurrencyExchangeDialogModelUpdater _003C_003E4__this;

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

		private readonly CurrencyExchangeDialogModel _dialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IRoomConnections _roomConnections;

		private readonly ISetNow _now;

		private bool _isRequesting;

		private bool _isDisposed;

		public CurrencyExchangeDialogModelUpdater(BattleModel battleModel, IRoomConnections roomConnections, ISetNow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateAvailability()
		{
		}

		private void UpdateAmounts()
		{
		}

		[AsyncStateMachine(typeof(_003CRequestInfo_003Ed__10))]
		private void RequestInfo()
		{
		}
	}
}
