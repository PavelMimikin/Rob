using Content;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inventory;
using Game.Battle.Inventory.Slot;
using Game.Common;
using Game.Global.Inventory;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.Models.BattleCharacter;
using Models.References.Car;
using Models.References.Cop;
using Models.References.Helicopter;
using Models.References.Inventory;
using UI;

namespace Game.Battle.Entities.Building
{
	public class CopEquipCardViewUpdater : IUpdater
	{
		private readonly CopEquipmentCardView _view;

		private CopPresetDescription _copPresetDescription;

		private readonly PointerButtonsItemModel _forTooltipModel;

		private readonly IComponentInstantiateContent<InventoryItemAmmoView> _ammoTemplate;

		private readonly IComponentInstantiateContent<SegmentedHealthBarView> _armorBarTemplate;

		private readonly IComponentInstantiateContent<InventoryItemCountView> _countTemplate;

		private readonly InventoryBadgesModel _inventoryBadgesModel;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly CarSkinViewDescriptions _carSkinViewDescriptions;

		private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions;

		private readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions;

		private readonly BattleCharacterModel _player;

		private readonly INow _now;

		private readonly long _realmStartTs;

		private readonly bool _isDefaultPreset;

		private readonly CopPresetViewDescriptions _copPresetViewDescriptions;

		private readonly PoliceBadgeViewDescriptions _policeBadgeViewDescriptions;

		private readonly TooltipModel _tooltipModel;

		private IRegisterDisposable _presetDisposable;

		private SimpleTooltipContext _timerTooltipContext;

		public CopEquipCardViewUpdater(CopEquipmentCardView view, CopPresetDescription copPresetDescription, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, PointerButtonsItemModel forTooltipModel, BattleModel battleModel, IComponentInstantiateContent<InventoryItemAmmoView> ammoTemplate, IComponentInstantiateContent<SegmentedHealthBarView> armorBarTemplate, IComponentInstantiateContent<InventoryItemCountView> countTemplate, IRegisterDisposable registerDisposable, InventoryBadgesModel inventoryBadgesModel, long realmStartTs)
		{
		}

		private void SetupPreset(CopPresetDescription copPresetDescription)
		{
		}

		private void SetupSlot(InventoryItemView view, InventoryItemDescription item, int amount)
		{
		}

		private void SetupCarSlot(InventoryItemView view, CarDescription item)
		{
		}

		private void SetupHelicopterSlot(InventoryItemView view, HelicopterDescription item)
		{
		}

		public void Update()
		{
		}

		private void UpdateTimer(long now)
		{
		}

		private void SetupTooltip(PointerButtonView view, ITooltipContext context)
		{
		}

		private void RemoveTooltip(PointerButtonView view, ITooltipContext context)
		{
		}

		private bool CheckPrice(CopPresetDescription preset)
		{
			return false;
		}
	}
}
