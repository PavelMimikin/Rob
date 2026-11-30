using ColorTheme;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemCountView : MonoBehaviour, IItemEnoughMoneyView
	{
		[SerializeField]
		private TextMeshProUGUI _count;

		[SerializeField]
		private GraphicsPalette _countPalette;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		private bool _isEnoughMoney;

		public void SetCount(string textValue)
		{
		}

		public void ClearCount()
		{
		}

		public void SetEnoughMoney(bool enable)
		{
		}

		private void UpdateColors()
		{
		}
	}
}
