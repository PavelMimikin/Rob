using Content.ContentWrappers;
using Game.Battle.Achievement;
using Game.Battle.Builder;
using Game.Battle.Buyer;
using Game.Battle.CargoExchanger;
using Game.Battle.ClanBattle;
using Game.Battle.ClanBattle.ClanProtectingInfo;
using Game.Battle.CollectionDialog;
using Game.Battle.CopSalary;
using Game.Battle.CurrencyExchange;
using Game.Battle.DeathDialog;
using Game.Battle.Emotion.Views;
using Game.Battle.Entities.Building;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Entities.Plot;
using Game.Battle.Entities.Plot.Dialog;
using Game.Battle.Entities.Roulette.RouletteBarter;
using Game.Battle.Entities.Shelving;
using Game.Battle.Entities.Trader.Dialog;
using Game.Battle.EntityModel.BankManager;
using Game.Battle.EntityModel.BattleCharacter.Stats;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Shoot;
using Game.Battle.EntityModel.Plot.RentDialog;
using Game.Battle.EntityModel.Roulette.RouletteDialog;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Battle.EntityModel.VehicleBench;
using Game.Battle.Inventory;
using Game.Battle.KillLogs;
using Game.Battle.Laptop;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Battle.Markers.Sound;
using Game.Battle.PlayerContextMenu.View;
using Game.Battle.PlotLoot.Dialog.View;
using Game.Battle.Prison;
using Game.Battle.Taxes.Dialog;
using Game.Battle.Trunk;
using Game.Battle.Ui;
using Game.Battle.Ui.ResourceNotification;
using Game.Battle.VehicleModules;
using Game.Battle.VendorTree;
using Game.Battle.VendorTree.Views;
using Game.Global.Clan.ProtectionSchedule;
using Game.Global.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle
{
	public class KeyboardBattleScreenContent : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _characterStatCityOverlayView;

		[SerializeField]
		private AssetReference _damagePopupView;

		[SerializeField]
		private AssetReference _battleUiView;

		[SerializeField]
		private AssetReference _topUiView;

		[SerializeField]
		private AssetReference _inventoryDialogView;

		[SerializeField]
		private AssetReference _itemTooltipView;

		[SerializeField]
		private AssetReference _trunkDialogView;

		[SerializeField]
		private AssetReference _carBenchDialogView;

		[SerializeField]
		private AssetReference _vehicleHoodDialogView;

		[SerializeField]
		private AssetReference _shelvingDialogView;

		[SerializeField]
		private AssetReference _collectionTableDialogView;

		[SerializeField]
		private AssetReference _mapDialogView;

		[SerializeField]
		private AssetReference _resourceNotificationView;

		[SerializeField]
		private AssetReference _achievementsDialogView;

		[SerializeField]
		private AssetReference _prolongedActionView;

		[SerializeField]
		private AssetReference _mapRewardItemView;

		[SerializeField]
		private AssetReference _renderTextureMinimap;

		[SerializeField]
		private AssetReference _deathScreenView;

		[SerializeField]
		private AssetReference _playerContextMenuView;

		[SerializeField]
		private AssetReference _emotionDialogView;

		[SerializeField]
		private AssetReference _clanBattleDialogView;

		[SerializeField]
		private AssetReference _clanBattleMemberView;

		[SerializeField]
		private AssetReference _externalInventoryDialogView;

		[SerializeField]
		private AssetReference _inventoryDropMessageView;

		[SerializeField]
		private AssetReference _moneyLaunderingDialogView;

		[SerializeField]
		private AssetReference _cargoExchangerDialogView;

		[SerializeField]
		private AssetReference _currencyExchangeDialogView;

		[SerializeField]
		private AssetReference _openBankAccountInfoDialogView;

		[SerializeField]
		private AssetReference _taxCollectionDialogView;

		[SerializeField]
		private AssetReference _prisonAccusationDialogView;

		[SerializeField]
		private AssetReference _laptopDialogView;

		[SerializeField]
		private AssetReference _builderDialogView;

		[SerializeField]
		private AssetReference _plotLootDialogView;

		[SerializeField]
		private AssetReference _clanDefendInfoDialogView;

		[SerializeField]
		private AssetReference _protectionScheduleTimePanelView;

		[SerializeField]
		private AssetReference _rentPlotInfoDialogView;

		[SerializeField]
		private AssetReference _plotDefenseBlockDurabilityView;

		[SerializeField]
		private AssetReference _buyerDialogView;

		[SerializeField]
		private AssetReference _killLogLineView;

		[SerializeField]
		private AssetReference _locationEventHUDMarkerView;

		[SerializeField]
		private AssetReference _soundMarkerView;

		[SerializeField]
		private AssetReference _barterDialogView;

		[SerializeField]
		private AssetReference _barterRecipeView;

		[SerializeField]
		private AssetReference _copEquipDialogView;

		[SerializeField]
		private AssetReference _copEquipCardView;

		[SerializeField]
		private AssetReference _copSalaryDialogView;

		[SerializeField]
		private AssetReference _memberPanelView;

		[SerializeField]
		private AssetReference _vendorTreeDialogView;

		[SerializeField]
		private AssetReference _vendorTreeNodeView;

		[SerializeField]
		private AssetReference _vendorTreeEdgeView;

		[SerializeField]
		private AssetReference _vendorTreeBusEdgeView;

		[SerializeField]
		private AssetReference _vendorTreeTooltipView;

		[SerializeField]
		private AssetReference _talkDialogView;

		[SerializeField]
		private AssetReference _rouletteDialogView;

		[SerializeField]
		private AssetReference _rouletteInventoryDialogView;

		[SerializeField]
		private AssetReference _rouletteInventoryRecipeView;

		[SerializeField]
		private AssetReference _rouletteChipSelectionView;

		[SerializeField]
		private AssetReference _resourcePopupContainer;

		[SerializeField]
		private AssetReference _moneyLaunderingCurrencyPopupView;

		[field: SerializeField]
		public InventoryScreenContent InventoryScreenContent { get; private set; }

		[field: SerializeField]
		public VendorTreeSettingsViewDescription VendorTreeSettingsViewDescription { get; private set; }

		public PooledLoadedComponentContent<CharacterOverlayStatView> CharacterStatCityOverlayView { get; private set; }

		public PooledLoadedComponentContent<DamagePopupView> DamagePopupView { get; private set; }

		public LoadedComponentContent<KeyboardUiView> BattleUiView { get; private set; }

		public LoadedComponentContent<TopBattleUIView> TopUiView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseInventoryDialogView> InventoryDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseItemTooltipView> ItemTooltipView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseTrunkDialogView> TrunkDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseCopSalaryDialogView> CopSalaryDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseVehicleHoodDialogView> CarUpgradesHolderDialogView { get; private set; }

		public CachedLoadedComponentContent<VehicleBenchDialogView> VehicleBenchDialogView { get; private set; }

		public CachedLoadedComponentContent<CargoCollectionDialogView> ShelvingDialogView { get; private set; }

		public CachedLoadedComponentContent<CollectionDialogView> CollectionTableDialogView { get; private set; }

		public CachedLoadedComponentContent<ProlongedActionView> ProlongedActionView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseMapDialogView> MapDialogView { get; private set; }

		public PooledLoadedComponentContent<ResourceNotificationView> ResourceNotificationView { get; private set; }

		public CachedLoadedComponentContent<KeyboardPlayerContextMenuView> PlayerContextMenuView { get; private set; }

		public CachedLoadedComponentContent<KeyboardEmotionDialogView> EmotionDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardClanBattleDialogView> ClanBattleDialogView { get; private set; }

		public PooledLoadedComponentContent<ClanBattleMemberView> ClanBattleMemberView { get; private set; }

		public PooledLoadedComponentContent<MapObjectInfoRewardItemView> MapRewardItemView { get; private set; }

		public NotInstantiateLoadedContent<RenderTexture> RenderTextureMinimap { get; private set; }

		public CachedLoadedComponentContent<DeathScreenView> DeathScreenView { get; private set; }

		public CachedLoadedComponentContent<AchievementsDialogView> AchievementsDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardExternalInventoryDialogView> ExternalInventoryDialogView { get; private set; }

		public CachedLoadedComponentContent<InventoryDropMessageView> InventoryDropMessageView { get; private set; }

		public CachedLoadedComponentContent<MoneyLaunderingDialogView> MoneyLaunderingDialogView { get; private set; }

		public CachedLoadedComponentContent<CargoExchangerDialogView> CargoExchangerDialogView { get; private set; }

		public CachedLoadedComponentContent<TaxCollectionDialogView> TaxCollectionDialogView { get; private set; }

		public CachedLoadedComponentContent<PrisonAccusationView> PrisonAccusationDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMouseLaptopDialogView> LaptopDialogView { get; private set; }

		public CachedLoadedComponentContent<BuilderDialogView> BuilderDialogView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMousePlotLootDialogView> PlotLootDialogView { get; private set; }

		public CachedLoadedComponentContent<ClanProtectingInfoDialogView> ClanDefendInfoDialogView { get; private set; }

		public PooledLoadedComponentContent<ProtectionScheduleTimePanelView> ProtectionScheduleTimePanelView { get; private set; }

		public CachedLoadedComponentContent<RentPlotInfoDialogView> RentPlotInfoDialogView { get; private set; }

		public CachedLoadedComponentContent<BuyerDialogUpdaterView> BuyerDialogView { get; private set; }

		public CachedLoadedComponentContent<PlotDefenseBlockDurabilityView> PlotDefenseBlockDurabilityView { get; private set; }

		public PooledLoadedComponentContent<KillLogLineView> KillLogLineView { get; private set; }

		public PooledLoadedComponentContent<LocationEventMarkerView> LocationEventHUDMarkerView { get; private set; }

		public PooledLoadedComponentContent<SoundMarkerView> SoundMarkerView { get; private set; }

		public CachedLoadedComponentContent<BarterDialogView> BarterDialogView { get; private set; }

		public PooledLoadedComponentContent<BarterRecipeView> BarterRecipeView { get; private set; }

		public CachedLoadedComponentContent<CopEquipDialogView> CopEquipDialogView { get; private set; }

		public PooledLoadedComponentContent<CopEquipmentCardView> CopEquipmentCardView { get; private set; }

		public CachedLoadedComponentContent<KeyboardMemberPanelView> MemberPanelView { get; private set; }

		public CachedLoadedComponentContent<VendorTreeDialogView> VendorTreeDialogView { get; private set; }

		public PooledLoadedComponentContent<VendorTreeItemView> VendorTreeNodeView { get; private set; }

		public PooledLoadedComponentContent<VendorTreeEdgeView> VendorTreeEdgeView { get; private set; }

		public PooledLoadedComponentContent<VendorTreeBusEdgeView> VendorTreeBusEdgeView { get; private set; }

		public CachedLoadedComponentContent<VendorTreeTooltipView> VendorTreeTooltipView { get; private set; }

		public CachedLoadedComponentContent<TalkDialogView> TalkDialogView { get; private set; }

		public CachedLoadedComponentContent<RouletteDialogView> RouletteDialogView { get; private set; }

		public CachedLoadedComponentContent<RouletteInventoryDialogView> RouletteInventoryDialogView { get; private set; }

		public PooledLoadedComponentContent<RouletteRecipeView> RouletteInventoryRecipeView { get; private set; }

		public PooledLoadedComponentContent<RouletteChipSelectionView> RouletteChipSelectionView { get; private set; }

		public CachedLoadedComponentContent<ResourcePopupContainerView> ResourcePopupContainer { get; private set; }

		public PooledLoadedComponentContent<ResourcePopupView> MoneyLaunderingCurrencyPopupView { get; private set; }

		public CachedLoadedComponentContent<CurrencyExchangeDialogView> CurrencyExchangeDialogView { get; private set; }

		public CachedLoadedComponentContent<OpenBankAccountInfoDialogView> OpenBankAccountInfoDialogView { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
