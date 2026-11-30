using Game.Global.UI;
using Models.References.Inventory;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapCollectionItemView : MonoBehaviour
	{
		[SerializeField]
		private LineAndBackgroundRareView rareView;

		[SerializeField]
		private InventoryIconView iconView;

		[SerializeField]
		private StateGroup progressState;

		[SerializeField]
		private TextMeshProUGUI progressText;

		private int _count;

		private int _maxCount;

		private RarityItem? _rarity;

		private Sprite _sprite;

		private const int Ready = 1;

		private const int Progress = 0;

		[field: SerializeField]
		public PointerButtonView ButtonView { get; private set; }

		public void SetRarity(RarityItem rarity)
		{
		}

		public void SetIcon(Sprite sprite)
		{
		}

		public void SetProgress(int count, int maxCount)
		{
		}
	}
}
