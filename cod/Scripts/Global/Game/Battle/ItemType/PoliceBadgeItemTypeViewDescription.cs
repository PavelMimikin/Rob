using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "PoliceBadgeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PoliceBadgeItemTypeViewDescription")]
	public class PoliceBadgeItemTypeViewDescription : InventoryItemTypeViewDescription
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
