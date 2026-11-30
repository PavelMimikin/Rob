using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench.Slot
{
	public class CargoProductionWorkbenchSlotTargetActions
	{
		private readonly PersonalNotificationModel _notification;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _slotEntityId;

		private readonly BattleInputModel _battleInputModel;

		[CompilerGenerated]
		private readonly TargetAction _003CTake_003Ek__BackingField;

		public TargetAction Take
		{
			[CompilerGenerated]
			get
			{
				return _003CTake_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchSlotTargetActions(int slotEntityId, CargoProductionWorkbenchResultCargoSlotModel slot, BattleModel battle, BattleScreenContent content, GlobalModel globalModel)
		{
		}

		private void TakeSlot()
		{
		}

		private void LootInvalid(LocalizedString term, PersonalNotificationActionIds id)
		{
		}
	}
}
