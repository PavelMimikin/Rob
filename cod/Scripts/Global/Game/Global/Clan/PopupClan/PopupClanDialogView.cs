using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.PopupClan
{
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
			None = 0,
			BankAccount = 1
		}

		public enum ConditionState
		{
			NotCompleted = 0,
			Completed = 1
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
}
