using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Prison;

public class PrisonAssetLabelView : MonoBehaviour
{
	private enum MoneyState
	{
		HasMoney,
		Zero
	}

	[field: SerializeField]
	private TextLabel<Money> MoneyLabel { get; set; }

	[field: SerializeField]
	private EnumStateElement<MoneyState> MoneyStateView { get; set; }

	public void Set(Money money)
	{
	}
}
