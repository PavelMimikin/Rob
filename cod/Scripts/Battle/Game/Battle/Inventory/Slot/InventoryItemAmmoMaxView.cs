using System.Text;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory.Slot
{
	public class InventoryItemAmmoMaxView : MonoBehaviour, IItemSelectedView
	{
		private static readonly StringBuilder _stringBuilder;

		[SerializeField]
		private TextMeshProUGUI _ammoTmp;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		private int _ammoCountValue;

		private int _ammoCountMaxValue;

		private bool? _isShow;

		private int? _renderedAmmoCount;

		private int? _renderedAmmoCountMax;

		private string _renderedAmmoColor;

		private string _renderedAmmoMaxColor;

		public void SetAmmoCount(int currentAmmo, int maxAmmo)
		{
		}

		public void Hide()
		{
		}

		public void SetSelected(bool value)
		{
		}

		private void UpdateColorsAndEnabled()
		{
		}
	}
}
