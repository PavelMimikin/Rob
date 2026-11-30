using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "AmmoItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/AmmoItemTypeViewDescription")]
	public class AmmoItemTypeViewDescription : InventoryItemTypeViewDescription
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
