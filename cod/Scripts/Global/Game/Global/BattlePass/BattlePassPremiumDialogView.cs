using Game.Global.UI;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.BattlePass
{
	public class BattlePassPremiumDialogView : MonoBehaviour
	{
		[SerializeField]
		[TooltipIcon("Скроллы наград: пока хоть один движется, тултип награды скрыт", null)]
		private ScrollRect[] _rewardsScrolls;

		[field: SerializeField]
		[field: TooltipIcon("Затемнённый фон: клик закрывает окно", null)]
		public ClickButtonView Background { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка «назад» с подписью «Сезон»: закрывает окно", null)]
		public CompositeButtonView BackButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок сезона с временем до конца", null)]
		public BattlePassSeasonHeaderView Season { get; private set; }

		[field: Header("---Premium---")]
		[field: SerializeField]
		[field: TooltipIcon("Заголовок «Получишь сразу (N)»: число стартовых наград", null)]
		public TextLabel<int> PremiumStartingRewardsTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Стартовые награды: ячейки создаются апдейтером", null)]
		public RectTransform PremiumStartingRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок блока наград страниц и главной: «Разблокируешь доступ (N)» без премиума, «Доступ разблокирован (N)» с ним", null)]
		public TextLabel<int, bool> PremiumUnlockedRewardsTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Премиум награды страниц: ячейки создаются апдейтером", null)]
		public RectTransform PremiumUnlockedRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Главная награда: большая ячейка под наградами страниц", null)]
		public RectTransform PremiumMainRewardContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка покупки премиум доступа с ценой", null)]
		public PriceButtonView BuyPremiumButton { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Плашка «Куплено» вместо кнопки покупки, если премиум доступ уже куплен", null)]
		public GameObject PremiumPurchased { get; private set; }

		[field: Header("---PremiumPlus---")]
		[field: SerializeField]
		[field: TooltipIcon("Заголовок «Получишь сразу (N)»: число всех премиум наград с главной", null)]
		public TextLabel<int> PremiumPlusRewardsTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Главная награда: большая ячейка над остальными", null)]
		public RectTransform PremiumPlusMainRewardContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Премиум награды без главной: ячейки создаются апдейтером в обратном порядке: премиум награды страниц с конца, затем стартовые", null)]
		public RectTransform PremiumPlusRewardsContainer { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка покупки премиум доступа со всеми наградами: фактическая цена, над ней перечёркнутая полная, если часть наград уже получена", null)]
		public PriceButtonView BuyPremiumPlusButton { get; private set; }

		public bool IsScrolling
		{
			get
			{
				return false;
			}
		}
	}
}
