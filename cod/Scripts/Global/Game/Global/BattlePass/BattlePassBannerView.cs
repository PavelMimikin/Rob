using System;
using Game.Global.UI;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.BattlePass
{
	public class BattlePassBannerView : MonoBehaviour
	{
		public enum TimerState
		{
			Normal = 0,
			ExpiringSoon = 1
		}

		public enum MainRewardState
		{
			Locked = 0,
			Unlocked = 1
		}

		public enum BackgroundState
		{
			Default = 0,
			Blur = 1
		}

		public enum PremiumState
		{
			NoPremium = 0,
			Premium = 1
		}

		[SerializeField]
		[TooltipIcon("Контент баннера: прячется, когда нет активного сезона", null)]
		private GameObject _content;

		[SerializeField]
		[TooltipIcon("Панель «Новый сезон скоро»: видна, когда нет активного сезона", null)]
		private GameObject _newSeasonSoon;

		[SerializeField]
		[TooltipIcon("Заливка полосы прогресса главной награды: получено премиум-наград из всех", null)]
		private Image _mainRewardProgress;

		[SerializeField]
		[TooltipIcon("Счётчик прогресса главной награды «получено/всего» премиум-наград", null)]
		private TextLabel<int, int> _mainRewardProgressCount;

		[SerializeField]
		[TooltipIcon("Блок главной награды: после открытия прогресс и «Потрачено» скрыты", null)]
		private EnumStateElement<MainRewardState> _mainRewardState;

		[SerializeField]
		[TooltipIcon("Картинка сезона: спрайт ставит апдейтер сезона", null)]
		private Image _art;

		[SerializeField]
		[TooltipIcon("Крутилка на месте картинки сезона: видна, пока картинка грузится", null)]
		private LoadingView _artLoading;

		[SerializeField]
		[TooltipIcon("Фон баннера: без блюра — только картинка, с блюром — размытая сцена сезона под баннером (UIBlurReceiver включается состоянием)", null)]
		private EnumStateElement<BackgroundState> _background;

		[SerializeField]
		[TooltipIcon("Шапка премиум наград: без премиума — замок перед заголовком", null)]
		private EnumStateElement<PremiumState> _premiumState;

		[SerializeField]
		[TooltipIcon("Индикатор у финальной награды: виден вместо значка «?», пока награду можно получить", null)]
		private NewContentIndicatorView _mainRewardIndicator;

		[field: Header("---Season---")]
		[field: SerializeField]
		[field: TooltipIcon("Время до конца сезона", null)]
		public TextLabel<TimeSpan> Timer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет таймера: красный, когда до конца сезона осталось меньше порога ExpiringSoonThresholdMs из BattlePassViewDescriptions", null)]
		public EnumStateElement<TimerState> TimerStateValue { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок сезона из справочника BattlePassViewDescriptions", null)]
		public TextLabel<LocalizedString> Title { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание сезона из справочника BattlePassViewDescriptions", null)]
		public TextLabel<LocalizedString> Description { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «Перейти»: открывает экран наград", null)]
		public CompositeButtonView GoButton { get; private set; }

		[field: Header("---Rewards---")]
		[field: SerializeField]
		[field: TooltipIcon("Значок «?» у финальной награды: наведение показывает мини-тултип", null)]
		public PointerButtonView MainRewardTooltipButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Контейнер ячейки главной награды: ячейка растягивается на весь контейнер", null)]
		public RectTransform MainRewardContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Ряд бесплатных наград: ячейки и «+N» создаются апдейтером", null)]
		public RectTransform FreeRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Ряд премиум наград: ячейки и «+N» создаются апдейтером", null)]
		public RectTransform PremiumRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «Открыть премиум доступ»: открывает окно покупки, скрыта, если премиум уже куплен", null)]
		public CompositeButtonView BuyPremiumButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «Купить премиум +»: с купленным премиумом открывает окно покупки, скрыта, когда получены все премиум награды", null)]
		public CompositeButtonView BuyPremiumPlusButton { get; private set; }

		public void SetSeasonActive(bool isActive)
		{
		}

		public void SetArt(Sprite sprite)
		{
		}

		public void SetArtLoading(bool isLoading)
		{
		}

		public void SetBlurBackground(bool isBlur)
		{
		}

		public void SetPremium(bool isPremium)
		{
		}

		public void SetMainRewardProgress(int obtained, int total)
		{
		}

		public void SetMainRewardUnlocked(bool isUnlocked)
		{
		}

		public void SetMainRewardClaimable(bool isClaimable)
		{
		}
	}
}
