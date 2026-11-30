using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Chat;
using Game.Global.Clan.Model;
using Game.Shared.Models;
using Models.References;
using Network.Connection;

namespace Game.Global.RegionUserNotification
{
	public class RegionUserReliableNotificationsUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAck_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RegionUserReliableNotificationsUpdater _003C_003E4__this;

			public ReliableNotificationDescription notification;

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

		private readonly ReliableNotificationsModel _reliableNotificationsModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly SystemChatMessageSource _systemChat;

		private readonly ClanModel _clanModel;

		private readonly IRoomConnection _regionUserConnection;

		private readonly RegionUserNotificationsLocalization _localization;

		private readonly INow _now;

		private readonly bool[] _ackProcessing;

		private long _resetFlagsAt;

		private bool _needClearProcessingFlags;

		public RegionUserReliableNotificationsUpdater(GlobalModel globalModel, INow now, IRoomConnection regionUserConnection, RegionUserNotificationsLocalization localization)
		{
		}

		public void Update()
		{
		}

		private void TryProcessNotifications(bool startupOnlyChat)
		{
		}

		[AsyncStateMachine(typeof(_003CSendAck_003Ed__13))]
		private void SendAck(ReliableNotificationDescription notification)
		{
		}

		private void ProcessNotificationInRuntime(ReliableNotificationDescription notification)
		{
		}

		private void NotifyWithChat(ReliableNotificationDescription notification)
		{
		}

		private void NotifyClanJoinedWithChat()
		{
		}
	}
}
