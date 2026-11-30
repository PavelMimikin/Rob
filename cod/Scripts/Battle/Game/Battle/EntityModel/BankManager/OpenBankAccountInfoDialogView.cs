using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.BankManager
{
	public class OpenBankAccountInfoDialogView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string> _openPrice;

		[field: SerializeField]
		public CompositeButtonView OpenButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CancelButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView ExitBackgroundButton { get; private set; }

		public void SetPrice(Money money)
		{
		}
	}
}
