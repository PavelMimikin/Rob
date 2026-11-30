using Game.Global.SkinCenter.UI.Views;
using Kefir.InspectorAttributes;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsView : MonoBehaviour
	{
		public enum PriceState
		{
			Normal = 0,
			Disabled = 1,
			NotEnough = 2
		}

		[SerializeField]
		[TooltipIcon("Область скролла страниц: видимая часть контента", null)]
		private RectTransform _scrollViewport;

		[SerializeField]
		[TooltipIcon("Замок на кнопке «Получить» главной награды, пока не куплен премиум", null)]
		private GameObject _claimLock;

		[SerializeField]
		[TooltipIcon("Замок на кнопке покупки: виден, когда награда закрыта", null)]
		private GameObject _buyLock;

		[SerializeField]
		[TooltipIcon("Красная плашка над кнопкой: инвентарную награду нельзя купить на этой территории", null)]
		private GameObject _restrictionPlate;

		[SerializeField]
		[TooltipIcon("Плашка «Получено» вместо кнопки у полученной инвентарной награды", null)]
		private GameObject _obtainedPlate;

		[SerializeField]
		[TooltipIcon("Надпись на кнопке покупки премиум доступа", null)]
		private TextLabel<LocalizedString> _buyPremiumLabel;

		[SerializeField]
		[TooltipIcon("Надпись кнопки без премиума: «Купить премиум»", null)]
		private Text _buyPremiumText;

		[SerializeField]
		[TooltipIcon("Надпись кнопки с премиумом: «Купить премиум +»", null)]
		private Text _buyPremiumPlusText;

		[field: Header("---Season---")]
		[field: SerializeField]
		[field: TooltipIcon("Заголовок сезона с временем до конца", null)]
		public BattlePassSeasonHeaderView Season { get; private set; }

		[field: Header("---Pages---")]
		[field: SerializeField]
		[field: TooltipIcon("Контент скролла: блоки страниц создаются апдейтером, позицию контента ставит апдейтер", null)]
		public RectTransform PagesContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Полоски-индикаторы страниц: создаются апдейтером", null)]
		public RectTransform PageIndicatorsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Колесо мыши над скроллом: шаг к соседней странице", null)]
		public ScrollWheelView ScrollWheel { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Свайп по вертикали над скроллом: шаг к соседней странице", null)]
		public SwipeView Swipe { get; private set; }

		[field: Header("---Selected reward---")]
		[field: SerializeField]
		[field: TooltipIcon("Плашка редкости выбранной награды", null)]
		public EnumStateElement<RarityItem> Rarity { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Название выбранной награды", null)]
		public TextLabel<LocalizedString> RewardName { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Название выбранной награды", null)]
		public TextLabel<LocalizedString> RewardDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Плашка «Косметический предмет»: видна у награды со скином", null)]
		public EnumStateElement<SkinCenterCosmeticPlateState> CosmeticPlate { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «?» на плашке «Косметический предмет»: мини-тултип о том, что предмет не входит в комплект", null)]
		public PointerButtonView CosmeticTooltipButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка покупки выбранной награды за очки", null)]
		public CompositeButtonView BuyButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Цена на кнопке покупки: отдельный лейбл после «Купить»", null)]
		public TextLabel<Money> BuyPrice { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет цены: обычная, неактивная кнопка, не хватает очков (красная)", null)]
		public EnumStateElement<PriceState> BuyPriceStateValue { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Прозрачная кнопка поверх кнопки покупки: клик по неактивной кнопке показывает причину нотификацией", null)]
		public ClickButtonView BuyInactiveButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «В скин-центр» у полученного скина: переход на скин в скинцентре", null)]
		public CompositeButtonView SkinCenterButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «Получить» главной награды", null)]
		public CompositeButtonView ClaimButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Прозрачная кнопка поверх кнопки «Получить»: клик по неактивной кнопке показывает причину нотификацией", null)]
		public ClickButtonView ClaimInactiveButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка покупки премиум доступа: у финальной награды и неполученных премиум наград, пока не получены все премиум награды, открывает окно покупки", null)]
		public CompositeButtonView BuyPremiumButton { get; private set; }

		public float ScrollPosition
		{
			get
			{
				return 0f;
			}
		}

		public float ViewportHeight
		{
			get
			{
				return 0f;
			}
		}

		public float MaxScrollPosition
		{
			get
			{
				return 0f;
			}
		}

		public void SetScrollPosition(float position)
		{
		}

		public void RebuildPagesLayout()
		{
		}

		public void SetClaimAvailable(bool isAvailable, bool isLocked)
		{
		}

		public void SetBuyAvailable(bool isAvailable, bool isLocked)
		{
		}

		public void SetRestricted(bool isRestricted)
		{
		}

		public void SetBuyPremiumPlus(bool isPremiumPlus)
		{
		}

		public void SetObtainedPlate(bool isVisible)
		{
		}
	}
}
