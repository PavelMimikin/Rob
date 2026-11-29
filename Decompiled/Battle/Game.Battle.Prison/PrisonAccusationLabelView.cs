using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Prison;

public class PrisonAccusationLabelView : MonoBehaviour
{
	private enum EvidenceState
	{
		NotEnough,
		Enough
	}

	[field: SerializeField]
	private TextLabel<int> CountText { get; set; }

	[field: SerializeField]
	private EnumStateElement<EvidenceState> EvidenceStateView { get; set; }

	public void Set(int count)
	{
	}
}
