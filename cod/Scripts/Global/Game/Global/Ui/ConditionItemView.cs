using Models.References.Inventory;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI
{
	public class ConditionItemView : MonoBehaviour
	{
		[SerializeField]
		private InventoryIconView _icon;

		[SerializeField]
		private LineAndBackgroundRareView _rare;

		[SerializeField]
		private StateElementBase _hasItemCondition;

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		public void Set(Sprite sprite, RarityItem rarity, int hasCount, int needCount)
		{
		}
	}
}
