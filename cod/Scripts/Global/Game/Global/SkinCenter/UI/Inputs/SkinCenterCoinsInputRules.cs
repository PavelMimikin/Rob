using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Global.Localization;
using Game.Global.Offers;
using Models.References;
using Models.References.Transaction;

namespace Game.Global.SkinCenter.UI.Inputs
{
	public class SkinCenterCoinsInputRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnCoinsPackClickConfirmed_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterCoinsInputRules _003C_003E4__this;

			public TransactionDescription transaction;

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

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly CryptoCoinsPackViewDescriptions _cryptoCoinsPackViewDescriptions;

		private readonly InputActions.BattleActions _inputActions;

		private bool _isInProgress;

		public SkinCenterCoinsInputRules(GlobalModel globalModel, GlobalLocalizationKeys localizationKeys, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, InputActions.BattleActions inputActions)
		{
		}

		public void OnCoinsPackClicked(CryptoCoinsPackDescription coinsPackToBuy)
		{
		}

		[AsyncStateMachine(typeof(_003COnCoinsPackClickConfirmed_003Ed__7))]
		private void OnCoinsPackClickConfirmed(TransactionDescription transaction)
		{
		}
	}
}
