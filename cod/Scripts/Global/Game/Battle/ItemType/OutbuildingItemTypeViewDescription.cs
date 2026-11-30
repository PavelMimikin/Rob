using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "OutbuildingItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/OutbuildingItemTypeViewDescription")]
	public class OutbuildingItemTypeViewDescription : InventoryItemTypeViewDescription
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
