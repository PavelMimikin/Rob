using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "ArmorPlateItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/ArmorPlateItemTypeViewDescription")]
	public class ArmorPlateItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public LocalizedString ArmorRestoreAmount { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
