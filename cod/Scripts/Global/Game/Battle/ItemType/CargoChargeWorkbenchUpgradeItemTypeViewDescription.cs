using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	public class CargoChargeWorkbenchUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
	{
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
