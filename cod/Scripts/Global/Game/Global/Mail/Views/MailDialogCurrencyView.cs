using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Mail.Views
{
	public class MailDialogCurrencyView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<Money> AmountLabel { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> InitialAmountLabel { get; private set; }

		[field: SerializeField]
		public EnumStateElement<MailDialogView.ReceivedState> ReceivedStateValue { get; private set; }

		[field: SerializeField]
		public PointerButtonView PointerButtonView { get; private set; }

		[field: SerializeField]
		public Transform ErrorsContainer { get; private set; }
	}
}
