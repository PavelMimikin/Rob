using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "HelicopterItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/HelicopterItemTypeViewDescription")]
	public class HelicopterItemTypeViewDescription : InventoryItemTypeViewDescription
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
