using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Models;
using Game.Shared;
using Models.References.Realm;
using Network.Connection;
using Network.Connections;

namespace Game.Realm.BuySettlement
{
	public class BuySettlementModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BuySettlementModelUpdater _003C_003E4__this;

			private TierDescription _003Ctier_003E5__2;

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

		private readonly BuySettlementDialogModel _model;

		private readonly IRoomConnection _regionUserConnection;

		private readonly RegionUserModel _regionUserModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly GlobalModel _globalModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private bool _isInProgress;

		private bool _isInitialized;

		public BuySettlementModelUpdater(BuySettlementDialogModel model, IRoomConnections roomConnections, GlobalModel globalModel, NetworkStatusModel networkStatusModel, GlobalLocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__10))]
		private void SendMessage()
		{
		}
	}
}
