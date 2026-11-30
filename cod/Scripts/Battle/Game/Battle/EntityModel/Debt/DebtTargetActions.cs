using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Models.Messages.Debt;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Debt
{
	public class DebtTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPay_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public DebtTargetActions _003C_003E4__this;

			private PayDebtMessage _003Cmessage_003E5__2;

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

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _roomConnection;

		private readonly NotificationError _notificationError;

		private readonly int _debtCollectorEntityId;

		private bool _isRequesting;

		[CompilerGenerated]
		private readonly TargetAction _003CPayAction_003Ek__BackingField;

		public TargetAction PayAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPayAction_003Ek__BackingField;
			}
		}

		public DebtTargetActions(GlobalModel globalModel, IRoomConnection roomConnection, BattleScreenContent battleScreenContent, int debtCollectorEntityId)
		{
		}

		[AsyncStateMachine(typeof(_003CPay_003Ed__9))]
		private void Pay()
		{
		}

		private void MarkRewardSkinsAsNewlyUnlocked()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
