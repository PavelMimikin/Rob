using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle
{
	public class BribeLocalization : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString NoBankAccountNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughMoneyNotification { get; private set; }

		[field: SerializeField]
		public Text<Money> MaxBribeNotification { get; private set; }
	}
}
