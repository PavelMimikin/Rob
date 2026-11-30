using Game.Global.UI;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardsPageView : MonoBehaviour
	{
		public enum PremiumState
		{
			NoPremium = 0,
			Premium = 1
		}

		public enum MainRewardState
		{
			Locked = 0,
			Unlocked = 1
		}

		public enum PageState
		{
			Unlocked = 0,
			Locked = 1
		}

		[SerializeField]
		[TooltipIcon("Корень страницы: по его позиции в контенте скролл доводит страницу до верха", null)]
		private RectTransform _rectTransform;

		[SerializeField]
		[TooltipIcon("Высота страницы в скролле: последняя не ниже окна скролла", null)]
		private LayoutElement _layoutElement;

		[SerializeField]
		[TooltipIcon("Блок премиум наград: скрыт, если на странице их нет", null)]
		private GameObject _premiumRewards;

		[SerializeField]
		[TooltipIcon("Блок повторяемой награды: виден на последней странице", null)]
		private GameObject _repeatableReward;

		[SerializeField]
		[TooltipIcon("Блок главной награды: виден на последней странице", null)]
		private GameObject _mainReward;

		[SerializeField]
		[TooltipIcon("Шапки премиум наград и главной награды: без премиума — замок перед заголовком", null)]
		private EnumStateElement<PremiumState> _premiumState;

		[SerializeField]
		[TooltipIcon("Блок главной награды: после открытия прогресс и «Получено N/X» скрыты", null)]
		private EnumStateElement<MainRewardState> _mainRewardState;

		[SerializeField]
		[TooltipIcon("Заливка полосы прогресса главной награды: получено премиум-наград из всех", null)]
		private Image _mainRewardProgress;

		[SerializeField]
		[TooltipIcon("Счётчик прогресса главной награды «получено/всего» премиум-наград", null)]
		private TextLabel<int, int> _mainRewardProgressCount;

		[SerializeField]
		[TooltipIcon("Индикатор главной награды: виден вместо значка «?», пока награду можно получить", null)]
		private NewContentIndicatorView _mainRewardIndicator;

		[field: Header("---Page---")]
		[field: SerializeField]
		[field: TooltipIcon("Заголовок страницы с её номером", null)]
		public TextLabel<int> Title { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Забрано наград страницы из всех, без повторяемой", null)]
		public TextLabel<int, int> Progress { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Закрытая страница: потрачено и сколько потратить для открытия", null)]
		public TextLabel<int, int> Spent { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Страница открыта или закрыта: закрытая полупрозрачная, с замком и порогом", null)]
		public EnumStateElement<PageState> PageStateValue { get; private set; }

		[field: Header("---Rewards---")]
		[field: SerializeField]
		[field: TooltipIcon("Бесплатные награды страницы: ячейки создаются апдейтером", null)]
		public RectTransform FreeRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Ячейка повторяемой награды", null)]
		public RectTransform RepeatableRewardContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Премиум награды страницы: ячейки создаются апдейтером", null)]
		public RectTransform PremiumRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Контейнер ячейки главной награды: ячейка растягивается на весь контейнер", null)]
		public RectTransform MainRewardContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Значок «?» повторяемой награды: наведение показывает мини-тултип", null)]
		public PointerButtonView RepeatableRewardTooltipButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Значок «?» главной награды: наведение показывает мини-тултип", null)]
		public PointerButtonView MainRewardTooltipButton { get; private set; }

		public float Top
		{
			get
			{
				return 0f;
			}
		}

		public void SetLastPage(bool isLastPage)
		{
		}

		public void SetRewardsVisible(bool hasFreeRewards, bool hasPremiumRewards)
		{
		}

		public void SetMinHeight(float height)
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
