using AK.Wwise;
using Core;
using Game.Battle.Builder;
using Models.References.CargoProductionWorkbench;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchViewDescriptions : ViewDescriptions<CargoProductionWorkbenchDescription, CargoProductionWorkbenchViewDescription>
	{
		[field: SerializeField]
		public Event CargoProcess { get; private set; }

		[field: Header("Take Attention")]
		[field: SerializeField]
		public LocalizedString TakeAttentionTitle { get; private set; }

		[field: SerializeField]
		public Text TakeAttentionDescription { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeViewDescriptions ResultWeightsUpgradeSlotTypeViewDescriptions { get; private set; }

		private void OnValidate()
		{
		}
	}
}
