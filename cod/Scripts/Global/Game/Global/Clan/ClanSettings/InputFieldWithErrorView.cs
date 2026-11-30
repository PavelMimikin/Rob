using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Clan.ClanSettings
{
	public class InputFieldWithErrorView : MonoBehaviour
	{
		public enum InputFieldState
		{
			Default = 0,
			Active = 1,
			Error = 2,
			Correct = 3,
			Locked = 4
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
}
