using Framework.Core.Collections;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Inventory
{
	public class InventoryItemTypeViewDescriptions : ScriptableObject
	{
		[SerializeField]
		private InventoryItemTypeViewDescription[] _itemTypeDescriptions;

		[field: SerializeField]
		public LocalizedString BuyPrice { get; private set; }

		[field: SerializeField]
		public LocalizedString SellPrice { get; private set; }

		[field: SerializeField]
		public LocalizedString Durability { get; private set; }

		[field: SerializeField]
		public Text PersonalRepositoryDropMessage { get; private set; }

		[field: SerializeField]
		public Text PoliceBadgeRepositoryDropMessage { get; private set; }

		[field: SerializeField]
		public RarityItem Rarity { get; private set; }

		public ReadOnly.Dictionary<InventoryItemType, InventoryItemTypeViewDescription> ItemTypeDescriptions { get; private set; }

		private void OnEnable()
		{
		}

		public InventoryItemTypeViewDescription GetTypeView(InventoryItemDescription description)
		{
			return null;
		}
	}
}
