using UnityEngine;

namespace Game.Battle.CurrencyExchange
{
	[CreateAssetMenu(fileName = "CurrencyExchangeDialogViewDescription", menuName = "ScriptableObjects/ViewDescription/CurrencyExchangeDialogViewDescription", order = 0)]
	public class CurrencyExchangeDialogViewDescription : ScriptableObject
	{
		[field: Tooltip("Верхняя граница графиков. Должна покрывать серверный CurrencyExchangeRateConfig.ExchangeRateMax с учетом ExchangeRateGap, иначе линия уйдет за верхний край")]
		[field: SerializeField]
		public int GraphVerticalMaxValue { get; private set; }

		[field: SerializeField]
		public int GraphVerticalSegments { get; private set; }

		[field: Space]
		[field: Tooltip("Шаг сетки дневного графика. Определяет, по каким точкам семплируется Rates, должен делить сутки нацело")]
		[field: SerializeField]
		public int DailyGraphIntervalHours { get; private set; }

		[field: SerializeField]
		public int DailyGraphLabelIntervalHours { get; private set; }

		[field: Tooltip("Формат подписи по TimeSpan, двоеточие экранируется: hh\\:mm")]
		[field: SerializeField]
		public string DailyGraphLabelFormat { get; private set; }

		[field: Space]
		[field: Tooltip("Шаг сетки полного графика. Определяет, по каким точкам семплируется Rates")]
		[field: SerializeField]
		public int FullTimeGraphIntervalHours { get; private set; }

		[field: SerializeField]
		public int FullTimeGraphLabelIntervalHours { get; private set; }

		[field: Tooltip("Формат подписи по DateTime")]
		[field: SerializeField]
		public string FullTimeGraphLabelFormat { get; private set; }
	}
}
