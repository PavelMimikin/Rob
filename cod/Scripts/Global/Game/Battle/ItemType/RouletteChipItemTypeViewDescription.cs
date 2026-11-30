using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "RouletteChipItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/RouletteChipItemTypeViewDescription")]
	public class RouletteChipItemTypeViewDescription : InventoryItemTypeViewDescription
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
