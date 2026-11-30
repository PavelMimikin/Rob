using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "PlotBuildingSpecialModuleItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PlotBuildingSpecialModuleItemTypeViewDescription")]
	public class PlotBuildingSpecialModuleItemTypeViewDescription : InventoryItemTypeViewDescription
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
