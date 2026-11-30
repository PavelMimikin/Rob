using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "BeltItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/BeltItemTypeDescription")]
	public class BeltItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public LocalizedString SlotCount { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
