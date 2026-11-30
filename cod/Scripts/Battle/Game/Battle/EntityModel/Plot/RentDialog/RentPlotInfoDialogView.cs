using System;
using Game.Global.UI;
using SharedType;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Plot.RentDialog
{
	public class RentPlotInfoDialogView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string> _settlementName;

		[SerializeField]
		private EnumStateElement<ButtonWithTimerType> _buttonState;

		[SerializeField]
		private TextMeshProUGUI _timer;

		[SerializeField]
		private StateElementBase _rentLocalMovingState;

		private TimeSpan _oldTime;

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: SerializeField]
		public ClickButtonView BgClose { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView SubmitButton { get; private set; }

		[field: SerializeField]
		public ConditionDescriptionView[] ConditionDescriptions { get; private set; }

		[field: SerializeField]
		public ConditionItemView[] ConditionItems { get; private set; }

		public void SetRentState(bool isLocalMoving, bool isSettlementOwner)
		{
		}

		public void SetSettlementName(string name)
		{
		}

		public void SetSubmitStatus(ButtonWithTimerType state)
		{
		}

		public void SetTime(TimeSpan time)
		{
		}
	}
}
