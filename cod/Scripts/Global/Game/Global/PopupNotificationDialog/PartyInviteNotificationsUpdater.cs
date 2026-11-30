using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using ClientCore.Models.DelayedResponsesModel;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Localization;
using Game.Global.Party;
using Game.Global.Social;
using Game.Shared.Models;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Global.PopupNotificationDialog
{
	public class PartyInviteNotificationsUpdater : IUpdater
	{
		private class InviteNotificationFingerprint : IEquatable<InviteNotificationFingerprint>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public PartyIncomingInviteModel InviteModel { get; set; }

			public long PublicId { get; set; }

			public long EndTs { get; set; }

			public string PartyId { get; set; }

			public InviteNotificationFingerprint(PartyIncomingInviteModel InviteModel, long PublicId, long EndTs, string PartyId)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(InviteNotificationFingerprint left, InviteNotificationFingerprint right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(InviteNotificationFingerprint left, InviteNotificationFingerprint right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(InviteNotificationFingerprint other)
			{
				return false;
			}

			[CompilerGenerated]
			protected InviteNotificationFingerprint([System.Runtime.CompilerServices.Nullable(1)] InviteNotificationFingerprint original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PartyIncomingInviteModel InviteModel, out long PublicId, out long EndTs, out string PartyId)
			{
				InviteModel = null;
				PublicId = default(long);
				EndTs = default(long);
				PartyId = null;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnAcceptInvite_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PartyInviteNotificationsUpdater _003C_003E4__this;

			public string partyId;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnDeclineInvite_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PartyInviteNotificationsUpdater _003C_003E4__this;

			public string partyId;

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

		private readonly PopupNotificationsModel _popupNotificationsModel;

		private readonly INow _now;

		private readonly PopupNotificationKeys _popupNotificationKeys;

		private readonly IRoomConnection _regionUser;

		private readonly PartyLocalization _partyLocalization;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly HashSet<InviteNotificationFingerprint> _toRemove;

		private readonly Dictionary<InviteNotificationFingerprint, PopupNotification> _models;

		private readonly SocialModel _socialModel;

		private bool _isProgress;

		public PartyInviteNotificationsUpdater(GlobalModel globalModel, INow now, PopupNotificationKeys popupNotificationKeys, IRoomConnection regionUser, IRegisterDisposable registerDisposable, PartyLocalization partyLocalization)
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

		[AsyncStateMachine(typeof(_003COnDeclineInvite_003Ed__19))]
		private void OnDeclineInvite(string partyId)
		{
		}

		[AsyncStateMachine(typeof(_003COnAcceptInvite_003Ed__20))]
		private void OnAcceptInvite(string partyId)
		{
		}

		private void ParseResponse(string value)
		{
		}

		private void Notify(LocalizedString localizedString)
		{
		}
	}
}
