using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	[CreateAssetMenu(fileName = "ExchangeMoneyLocalization", menuName = "ScriptableObjects/Localizations/ExchangeMoneyLocalization")]
	public class ExchangeMoneyLocalization : ScriptableObject
	{
		[field: SerializeField]
		public Text LaunderingSpeedBonusTitle { get; private set; }

		[field: SerializeField]
		public Text LaunderingSpeedByBase { get; private set; }

		[field: SerializeField]
		public Text LaunderingSpeedByVipBonus { get; private set; }

		[field: SerializeField]
		public Text LaunderingSpeedByProtectBonus { get; private set; }

		[field: SerializeField]
		public Text LaunderingSpeedByModulesBonus { get; private set; }

		[field: SerializeField]
		public Text LaunderingSpeedByAmountBonus { get; private set; }

		[field: SerializeField]
		public Text LaunderingSpeedTotal { get; private set; }

		[field: SerializeField]
		public Text LaunderingMoneyLimit { get; private set; }

		[field: SerializeField]
		public Text LaunderingBase { get; private set; }

		[field: SerializeField]
		public Text<MoneyFloat> LaunderingSpeedValue { get; private set; }

		[field: SerializeField]
		public Text<int> LaunderingByVipValue { get; private set; }

		[field: SerializeField]
		public Text<int> LaunderingByModulesValue { get; private set; }

		[field: SerializeField]
		public Text<int> LaunderingByProtectValue { get; private set; }

		[field: SerializeField]
		public Text<int> LaunderingByAmountValue { get; private set; }

		[field: SerializeField]
		public Text LaunderingByAmountBonusTitle { get; private set; }

		[field: SerializeField]
		public Text<Money> LaunderingThresholdByAmountGrade { get; private set; }

		[field: SerializeField]
		public Text<int> LaunderingBonusByAmountGrade { get; private set; }

		[field: Header("Unsorted")]
		[field: SerializeField]
		public LocalizedString ExceedLaunderingCapOnPutNotification { get; private set; }
	}
}
