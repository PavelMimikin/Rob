using Game.Global.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Laptop.ShopBuy
{
	[CreateAssetMenu(fileName = "InventoryFilterViewDescription", menuName = "ScriptableObjects/ViewDescription/InventoryFilterViewDescription")]
	public class InventoryFilterViewDescription : ScriptableObject
	{
		[SerializeField]
		public InventoryItemTypeViewDescription[] ItemTypes;

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
