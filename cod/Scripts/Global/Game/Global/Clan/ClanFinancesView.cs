using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan
{
	public class ClanFinancesView : MonoBehaviour
	{
		public enum BankAccountState
		{
			Open = 0,
			Absent = 1
		}

		[field: SerializeField]
		public TextLabel<Money> Finances { get; private set; }

		[field: SerializeField]
		public CompositeButtonView TransferFinances { get; private set; }

		[field: SerializeField]
		public StateGroup BankAccountStateGroup { get; private set; }
	}
}
