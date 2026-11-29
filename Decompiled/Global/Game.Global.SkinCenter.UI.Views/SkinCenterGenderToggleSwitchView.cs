using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.SkinCenter.UI.Views;

public class SkinCenterGenderToggleSwitchView : SkinCenterContainerView
{
	public enum SwipeState
	{
		ToMale,
		ToFemale
	}

	[field: SerializeField]
	public ClickButtonView Button { get; private set; }

	[field: SerializeField]
	public StateAnimation Animation { get; private set; }
}
