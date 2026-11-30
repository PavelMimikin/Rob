using System.Collections.Generic;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Target;
using Kefir.InspectorAttributes;
using Models.References.MoneyWorkbench;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.Plot
{
	public class MoneyWorkbenchView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _machinesStateGroup;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }

		[field: SerializeField]
		public List<UpgradeSlotContent<MoneyWorkbenchSpeedupUpgradeSlotDescription>> SpeedupSlotsUpgradeContents { get; private set; }

		[field: SerializeField]
		public PoopPileNodeView PoopPileNodeView { get; private set; }

		[field: TooltipIcon("Куча наличности верстака отмывки — отображает текущую сумму. Устанавливается при генерации", null)]
		[field: SerializeField]
		private CashLootNodeView _cashLootNodeView { get; set; }

		public void SetWorkbenchMachinesState(bool active)
		{
		}

		public void SetCashPileStateByAmount(int amount)
		{
		}
	}
}
