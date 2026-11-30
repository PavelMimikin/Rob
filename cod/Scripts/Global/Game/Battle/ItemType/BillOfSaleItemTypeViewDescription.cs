using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "BillOfSaleItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/BillOfSaleItemTypeViewDescription")]
	public class BillOfSaleItemTypeViewDescription : InventoryItemTypeViewDescription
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
