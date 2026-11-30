using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterCoinsPackView : MonoBehaviour
	{
		[field: Tooltip("Текстовые поля с указанием количество приобретаемых монет без учета бонуса")]
		[field: SerializeField]
		private TextLabel<Money>[] BaseCryptoCoinsCountLabel { get; set; }

		[field: Tooltip("Текстовое поле - бонусное количество покупаемых монет")]
		[field: SerializeField]
		private TextLabel<int> MainCryptoCoinsCountLabel { get; set; }

		[field: SerializeField]
		private TextLabel<int> BonusCryptoCoinsCountLabel { get; set; }

		[field: Tooltip("Текстовое поле с процентным значением скидки")]
		[field: SerializeField]
		private TextLabel<int> DiscountLabel { get; set; }

		[field: Tooltip("Текстовое поле - цена без скидки.")]
		[field: SerializeField]
		private TextLabel<MoneyFloat> PriceBeforeDiscountLabel { get; set; }

		[field: Tooltip("Текстовые поля - цена пака в реальных деньгах (готовая строка из TransactionTierDescription.SteamDescriptions)")]
		[field: SerializeField]
		private TextLabel<string>[] PriceLabel { get; set; }

		[field: Tooltip("Состояние нет скидки/есть скидка")]
		[field: SerializeField]
		private StateElementBase DiscountState { get; set; }

		[field: Tooltip("Состояние нет бонуса/есть бонус")]
		[field: SerializeField]
		private StateElementBase BonusCryptoState { get; set; }

		[field: Tooltip("Внешний вид пака")]
		[field: SerializeField]
		public ImageView PackImage { get; private set; }

		[field: Tooltip("Кнопка покупки пака")]
		[field: SerializeField]
		public CompositeButtonView BuyPackButton { get; private set; }

		public void SetPrice(string priceText, float discountPercent)
		{
		}

		public void SetCryptoCount(int baseCryptoCoinsCount, int bonusCryptoCoinsCount)
		{
		}
	}
}
