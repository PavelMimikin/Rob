using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Prison
{
	public class PrisonAssetLabelView : MonoBehaviour
	{
		private enum MoneyState
		{
			HasMoney = 0,
			Zero = 1
		}

		[field: SerializeField]
		private TextLabel<Money> MoneyLabel { get; set; }

		[field: SerializeField]
		private EnumStateElement<MoneyState> MoneyStateView { get; set; }

		public void Set(Money money)
		{
		}
	}
}
