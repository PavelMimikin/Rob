using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using ClientCore.Models.DelayedResponsesModel;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Localization;
using Game.Global.Notification;
using Game.Global.Party;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.Global.Social;
using Game.Global.StreamerMode;
using Models.Models.PublicId;
using Models.References.Party;
using Network.Connection;
using UI;
using UnityEngine.Localization;

namespace Game.Global.PopupNotificationDialog
{
	public class ReadyCheckNotificationUpdater : IUpdater
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		private class ReadyCheckNotificationFingerprint : IEquatable<ReadyCheckNotificationFingerprint>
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

			public long EndTs { get; set; }

			public ReadyCheckNotificationFingerprint(long EndTs)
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
			public static bool operator !=(ReadyCheckNotificationFingerprint left, ReadyCheckNotificationFingerprint right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ReadyCheckNotificationFingerprint left, ReadyCheckNotificationFingerprint right)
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
			public virtual bool Equals(ReadyCheckNotificationFingerprint other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ReadyCheckNotificationFingerprint(ReadyCheckNotificationFingerprint original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long EndTs)
			{
				EndTs = default(long);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ReadyCheckNotificationUpdater _003C_003E4__this;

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

		private readonly PopupNotificationsModel _notificationsModel;

		private readonly PopupNotificationKeys _popupNotificationKeys;

		private readonly IRoomConnection _roomConnection;

		private readonly INow _now;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly SocialModel _socialModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly Text<LocalizedString, string> _settlementDefaultName;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly Text _hiddenInfoLabel;

		private readonly LocationConnectionLimitNotifier _connectionLimitNotifier;

		private ReadyCheckNotificationFingerprint _fingerprint;

		private PopupNotification.Default _model;

		private bool _isProgress;

		public ReadyCheckNotificationUpdater(GlobalModel globalModel, PopupNotificationKeys popupNotificationKeys, IRoomConnection roomConnection, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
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

		private string GetLocationShortName()
		{
			return null;
		}

		private void OnDecline()
		{
		}

		private void OnReady()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__28))]
		private void SendMessage(PartyReadyCheckStatusDescription status)
		{
		}
	}
}
