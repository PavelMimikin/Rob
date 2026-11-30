using Game.Global.Rare;
using Game.Global.UI;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemRareView : MonoBehaviour, IItemRareView
	{
		[SerializeField]
		private RareView[] _rareViews;

		public void SetRarity(RarityItem rarity)
		{
		}
	}
}
