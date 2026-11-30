using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "MedicineItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/MedicineItemTypeDescription")]
	public class MedicineItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public LocalizedString HealingAmount { get; private set; }

		[field: SerializeField]
		public LocalizedString Regenerate { get; private set; }

		[field: SerializeField]
		public LocalizedString Duration { get; private set; }

		[field: SerializeField]
		public LocalizedString Seconds { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
