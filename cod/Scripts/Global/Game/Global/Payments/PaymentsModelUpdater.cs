using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;

namespace Game.Global.Payments
{
	public class PaymentsModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CApplyPlayerAuthorization_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PaymentsModelUpdater _003C_003E4__this;

			public string orderId;

			public bool authorized;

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

		private readonly IPaymentsAuthorizationProvider _authorizationProvider;

		private readonly PaymentsModel _paymentsModel;

		private readonly IPaymentsProcessor _purchaseProcessor;

		public PaymentsModelUpdater(IPaymentsAuthorizationProvider authorizationProvider, PaymentsModel paymentsModel, IPaymentsProcessor purchaseProcessor)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CApplyPlayerAuthorization_003Ed__5))]
		private void ApplyPlayerAuthorization(string orderId, bool authorized)
		{
		}
	}
}
