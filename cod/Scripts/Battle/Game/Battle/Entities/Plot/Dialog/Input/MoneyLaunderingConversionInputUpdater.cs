using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Shared.Models;
using Models.Models.Coins;
using Models.Models.MoneyWorkbenchModel;
using Network.Connection;

namespace Game.Battle.Entities.Plot.Dialog.Input
{
	public class MoneyLaunderingConversionInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySetLaunderingActive_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public bool active;

			public MoneyLaunderingConversionInputUpdater _003C_003E4__this;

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

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _modelEntityId;

		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private readonly MoneyLaunderingConversionView _view;

		private readonly IMoneyWorkbenchModel _moneyWorkbenchModel;

		private readonly IRoomConnection _battleConnection;

		private readonly IUpdater[] _update;

		private bool _isRequested;

		public MoneyLaunderingConversionInputUpdater(int modelEntityId, CoinsAccessModel coinsAccessModel, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, MoneyLaunderingConversionView view, IMoneyWorkbenchModel moneyWorkbenchModel, IRoomConnection battleConnection)
		{
		}

		public void Update()
		{
		}

		private void OnClickBtnHandler(bool active)
		{
		}

		[AsyncStateMachine(typeof(_003CTrySetLaunderingActive_003Ed__14))]
		private void TrySetLaunderingActive(bool active)
		{
		}
	}
}
