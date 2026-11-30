using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "MainBuildingItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/MainBuildingItemTypeViewDescription")]
	public class MainBuildingItemTypeViewDescription : InventoryItemTypeViewDescription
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
