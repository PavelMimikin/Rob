using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Network.Connection;

namespace Game.Battle.Entities.Plot.Dialog.Input
{
	public class MoneyLaunderingDepositInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTakeDirtyCash_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MoneyLaunderingDepositInputUpdater _003C_003E4__this;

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

		private readonly MoneyLaunderingDepositView _view;

		private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private readonly int _modelEntityId;

		private readonly IRoomConnection _battleConnection;

		private readonly GlobalUISoundModel _globalUiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly IUpdater[] _update;

		private bool _isRequested;

		public MoneyLaunderingDepositInputUpdater(MoneyLaunderingDepositView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, int takeCashStep, int modelEntityId, IRoomConnection battleConnection, GlobalModel globalModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void OnChangeValueButtonClickHandler(int delta)
		{
		}

		private void OnTakeButtonClickHandler()
		{
		}

		private void ChangeValue(int delta)
		{
		}

		[AsyncStateMachine(typeof(_003CTakeDirtyCash_003Ed__14))]
		private void TakeDirtyCash()
		{
		}
	}
}
