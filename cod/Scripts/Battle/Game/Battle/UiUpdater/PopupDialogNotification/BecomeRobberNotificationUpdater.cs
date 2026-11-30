using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Party;
using Game.Global.PopupNotificationDialog;
using Game.Global.Social;
using Game.Shared.Models;
using Models.References.Party;
using Network.Connection;

namespace Game.Battle.UiUpdater.PopupDialogNotification
{
	public class BecomeRobberNotificationUpdater : IUpdater
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		private class BecomeRobberFingerprint : IEquatable<BecomeRobberFingerprint>
		{
			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long EntityId { get; set; }

			public long EndTs { get; set; }

			public BecomeRobberFingerprint(long EntityId, long EndTs)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(BecomeRobberFingerprint left, BecomeRobberFingerprint right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BecomeRobberFingerprint left, BecomeRobberFingerprint right)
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
			public virtual bool Equals(BecomeRobberFingerprint other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BecomeRobberFingerprint(BecomeRobberFingerprint original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long EntityId, out long EndTs)
			{
				EntityId = default(long);
				EndTs = default(long);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BecomeRobberNotificationUpdater _003C_003E4__this;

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

		private readonly PopupNotificationsModel _popupNotificationsModel;

		private readonly PersonalNotificationModel _personalNotification;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PopupNotificationKeys _popupNotificationKeys;

		private readonly UnavailableTargetActionsKeys _unavailableTargetActionsKeys;

		private readonly IRoomConnection _roomConnection;

		private readonly SocialModel _socialModel;

		private BecomeRobberFingerprint _fingerprint;

		private PopupNotification.Default _model;

		private bool _isAutoApplied;

		private bool _isProgress;

		public BecomeRobberNotificationUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, INow now, LocalizationKeys localizationKeys, IRoomConnection roomConnection, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}

		private void TryRemoveNotification()
		{
		}

		private void RemoveNotification()
		{
		}

		private void TryAddNotification()
		{
		}

		private void OnAccept()
		{
		}

		private bool TryAccept()
		{
			return false;
		}

		private void OnDecline()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__23))]
		private void SendMessage(PartyReadyCheckStatusDescription status)
		{
		}
	}
}
