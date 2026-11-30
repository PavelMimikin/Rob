using Game.Global.Inventory;
using Models.References.Inventory;
using UI;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "PlotBuildingDecoderItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/PlotBuildingDecoderItemTypeViewDescription")]
	public class PlotBuildingDecoderItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public Text OffenseStatName { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
