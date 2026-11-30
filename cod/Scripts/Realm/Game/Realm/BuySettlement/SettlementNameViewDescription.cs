using UI;
using UnityEngine;

namespace Game.Realm.BuySettlement
{
	[CreateAssetMenu(fileName = "SettlementNameViewDescription", menuName = "ScriptableObjects/SettlementNameViewDescription")]
	public class SettlementNameViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public Text SettlementNameTitle { get; private set; }

		[field: SerializeField]
		public Text SettlementNameDescription { get; private set; }

		[field: SerializeField]
		public Text SettlementInputField { get; private set; }

		[field: SerializeField]
		public Text InvalidLength { get; private set; }

		[field: SerializeField]
		public Text ContainsOnlyNumbers { get; private set; }

		[field: SerializeField]
		public Text FirstOrLastCharAreSpace { get; private set; }

		[field: SerializeField]
		public Text MoreThanTwoSpacesInRow { get; private set; }

		[field: SerializeField]
		public Text ContainsSpecialSymbols { get; private set; }

		[field: SerializeField]
		public Text InternalError { get; private set; }

		[field: SerializeField]
		public Text AlreadyHasSameName { get; private set; }
	}
}
