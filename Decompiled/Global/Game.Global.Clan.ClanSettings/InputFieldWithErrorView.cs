using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Clan.ClanSettings;

public class InputFieldWithErrorView : MonoBehaviour
{
	public enum InputFieldState
	{
		Default,
		Active,
		Error,
		Correct,
		Locked
	}

	[SerializeField]
	private LocalizeStringEvent _tip;

	[SerializeField]
	[EnumInfo(typeof(InputFieldState))]
	private EnumStateElement<InputFieldState> _state;

	[field: SerializeField]
	public InputFieldView InputField { get; private set; }

	[field: SerializeField]
	public LocalizeStringEvent Placeholder { get; private set; }

	public void SetState(InputFieldState state)
	{
	}

	public void SetTip(IText tip)
	{
	}

	public void ClearInput()
	{
	}
}
