using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Game.Global.Social;
using Models.References.Clan;
using Network.Connection;

namespace Game.Global.PopupNotificationDialog
{
	public class ClanInviteNotificationsUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnDeclineInvite_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanInviteNotificationsUpdater _003C_003E4__this;

			public string clanId;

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

		private readonly ClanModel _clanModel;

		private readonly PopupNotificationsModel _popupNotificationsModel;

		private readonly INow _now;

		private readonly SocialModel _socialModel;

		private readonly IRoomConnection _regionUser;

		private readonly HashSet<ClanInviteSlotDescription> _toRemove;

		private readonly Dictionary<ClanInviteSlotDescription, PopupNotification.Clan> _models;

		private bool _isProgress;

		public ClanInviteNotificationsUpdater(GlobalModel globalModel, IRoomConnection regionUser, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveNotValidNotifications()
		{
		}

		private void RemoveAllNotifications()
		{
		}

		private void AddNewNotifications()
		{
		}

		[AsyncStateMachine(typeof(_003COnDeclineInvite_003Ed__13))]
		private void OnDeclineInvite(string clanId)
		{
		}
	}
}
