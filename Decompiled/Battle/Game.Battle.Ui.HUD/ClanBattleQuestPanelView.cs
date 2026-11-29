using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Battle.Ui.HUD;

public class ClanBattleQuestPanelView : MonoBehaviour
{
	public enum PhaseState
	{
		Preparation,
		Process,
		FinishingProcess,
		Completion
	}

	public enum TypeState
	{
		Attacker,
		Defender,
		Neutral
	}

	[SerializeField]
	private StateGroup _state;

	[SerializeField]
	private StateGroup _typeStateGroup;

	[SerializeField]
	private TextLabel<int, int> _timerLabel;

	[field: SerializeField]
	public LocalizeStringEvent Phase { get; private set; }

	[field: SerializeField]
	public InputTextView InputTextView { get; private set; }

	public void SetTimer(long milliseconds)
	{
	}

	public void SetPhase(PhaseState state)
	{
	}

	public void SetType(TypeState state)
	{
	}
}
