using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Shared.Models;
using Models.Models.Coins;
using Network.Connection;

namespace Game.Battle.Entities.Plot.Dialog.Input
{
	public class MoneyLaunderingOutcomeTakeUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySendTransferMoneyToOwnAccount_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MoneyLaunderingOutcomeTakeUpdater _003C_003E4__this;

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

		private readonly int _modelEntityId;

		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly MoneyLaunderingOutcomeView _launderingOutcomeView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IRoomConnection _battleConnection;

		private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private bool _isRequested;

		private readonly IUpdater[] _update;

		public MoneyLaunderingOutcomeTakeUpdater(int modelEntityId, CoinsAccessModel coinsAccessModel, MoneyLaunderingOutcomeView launderingOutcomeView, GlobalUISoundModel uiSoundModel, IRoomConnection battleConnection, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel)
		{
		}

		public void Update()
		{
		}

		private void TakeMoney()
		{
		}

		[AsyncStateMachine(typeof(_003CTrySendTransferMoneyToOwnAccount_003Ed__11))]
		private void TrySendTransferMoneyToOwnAccount()
		{
		}
	}
}
