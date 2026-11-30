using AK.Wwise;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Global.Sounds
{
	[CreateAssetMenu(fileName = "UISoundsViewDescription", menuName = "ScriptableObjects/ViewDescription/UISoundsViewDescription")]
	public class GlobalUISoundsViewDescription : ScriptableObject
	{
		[field: Header("Универсальные звуки")]
		[field: TooltipIcon("Должен работать при кликах на все кнопки, которые подтверждают наши действия, отменяют их, и закрывают главные окна (настройки, скин-центр, синдикат, ноутбук и т.д.)", null)]
		[field: SerializeField]
		public Event MainClick { get; private set; }

		[field: TooltipIcon("Должен работать при кликах на кнопки оружия, авто, выбор, что мы будем кастомизировать у персонажа для SkinCenter", null)]
		[field: SerializeField]
		public Event UIClick { get; private set; }

		[field: TooltipIcon("Звук отмены действия, в случае, если определенная манипуляция невозможна", null)]
		[field: SerializeField]
		public Event WrongClick { get; private set; }

		[field: TooltipIcon("Должен работать при любом наведении на кнопку, если она подсвечивается. При выборе подходящего пункта в меню взаимодействия (например: вскрыть, взломать)", null)]
		[field: SerializeField]
		public Event HoverEvent { get; private set; }

		[field: TooltipIcon("Звук slider когда начинается перемещение", null)]
		[field: SerializeField]
		public Event SliderPointerDownEvent { get; private set; }

		[field: TooltipIcon("Звук slider когда заканчивается перемещение", null)]
		[field: SerializeField]
		public Event SliderPointerUpEvent { get; private set; }

		[field: Header("Диалог")]
		[field: SerializeField]
		public Event OpenDialog { get; private set; }

		[field: SerializeField]
		public Event CloseDialog { get; private set; }

		[field: SerializeField]
		public Event UIPopup { get; private set; }

		[field: SerializeField]
		public Event OpenPopupNotification { get; private set; }

		[field: SerializeField]
		public Event OpenInviteNotification { get; private set; }

		[field: TooltipIcon("Звук открытие вкладки Party", null)]
		[field: SerializeField]
		public Event OpenPartyDialog { get; private set; }

		[field: TooltipIcon("Звук открытие окна настроек", null)]
		[field: SerializeField]
		public Event OpenSettingsDialog { get; private set; }

		[field: TooltipIcon("Звук открытие окна будущих обновлений", null)]
		[field: SerializeField]
		public Event OpenFutureUpdatesDialog { get; private set; }

		[field: TooltipIcon("Звук открытие окна с кодексом игры", null)]
		[field: SerializeField]
		public Event OpenCodexDialog { get; private set; }

		[field: TooltipIcon("Проигрывается при переключении страниц в синдикате, laptop, planningBoard", null)]
		[field: SerializeField]
		public Event UITab { get; private set; }

		[field: Header("Деньги")]
		[field: SerializeField]
		public Event ChangeMoney { get; private set; }

		[field: Header("Зарплата копа")]
		[field: SerializeField]
		public Event ChangeCopSalary { get; private set; }

		[field: SerializeField]
		public Event ChangeCryptoMoney { get; private set; }

		[field: Header("Сбора налогов")]
		[field: SerializeField]
		public Event TakeTaxPoint { get; private set; }

		[field: SerializeField]
		public Event TakeTaxNotification { get; private set; }

		[field: SerializeField]
		public Event TakeTaxHasBecomeAvailableForCollection { get; private set; }

		[field: Header("Туториал")]
		[field: SerializeField]
		public Event TutorialNew { get; private set; }

		[field: SerializeField]
		public Event TutorialCompleted { get; private set; }

		[field: Header("Clan Syndicate")]
		[field: SerializeField]
		public Event OpenClanDialog { get; private set; }

		[field: SerializeField]
		public Event ClanAppointment { get; private set; }

		[field: Header("Скин центр")]
		[field: SerializeField]
		public Event OpenSkinCenterDialog { get; private set; }

		[field: TooltipIcon("При клике на кнопки кастомизации персонажа, когда меняется внешность персонажа (лица, причёски, цвета, шрамы", null)]
		[field: SerializeField]
		public Event UICustomizeClick { get; private set; }

		[field: TooltipIcon("Приближения при нажатие на кастомизацию персонажа", null)]
		[field: SerializeField]
		public Event UIWhooshIn { get; private set; }

		[field: TooltipIcon("Отдаления персонажа при выходе из кастомизации", null)]
		[field: SerializeField]
		public Event UIWhooshOut { get; private set; }

		[field: Header("Прочее")]
		[field: SerializeField]
		public Event UISideMenu { get; private set; }

		[field: TooltipIcon("Нотификация рейда базы игрока", null)]
		[field: SerializeField]
		public Event PlotAlarmNotification { get; private set; }

		[field: TooltipIcon("Нотификация обнуления (Конфискация с отправкой игрока в тюрьму и сбросом прогресса)", null)]
		[field: SerializeField]
		public Event ConfiscationNotification { get; private set; }

		[field: TooltipIcon("Оповещение о закрытии комнату (Облава федералов в городе, по таймеру закрытия города или по таймеру игрока)", null)]
		[field: SerializeField]
		public Event CloseRoomNotification { get; private set; }

		[field: TooltipIcon("Нотификация времени до закрытия сервера.", null)]
		[field: SerializeField]
		public Event ShutdownServer { get; private set; }

		[field: TooltipIcon("Доступны новые поселения для переезда.", null)]
		[field: SerializeField]
		public Event UnlockNewSettlements { get; private set; }

		[field: TooltipIcon("Клан завоевал сектор.", null)]
		[field: SerializeField]
		public Event ConquestSector { get; private set; }

		[field: Header("Chat")]
		[field: SerializeField]
		public Event OpenChat { get; private set; }

		[field: SerializeField]
		public Event CloseChat { get; private set; }

		[field: SerializeField]
		public Event ChatSendMessage { get; private set; }

		[field: SerializeField]
		public Event ChatReceiveMessage { get; private set; }

		[field: TooltipIcon("Появление и исчезновение Tooltip", null)]
		[field: SerializeField]
		public Event TooltipVisibilityChanged { get; private set; }

		[field: TooltipIcon("Глобальное уведомление о смене фазы для гвг", null)]
		[field: SerializeField]
		public Event ClanBattlePhaseNotification { get; private set; }

		[field: TooltipIcon("Уведомление о выигранной ставке за объект, которая стала стрелкой", null)]
		[field: SerializeField]
		public Event ClanBattleBetWinNotification { get; private set; }

		[field: TooltipIcon("Уведомление о проигранной ставке за объект", null)]
		[field: SerializeField]
		public Event ClanBattleBetLoseNotification { get; private set; }

		[field: TooltipIcon("Уведомление достижение разблокировано", null)]
		[field: SerializeField]
		public Event AchievementUnlocked { get; private set; }

		[field: TooltipIcon("Уведомление после того как долг Лени выплатил", null)]
		[field: SerializeField]
		public Event DebtFinished { get; private set; }
	}
}
