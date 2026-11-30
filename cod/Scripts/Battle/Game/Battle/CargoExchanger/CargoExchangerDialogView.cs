using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.CargoExchanger
{
	public class CargoExchangerDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public ClickButtonView BgCloseButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView DealButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView TooltipButton { get; private set; }

		[field: SerializeField]
		public TextLabel<float> BonusPercentage { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI RawCost { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI BonusRevenue { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI TotalRevenue { get; private set; }

		[field: SerializeField]
		public StateElementBase HasBonusPercentageState { get; private set; }
	}
}
