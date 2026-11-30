using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "CryptoWorkbenchUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CryptoWorkbenchUpgradeItemTypeViewDescription")]
	public class CryptoWorkbenchUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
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
