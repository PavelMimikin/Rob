using AK.Wwise;
using Core;
using Game.Battle.Builder;
using Game.Battle.SettlementBuilder.CargoOpenWorkbench;
using Models.References.CargoOpenWorkbench;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchViewDescriptions : ViewDescriptions<CargoOpenWorkbenchDescription, CargoOpenWorkbenchViewDescription>
	{
		[field: SerializeField]
		public Event CargoPlacing { get; private set; }

		[field: SerializeField]
		public Event CargoOpeningProcess { get; private set; }

		[field: SerializeField]
		public Event CargoOpeningFinish { get; private set; }

		[field: Header("Take Attention")]
		[field: SerializeField]
		public LocalizedString TakeAttentionTitle { get; private set; }

		[field: SerializeField]
		public Text TakeAttentionDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString CantPutCargo { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public CargoOpenWorkbenchSpeedupUpgradeSlotTypeViewDescriptions SpeedupUpgradeSlotTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoOpenWorkbenchAdditionalSlotUpgradeViewDescriptions AdditionalSlotUpgradeViewDescriptions { get; private set; }

		private void OnValidate()
		{
		}
	}
}
