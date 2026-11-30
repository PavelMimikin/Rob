using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "ConsumableItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/ConsumableItemTypeViewDescription")]
	public class ConsumableItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
