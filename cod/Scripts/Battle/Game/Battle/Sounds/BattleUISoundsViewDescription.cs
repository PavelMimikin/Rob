using AK.Wwise;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Sounds
{
	public class BattleUISoundsViewDescription : ScriptableObject
	{
		[field: TooltipIcon("Звук открытия диалога LootDialog. При закрытии вызывается CloseInventory", null)]
		[field: SerializeField]
		public Event OpenLootDialog { get; private set; }

		[field: TooltipIcon("Звук открытия диалога VanDialog(окнo модификации грейда)", null)]
		[field: SerializeField]
		public Event OpenVanDialog { get; private set; }

		[field: TooltipIcon("Звук открытие ноутбука", null)]
		[field: SerializeField]
		public Event OpenLaptopDialog { get; private set; }

		[field: TooltipIcon("Звук открытие окна настроек", null)]
		[field: SerializeField]
		public Event OpenEmotionDialog { get; private set; }

		[field: Header("Инвентарь")]
		[field: TooltipIcon("Звук открытия диалога инвенторя по умолчанию", null)]
		[field: SerializeField]
		public Event OpenInventory { get; private set; }

		[field: TooltipIcon("Звук закрытия диалога инвенторя по умолчанию", null)]
		[field: SerializeField]
		public Event CloseInventory { get; private set; }

		[field: TooltipIcon("Получение заряда кумулятивного предмета", null)]
		[field: SerializeField]
		public Event ChargeCumulativeItem { get; private set; }

		[field: TooltipIcon("Завершение зарядки кумулятивного предмета (конвертация)", null)]
		[field: SerializeField]
		public Event FullChargedCumulativeItem { get; private set; }

		[field: Header("PopUpPresentation")]
		[field: TooltipIcon("Звук открытия диалога-презентации", null)]
		[field: SerializeField]
		public Event OpenPresentationDialog { get; private set; }

		[field: TooltipIcon("Отпустить объект после перемещения. Фолбэк, если у предмета и его типа не задан DropEvent", null)]
		[field: SerializeField]
		public Event DropItem { get; private set; }

		[field: TooltipIcon("Выброс объектов за пределы инвентаря", null)]
		[field: SerializeField]
		public Event UnsetItem { get; private set; }

		[field: SerializeField]
		public Event ChangeDirtyMoney { get; private set; }

		[field: Header("Нотификации")]
		[field: TooltipIcon("Выход в главное меню.", null)]
		[field: SerializeField]
		public Event MainMenuTransition { get; private set; }

		[field: TooltipIcon("Добавился обычный предмет в инвентарь.", null)]
		[field: SerializeField]
		public Event ReceiveDefaultItem { get; private set; }

		[field: TooltipIcon("Добавился ключ в инвентарь.", null)]
		[field: SerializeField]
		public Event ReceiveKeyItem { get; private set; }

		[field: TooltipIcon("Удалился предмет инвентаря.", null)]
		[field: SerializeField]
		public Event LoseItem { get; private set; }

		[field: TooltipIcon("Назначена награда за голову. Используется для грабителей.", null)]
		[field: SerializeField]
		public Event CriminalNeutralizeReward { get; private set; }

		[field: TooltipIcon("Назначена награда за арест. Используется для копов и мирных.", null)]
		[field: SerializeField]
		public Event CriminalArrestReward { get; private set; }

		[field: TooltipIcon("Разыскиваемый грабитель покинул локацию.", null)]
		[field: SerializeField]
		public Event CriminalLeaveLocation { get; private set; }

		[field: TooltipIcon("Разыскиваемый грабитель арестован.", null)]
		[field: SerializeField]
		public Event CriminalArrested { get; private set; }

		[field: TooltipIcon("Разыскиваемый грабитель убит.", null)]
		[field: SerializeField]
		public Event CriminalEliminated { get; private set; }

		[field: TooltipIcon("Двери банковского хранилища взламывается, когда ты мирный.", null)]
		[field: SerializeField]
		public Event UnlockingBankSafeDefault { get; private set; }

		[field: TooltipIcon("Двери банковского хранилища взламывается, когда ты грабитель.", null)]
		[field: SerializeField]
		public Event UnlockingBankSafeForRobber { get; private set; }

		[field: TooltipIcon("Двери банковского хранилища взламывается, когда ты полицейский.", null)]
		[field: SerializeField]
		public Event UnlockingBankSafeForCop { get; private set; }

		[field: TooltipIcon("Двери банковского хранилища открыты, когда ты мирный.", null)]
		[field: SerializeField]
		public Event UnlockBankSafeDefault { get; private set; }

		[field: TooltipIcon("Двери банковского хранилища открыты, когда ты грабитель.", null)]
		[field: SerializeField]
		public Event UnlockBankSafeForRobber { get; private set; }

		[field: TooltipIcon("Двери банковского хранилища открыты, когда ты полицейский.", null)]
		[field: SerializeField]
		public Event UnlockBankSafeForCop { get; private set; }

		[field: TooltipIcon("Уведомление всем на локации о значимом ограблении.", null)]
		[field: SerializeField]
		public Event GrandHeist { get; private set; }

		[field: Header("Карта")]
		[field: TooltipIcon("Открытие карты.", null)]
		[field: SerializeField]
		public Event OpenMap { get; private set; }

		[field: TooltipIcon("Pакрытие карты.", null)]
		[field: SerializeField]
		public Event CloseMap { get; private set; }

		[field: TooltipIcon("Показывает информацию объекта на карте", null)]
		[field: SerializeField]
		public Event ShowBuildingInfo { get; private set; }

		[field: TooltipIcon("Разворачиваем информационный блок на карты. В нем мы видим задания", null)]
		[field: SerializeField]
		public Event MapTabOpen { get; private set; }

		[field: TooltipIcon("Сворачиваем информационный блок на карты", null)]
		[field: SerializeField]
		public Event MapTabClose { get; private set; }

		[field: SerializeField]
		public Event UIMapClick { get; private set; }

		[field: TooltipIcon("Перенос базы", null)]
		[field: SerializeField]
		public Event MapMovePlot { get; private set; }

		[field: TooltipIcon("Поставить маркер", null)]
		[field: SerializeField]
		public Event PutMapMarker { get; private set; }

		[field: TooltipIcon("Удалить маркер", null)]
		[field: SerializeField]
		public Event DeleteMapMarker { get; private set; }

		[field: Header("Эвенты")]
		[field: SerializeField]
		public Event EventNew { get; private set; }

		[field: SerializeField]
		public Event EventCompleted { get; private set; }

		[field: Header("Сигнализация")]
		[field: SerializeField]
		public RTPC AlarmCountdownTime { get; private set; }

		[field: SerializeField]
		public Event AlarmTimerStart { get; private set; }

		[field: SerializeField]
		public Event AlarmTimerTick { get; private set; }

		[field: SerializeField]
		public Event AlarmTimerAbortion { get; private set; }

		[field: SerializeField]
		public Event AlarmTimerEnd { get; private set; }

		[field: SerializeField]
		public Event OpenClanBattle { get; private set; }

		[field: SerializeField]
		public Event CloseClanBattle { get; private set; }

		[field: SerializeField]
		public Event ClanBattleStart { get; private set; }

		[field: SerializeField]
		public Event ClanBattleWin { get; private set; }

		[field: SerializeField]
		public Event ClanBattleLoose { get; private set; }

		[field: SerializeField]
		public RTPC ClanBattleStartCooldownTime { get; private set; }

		[field: TooltipIcon("Разрядить оружие", null)]
		[field: SerializeField]
		public Event UnloadWeapon { get; private set; }

		[field: TooltipIcon("Совершаешь сделку по грузам в фургоне. Нажимаешь кнопку `Совершить сделку` и забираешь деньги", null)]
		[field: SerializeField]
		public Event DealCargoExchanger { get; private set; }

		[field: TooltipIcon("Проигрывается когда поиск в HideObject был успешный", null)]
		[field: SerializeField]
		public Event SearchHideObjectSuccess { get; private set; }

		[field: TooltipIcon("Получение награды за коллекцию. Когда нажимаешь `Упаковать`", null)]
		[field: SerializeField]
		public Event CollectionGetRewardEvent { get; private set; }

		[field: TooltipIcon("Повышение уровня \"авторитета\". Доступно грабителю. В читах \"Battle\\Cheats\\\" есть начисление очков.", null)]
		[field: SerializeField]
		public Event AuthorityLevelUpEvent { get; private set; }

		[field: TooltipIcon("Успешное завершение бартера.", null)]
		[field: SerializeField]
		public Event BarterDeal { get; private set; }

		[field: TooltipIcon("Смена эквипа копа в участке или у багажника.", null)]
		[field: SerializeField]
		public Event CopEquipChanged { get; private set; }

		[field: TooltipIcon("Открытие нового предмета в окне связей.", null)]
		[field: SerializeField]
		public Event UnlockVendorTree { get; private set; }

		[field: Header("Снятие наличных")]
		[field: TooltipIcon("Открытие окна Банкомата снятия наличных.", null)]
		[field: SerializeField]
		public Event CashWithdrawalAtmOpen { get; private set; }

		[field: TooltipIcon("Открытие окна снятие наличных у НПС.", null)]
		[field: SerializeField]
		public Event CashWithdrawalNpcOpen { get; private set; }

		[field: Header("Рулетка")]
		[field: TooltipIcon("Игрок поставил ставку.", null)]
		[field: SerializeField]
		public Event RouletteApplyBet { get; private set; }

		[field: TooltipIcon("Игрок отменил ставку.", null)]
		[field: SerializeField]
		public Event RouletteRevokeBet { get; private set; }

		[field: TooltipIcon("Ставки завершены, начинается вращение колеса.", null)]
		[field: SerializeField]
		public Event RouletteRollPhase { get; private set; }

		[field: TooltipIcon("Показывается выигрышное число на колесе.", null)]
		[field: SerializeField]
		public Event RouletteWinnerNumber { get; private set; }

		[field: TooltipIcon("Нет победителей в рулетке.", null)]
		[field: SerializeField]
		public Event RouletteNoReward { get; private set; }

		[field: TooltipIcon("Есть победитель(и) в рулетке, выплачивается награда.", null)]
		[field: SerializeField]
		public Event RouletteWin { get; private set; }

		[field: TooltipIcon("Глобальная нотификация о крупной победе.", null)]
		[field: SerializeField]
		public Event RouletteBigWin { get; private set; }

		[field: Header("Обмен валют")]
		[field: TooltipIcon("Успешное завершение обмена валют.", null)]
		[field: SerializeField]
		public Event CurrencyExchange { get; private set; }
	}
}
