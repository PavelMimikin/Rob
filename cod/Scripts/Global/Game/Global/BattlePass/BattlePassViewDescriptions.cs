using Content.ContentWrappers;
using Core;
using Game.Global.SkinCenter.ViewDescriptions;
using Kefir.InspectorAttributes;
using Models.References.BattlePass;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.BattlePass
{
	[InfoBox("Клиентский справочник сезонов батл пасса: заголовок и описание сезона, иконка и редкость валюты батл пасса для нотификации о её начислении и название B-coins, вместимость рядов наград баннера, ящик и градиент фона 3D-превью наград, тексты покупок, текст о потере очков в попапе сдачи федералам и размер иконки инвентарной награды в попапе покупки.", KMessageType.Info, null)]
	public class BattlePassViewDescriptions : ViewDescriptions<BattlePassDescription, BattlePassViewDescription>
	{
		[SerializeField]
		[TooltipIcon("Модель ящика: превью инвентарных наград в сцене скинцентра", null)]
		private AssetReferenceT<Transform> _crateModel;

		[field: SerializeField]
		[field: TooltipIcon("Иконка очков батл пасса в нотификации о начислении", null)]
		public Sprite CurrencyIcon { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Редкость очков батл пасса в нотификации о начислении", null)]
		public RarityItem CurrencyRarity { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Название B-coins у выбранной награды на экране наград", null)]
		public Text CryptoCoinsName { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание B-coins у выбранной награды на экране наград", null)]
		public Text CryptoCoinsDescription { get; private set; }

		[field: SerializeField]
		[field: TimestampToDateTime]
		[field: TooltipIcon("Порог до конца сезона, после которого таймер красный", null)]
		public long ExpiringSoonThresholdMs { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Вместимость ряда наград баннера в ячейках 1×1: ячейка 1×2 занимает две", null)]
		public int BannerRewardsRowCapacity { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Градиент фона сцены скинцентра на экране наград", null)]
		public SkinCenterShopPacksViewDescription.GradientData PreviewGradient { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок модалки подтверждения покупки премиум доступа", null)]
		public Text BuyPremiumModalTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок мини-тултипа бесконечной награды", null)]
		public Text RepeatableRewardTooltipTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание мини-тултипа бесконечной награды", null)]
		public Text RepeatableRewardTooltipDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок мини-тултипа финальной награды", null)]
		public Text MainRewardTooltipTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание мини-тултипа финальной награды", null)]
		public Text MainRewardTooltipDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание модалки подтверждения покупки премиум доступа", null)]
		public Text BuyPremiumModalDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Заголовок модалки подтверждения покупки премиум доступа+", null)]
		public Text BuyPremiumPlusModalTitle { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Описание модалки подтверждения покупки премиум доступа+", null)]
		public Text BuyPremiumPlusModalDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Подпись над списком выданных наград в попапе «Покупка совершена»", null)]
		public Text RewardsReceivedDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нотификация: не хватает очков батл пасса на награду", null)]
		public Text NotEnoughPointsNotification { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нотификация: страница с наградой ещё закрыта", null)]
		public Text PageLockedNotification { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нотификация: награда доступна только с премиум доступом", null)]
		public Text BuyPremiumNotification { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нотификация: финальная награда откроется после получения всех премиум наград", null)]
		public Text CollectAllSkinsNotification { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нотификация: инвентарную награду нельзя купить на этой территории", null)]
		public Text NotAvailableHereNotification { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Нотификация: нет места в инвентаре для инвентарной награды", null)]
		public Text NoInventorySpaceNotification { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Кнопка в скинцентре у неполученного скина сезона: переход к награде батл пасса", null)]
		public Text GoToRewardButtonText { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка инвентарной награды в попапе покупки", null)]
		public SkinCenterCellSizesViewDescription.CellDescription InventoryItemModalCell { get; private set; }

		public LoadedComponentContent<Transform> CrateModel { get; private set; }

		public ILoadedContent[] CrateContent { get; private set; }

		public bool TryGetDisplayed(long now, out BattlePassViewDescription viewDescription)
		{
			viewDescription = null;
			return false;
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
