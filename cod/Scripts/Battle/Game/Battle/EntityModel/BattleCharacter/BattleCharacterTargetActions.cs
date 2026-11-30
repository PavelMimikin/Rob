using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.PlayerContextMenu;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Prediction.BattleInput;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAcceptBribeMessage_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattleCharacterTargetActions _003C_003E4__this;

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

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PlayerContextMenuModel _playerContextMenuModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly NotificationKeys _notificationKeys;

		private readonly IRoomConnection _roomConnectionBattle;

		private bool _isSendingAcceptBribe;

		[CompilerGenerated]
		private readonly TargetAction _003CArrest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CInterruptArrested_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CContextInteraction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRevive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetAction _003CInterruptArrestedUnavailableRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CAcceptBribe_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CForceArrest_003Ek__BackingField;

		public TargetAction Arrest
		{
			[CompilerGenerated]
			get
			{
				return _003CArrest_003Ek__BackingField;
			}
		}

		public TargetAction InterruptArrested
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrested_003Ek__BackingField;
			}
		}

		public TargetAction ContextInteraction
		{
			[CompilerGenerated]
			get
			{
				return _003CContextInteraction_003Ek__BackingField;
			}
		}

		public TargetAction Revive
		{
			[CompilerGenerated]
			get
			{
				return _003CRevive_003Ek__BackingField;
			}
		}

		public ITargetAction InterruptArrestedUnavailableRole
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrestedUnavailableRole_003Ek__BackingField;
			}
		}

		public TargetAction AcceptBribe
		{
			[CompilerGenerated]
			get
			{
				return _003CAcceptBribe_003Ek__BackingField;
			}
		}

		public TargetAction ForceArrest
		{
			[CompilerGenerated]
			get
			{
				return _003CForceArrest_003Ek__BackingField;
			}
		}

		public BattleCharacterTargetActions(BattleScreenContent battleScreenContent, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, BattleCharacterModel battleCharacterModel, GlobalUISoundModel uiSoundModel, IRoomConnection roomConnectionBattle)
		{
		}

		private void ArrestAction()
		{
		}

		private void ReviveAction()
		{
		}

		private void InterruptArrestedAction()
		{
		}

		private void ForceArrestAction()
		{
		}

		private void AcceptBribeAction()
		{
		}

		[AsyncStateMachine(typeof(_003CSendAcceptBribeMessage_003Ed__17))]
		private void SendAcceptBribeMessage()
		{
		}

		private void ContextInteractionAction()
		{
		}

		private void UnavailableArrest(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void UnavailableInterruptArrest()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
