using Core;
using Game.Global.UI.Map;
using Game.Global.Ui;
using Kefir.InspectorAttributes;
using Models.References.Achievement;
using UI;
using UnityEngine;

namespace Game.Global.Achievement
{
	public class AchievementViewDescriptions : ViewDescriptions<AchievementDescription, AchievementViewDescription>
	{
		[field: SerializeField]
		public Text CustomizationNotificationPrefix { get; private set; }

		[field: SerializeField]
		public Text WeaponNotificationPrefix { get; private set; }

		[field: SerializeField]
		public Text VehicleNotificationPrefix { get; private set; }

		[field: SerializeField]
		public Text EmotionNotificationPrefix { get; private set; }

		[field: SerializeField]
		public Text<Money>.ReadOnly DebtNotification { get; private set; }

		[field: SerializeField]
		public Sprite BaseAchievementSprite { get; private set; }

		[field: SerializeField]
		public Sprite DebtAchievementSprite { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Настройки зума доски достижений: стартовый зум, максимальный размер и шаг колеса", null)]
		public MapViewDescription BoardZoomViewDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нормализованный зум (0..1), до которого доска приближается к стикеру перед анимацией его выполнения", null)]
		public float StickerApplyFocusZoomNormalize { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Сколько секунд доска едет и зумится к стикеру перед анимацией его выполнения", null)]
		public float StickerApplyFocusDuration { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Сколько секунд после открытия окна ждём перед первым зумом к стикеру", null)]
		public float FirstStickerApplyDelay { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("С какой стороны от стикера появляется тултип достижения", null)]
		public HorizontalAnchor TooltipHorizontalAnchor { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Какая точка тултипа по вертикали совмещается с точкой привязки", null)]
		public VerticalAlignment TooltipAlignment { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Какая точка стикера по вертикали служит точкой привязки тултипа", null)]
		public VerticalAlignment TooltipTargetAlignment { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Отступ тултипа от стикера, в пикселях", null)]
		public float TooltipPadding { get; private set; }
	}
}
