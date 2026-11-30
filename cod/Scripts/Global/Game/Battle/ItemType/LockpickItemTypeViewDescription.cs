using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "LockpickItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/LockpickItemTypeViewDescription")]
	public class LockpickItemTypeViewDescription : InventoryItemTypeViewDescription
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
