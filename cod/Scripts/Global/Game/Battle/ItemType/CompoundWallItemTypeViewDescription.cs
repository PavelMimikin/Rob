using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "CompoundWallItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CompoundWallItemTypeViewDescription")]
	public class CompoundWallItemTypeViewDescription : InventoryItemTypeViewDescription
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
