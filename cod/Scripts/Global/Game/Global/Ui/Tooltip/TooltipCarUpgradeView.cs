using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI.Tooltip
{
	public class TooltipCarUpgradeView : MonoBehaviour
	{
		[SerializeField]
		private CarUpgradeColorStyleViewDescription _colorStyle;

		[SerializeField]
		private TextMeshProUGUI _changedParamText;

		[SerializeField]
		private TextMeshProUGUI _powerText;

		[SerializeField]
		private List<Image> _paramRareList;

		public void Hide()
		{
		}

		public void Show(CarUpgradeViewStatsModel mode)
		{
		}
	}
}
