using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	public class CargoOpenWorkbenchUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public LocalizedString AdditionalSlotStatName { get; private set; }

		[field: SerializeField]
		public LocalizedString SpeedUpStatName { get; private set; }

		[field: SerializeField]
		public LocalizedString SpeedUpStatValue { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
