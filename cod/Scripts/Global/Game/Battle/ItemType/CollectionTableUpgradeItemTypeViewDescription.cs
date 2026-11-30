using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "CollectionTableUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CollectionTableUpgradeItemTypeViewDescription")]
	public class CollectionTableUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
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
