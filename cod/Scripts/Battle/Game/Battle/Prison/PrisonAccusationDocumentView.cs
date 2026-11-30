using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Prison
{
	public class PrisonAccusationDocumentView : MonoBehaviour
	{
		public enum PrisonEnterType
		{
			BeforeRealmLifetimeEnded = 0,
			AfterRealmLifetimeEnded = 1
		}

		public enum TermLimitState
		{
			WithinLimit = 0,
			OverLimit = 1
		}

		public enum ReductionOfTermState
		{
			HasReduction = 0,
			NoReduction = 1
		}

		[SerializeField]
		[TooltipIcon("Обвиняемый", null)]
		private TextLabel<string> _nameCriminalText;

		[SerializeField]
		[TooltipIcon("Зона преступления", null)]
		private TextLabel<string> _crimeZoneText;

		[SerializeField]
		[TooltipIcon("Обвиняемый", null)]
		private TextLabel<string> _deviationNameCriminalText;

		[SerializeField]
		[TooltipIcon("Зона преступления", null)]
		private TextLabel<string> _deviationCrimeZoneText;

		[field: Space]
		[field: SerializeField]
		public Animation DocumentAnimation { get; private set; }

		[field: Header("СУДЕБНЫЙ ПРИГОВОР")]
		[field: Space]
		[field: SerializeField]
		public GameObject AccusationDocument { get; private set; }

		[field: SerializeField]
		public TweenSequence AccusationTweenAnimation { get; private set; }

		[field: SerializeField]
		public Animation AccusationEndAnimation { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Тип приговора", null)]
		public EnumStateElement<PrisonEnterType> PrisonEnterState { get; private set; }

		[field: Space]
		[field: Header("Обвинения")]
		[field: SerializeField]
		[field: TooltipIcon("Убийства (X человек)", null)]
		public PrisonAccusationLabelView MurdersAccusationLabelView { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Контрабанда (X грузов)", null)]
		public PrisonAccusationLabelView ContrabandAccusationLabelView { get; private set; }

		[field: Space]
		[field: Header("Конфисковано")]
		[field: SerializeField]
		[field: TooltipIcon("Имущество", null)]
		public PrisonAssetLabelView ThingMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Транспорт", null)]
		public PrisonAssetLabelView VehicleMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Недвижимость", null)]
		public PrisonAssetLabelView ImmovableMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Банковский счет", null)]
		public PrisonAssetLabelView ClearCashMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Землевладение", null)]
		public PrisonAssetLabelView LandMoneyText { get; private set; }

		[field: Space]
		[field: Header("Нелегальные операции")]
		[field: SerializeField]
		[field: TooltipIcon("Финансирование преступных планов", null)]
		public PrisonAssetLabelView ClanMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Установление преступных связей", null)]
		public PrisonAssetLabelView VendorTreeMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Взятки должностным лицам", null)]
		public PrisonAssetLabelView BribesMoneyText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Особо крупный перевод третьим лицам", null)]
		public PrisonAssetLabelView DebtMoneyText { get; private set; }

		[field: Space]
		[field: Header("Итог")]
		[field: SerializeField]
		public PrisonAssetLabelView RealmAssetsTotalMoneyText { get; private set; }

		[field: Space]
		[field: Header("Итоговый срок заключения")]
		[field: SerializeField]
		[field: TooltipIcon("X лет", null)]
		public TextLabel<int> TotalYearsText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("~~X~~ лет", null)]
		public TextLabel<int> TermBeforeLimitText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("-X года за добровольную сдачу", null)]
		public TextLabel<int> ReductionOfTerm { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ReductionOfTermState> ReductionOfTermStateElement { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Пояснение сработавшего лимита срока", null)]
		public TextLabel<LocalizedString> TermLimitHintText { get; private set; }

		[field: SerializeField]
		public EnumStateElement<TermLimitState> TermLimitStateElement { get; private set; }

		[field: Space]
		[field: Header("ОТКАЗАНО")]
		[field: SerializeField]
		public GameObject DeviationDocument { get; private set; }

		[field: SerializeField]
		public Animation DeviationAnimation { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Тип приговора", null)]
		public EnumStateElement<PrisonEnterType> DeviationPrisonEnterState { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Я, подсудимый XXX подаю прошение...", null)]
		public TextLabel<string> DeviationDescriptionText { get; private set; }

		public void SetNameCriminalText(string name)
		{
		}

		public void SetCrimeZoneText(string name)
		{
		}
	}
}
