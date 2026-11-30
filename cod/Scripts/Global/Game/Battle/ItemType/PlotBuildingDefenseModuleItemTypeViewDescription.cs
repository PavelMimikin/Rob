using Game.Global.Inventory;
using Models.References.Inventory;
using UI;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "PlotBuildingDefenseModuleItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PlotBuildingDefenseModuleItemTypeViewDescription")]
	public class PlotBuildingDefenseModuleItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public Text DefenseStatName { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
