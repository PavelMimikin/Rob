using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.MoneyWorkbenchModel;
using Models.Prediction.BattleInput;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Plot
{
	public class CashLootNodeTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPoop_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CashLootNodeTargetActions _003C_003E4__this;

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

		[CompilerGenerated]
		private readonly TargetAction _003CUseAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CBuilderAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRemovePoopPileAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CStealAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CPoopAction_003Ek__BackingField;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly IRoomConnection _battleConnection;

		private readonly int _entityId;

		private bool _isPoopRequested;

		public TargetAction UseAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAction_003Ek__BackingField;
			}
		}

		public TargetAction BuilderAction
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderAction_003Ek__BackingField;
			}
		}

		public TargetAction RemovePoopPileAction
		{
			[CompilerGenerated]
			get
			{
				return _003CRemovePoopPileAction_003Ek__BackingField;
			}
		}

		public TargetAction StealAction
		{
			[CompilerGenerated]
			get
			{
				return _003CStealAction_003Ek__BackingField;
			}
		}

		public TargetAction PoopAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPoopAction_003Ek__BackingField;
			}
		}

		public CashLootNodeTargetActions(GlobalModel globalModel, BattleModel battleModel, IMoneyWorkbenchModel moneyWorkbench, BattleScreenContent battleScreenContent, IRoomConnection battleConnection)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void Loot()
		{
		}

		private void Use()
		{
		}

		private void OpenInventory()
		{
		}

		private void OpenBuilder()
		{
		}

		[AsyncStateMachine(typeof(_003CPoop_003Ed__29))]
		private void Poop()
		{
		}

		private void RemovePoopPile()
		{
		}
	}
}
