using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "BoltCutterItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/BoltCutterItemTypeViewDescription")]
	public class BoltCutterItemTypeViewDescription : InventoryItemTypeViewDescription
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
