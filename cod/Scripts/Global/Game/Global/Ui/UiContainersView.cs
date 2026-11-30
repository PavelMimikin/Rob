using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI
{
	public class UiContainersView : MonoBehaviour
	{
		[field: Header("Контейнеры")]
		[field: Tooltip("Контейнер для HUD, который не предполагает скейл (например, прицел)")]
		[field: SerializeField]
		public RectTransform HudNoScaleContainer { get; private set; }

		[field: Header("Контейнеры с блюром камеры")]
		[field: Tooltip("Контейнер для основного HUD игры")]
		[field: SerializeField]
		public RectTransform HudContainer { get; private set; }

		[field: Tooltip("Основной контейнер для диалогов")]
		[field: SerializeField]
		public RectTransform DialogContainer { get; private set; }

		[field: Tooltip("Контейнер для HUD, который необходимо отобразить поверх диалогов")]
		[field: SerializeField]
		public RectTransform TopHudContainer { get; private set; }

		[field: Header("Контейнеры с блюром камеры, хада и диалогов из DialogContainer")]
		[field: Tooltip("Контейнер для диалогов, отображаемых поверх основных диалогов (например, модальное окно)")]
		[field: SerializeField]
		public RectTransform TopDialogContainer { get; private set; }

		[field: Tooltip("Самый верхний контейнер для HUD на весь экран. Необходим для служебных/системных элементов (различные уведомления + тултипы)")]
		[field: SerializeField]
		public RectTransform NotificationHudContainer { get; private set; }

		[field: Tooltip("Самый верхний контейнер для небольших попап-уведомлений поверх NotificationHudContainer. Ограничен по ширине, чтобы на широких экранах попапы не уезжали к краю")]
		[field: SerializeField]
		public RectTransform NotificationPopupContainer { get; private set; }

		[field: Tooltip("Самый верхний контейнер для диалогов. Необходим для системных окон")]
		[field: SerializeField]
		public RectTransform SystemDialogContainer { get; private set; }

		[field: Header("Дополнительно")]
		[field: SerializeField]
		public RectTransform RectCanvas { get; private set; }

		[field: SerializeField]
		public Canvas HasScaleCanvas { get; private set; }

		[field: SerializeField]
		public CanvasScaler NoScaleCanvasScalier { get; private set; }

		[field: SerializeField]
		public UiCameraCanvasView UiCameraCanvasView { get; private set; }

		[field: Header("Id")]
		[field: SerializeField]
		public TextLabel<string, int, string> IdLabel { get; private set; }
	}
}
