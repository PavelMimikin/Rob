using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.UI.Tooltip
{
	public class TooltipPriceStatView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<LocalizedString> Label { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> Cost { get; private set; }
	}
}
