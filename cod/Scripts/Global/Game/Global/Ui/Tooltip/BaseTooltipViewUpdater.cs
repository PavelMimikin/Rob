using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Localization;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Weapon;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Tooltip
{
	public abstract class BaseTooltipViewUpdater : UpdaterPoolItem, IUpdater
	{
		protected ItemTooltipView _tooltipView;

		protected TooltipModel _tooltipModel;

		private InputAction _splitInputAction;

		private GlobalScreenContent _globalScreenContent;

		private GlobalLocalizationKeys _globalLocalizationKeys;

		private IWeaponDamage _currentDescription;

		private readonly List<Vector2> _damagePoints;

		private readonly Text<int> _lockOnPlayerPosition;

		protected void InitBase(ItemTooltipView tooltipView, TooltipModel tooltipModel, InputAction splitInputAction, GlobalScreenContent globalScreenContent)
		{
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected void InitTooltipView(ITooltipContextAdapter _adapter)
		{
		}

		protected void UpdateTooltipView(ITooltipContextAdapter _adapter)
		{
		}

		private void UpdateDescription(ITooltipContextAdapter adapter)
		{
		}

		private void UpdateHint(ITooltipContextAdapter adapter)
		{
		}

		private void UpdateDamageGraph(ITooltipContextAdapter adapter)
		{
		}

		private void UpdateArmor(ITooltipContextAdapter adapter)
		{
		}

		private void UpdateCost(ITooltipContextAdapter adapter)
		{
		}

		private void UpdateCumulativeProgress(ITooltipContextAdapter adapter)
		{
		}

		private void UpdateWarnings(ITooltipContextAdapter adapter)
		{
		}

		private void InitDurability(ITooltipContextAdapter adapter)
		{
		}

		private void InitFurniture(ITooltipContextAdapter adapter)
		{
		}

		private void InitCarUpgrade(ITooltipContextAdapter adapter)
		{
		}

		private void InitVehicle(ITooltipContextAdapter adapter)
		{
		}

		private void InitStats(ITooltipContextAdapter adapter)
		{
		}

		private static TooltipVehicleView.VehiclePart GetVehiclePart(CarUpgradesHolderTypeDescription description)
		{
			return TooltipVehicleView.VehiclePart.Fwd;
		}

		void IUpdater.Update()
		{
		}
	}
}
