using ColorTheme;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI.Tooltip
{
	public class ItemStatView : MonoBehaviour
	{
		private enum Item
		{
			Description = 0,
			Stat = 1
		}

		[SerializeField]
		private TextMeshProUGUI _statName;

		[SerializeField]
		private TextMeshProUGUI _statValue;

		[SerializeField]
		private GraphicsPalette _statPalette;

		[SerializeField]
		private ColorStyleViewDescription _colorStyle;

		[SerializeField]
		[EnumInfo(typeof(Item))]
		private EnumStateElement<Item> _state;

		public void SetStatName(string statName)
		{
		}

		public void SetStatValue(string statValue, bool isEnabled)
		{
		}
	}
}
