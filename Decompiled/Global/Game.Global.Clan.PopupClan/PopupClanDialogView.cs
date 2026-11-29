using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.PopupClan;

public class PopupClanDialogView : MonoBehaviour
{
	[Serializable]
	public struct Condition
	{
		public ConditionType Type;

		public EnumStateElement<ConditionState> State;
	}

	public enum ConditionType
	{
		None,
		BankAccount
	}

	public enum ConditionState
	{
		NotCompleted,
		Completed
	}

	[field: SerializeField]
	public ClickableButtonWithLoadingView CreateButton { get; private set; }

	[field: SerializeField]
	public ClickableButtonWithLoadingView JoinButton { get; private set; }

	[field: SerializeField]
	public CompositeButtonView Close { get; private set; }

	[field: SerializeField]
	public CompositeButtonView CloseBg { get; private set; }

	[field: SerializeField]
	public Condition[] Conditions { get; private set; }
}
