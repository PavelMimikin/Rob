using ColorTheme;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemAmmoView : MonoBehaviour, IItemEnoughMoneyView
	{
		[SerializeField]
		private TextMeshProUGUI _ammoCount;

		[SerializeField]
		private GraphicsPalette _ammoPalette;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		[SerializeField]
		private ColorStyleViewDescription _notEnoughMoneyStyle;

		private bool _isEnoughMoney;

		private int _ammoCountValue;

		private bool? _isShow;

		public void Reset()
		{
		}

		public void SetAmmoCount(int value, string ammoSymbol, ItemAmmoType itemAmmoType)
		{
		}

		public void Hide()
		{
		}

		public void SetEnoughMoney(bool enable)
		{
		}

		private void UpdateColorsAndEnabled()
		{
		}
	}
}
