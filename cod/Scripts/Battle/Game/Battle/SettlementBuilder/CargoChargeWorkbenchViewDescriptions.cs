using Core;
using Game.Battle.Builder;
using Game.Battle.ItemType;
using Models.References.CargoChargeWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchViewDescriptions : ViewDescriptions<CargoChargeWorkbenchDescription, CargoChargeWorkbenchViewDescription>
	{
		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public CargoChargeWorkbenchSpeedupUpgradeSlotTypeViewDescriptions SpeedupUpgradeSlotTypeViewDescriptions { get; private set; }

		private void OnValidate()
		{
		}
	}
}
