using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Party;
using Game.Global.PopupNotificationDialog;
using Game.Global.Social;
using Models.References.Party;
using Network.Connection;

namespace Game.Battle.UiUpdater.PopupDialogNotification
{
	public class PoliceReinforcementNotificationUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PoliceReinforcementNotificationUpdater _003C_003E4__this;

			public PartyReadyCheckStatusDescription status;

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

		private readonly PartyModel _partyModel;

		private readonly SocialModel _socialModel;

		private readonly PopupNotificationsModel _popupNotificationsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PopupNotificationKeys _popupNotificationKeys;

		private readonly IRoomConnection _roomConnection;

		private PopupNotification.PoliceReinforcement _model;

		private long _endTs;

		private bool _isAutoApplied;

		private bool _isProgress;

		public PoliceReinforcementNotificationUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, INow now, PopupNotificationKeys popupNotificationKeys, IRoomConnection roomConnection, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsAvailable(out long endTs)
		{
			endTs = default(long);
			return false;
		}

		private void Dispose()
		{
		}

		private void TryRemoveNotification(long endTs)
		{
		}

		private void RemoveNotification()
		{
		}

		private void TryAddNotification(long endTs)
		{
		}

		private void OnAccept()
		{
		}

		private void OnDecline()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__20))]
		private void SendMessage(PartyReadyCheckStatusDescription status)
		{
		}
	}
}
