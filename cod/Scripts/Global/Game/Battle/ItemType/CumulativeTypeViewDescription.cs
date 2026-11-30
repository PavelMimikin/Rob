using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "CumulativeTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CumulativeTypeViewDescription")]
	public class CumulativeTypeViewDescription : InventoryItemTypeViewDescription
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
