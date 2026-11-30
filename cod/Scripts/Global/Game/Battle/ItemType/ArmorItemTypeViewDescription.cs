using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "ArmorItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/ArmorItemTypeDescription")]
	public class ArmorItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		[field: SerializeField]
		public LocalizedString Resistance { get; private set; }

		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}
	}
}
