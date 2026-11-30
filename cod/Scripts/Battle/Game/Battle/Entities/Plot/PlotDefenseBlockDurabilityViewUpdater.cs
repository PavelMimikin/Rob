using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inputs;
using Game.Global.Localization;
using Game.Global.TooltipMini;
using Models.Models.DefenseBlock;
using Models.Models.Plot;
using Models.Models.SettlementBonus;

namespace Game.Battle.Entities.Plot
{
	public class PlotDefenseBlockDurabilityViewUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotDefenseBlockDurabilityView _view;

		private DefenseBlockPrivateModel _block;

		private IUpdater _updater;

		public PlotDefenseBlockDurabilityViewUpdater Init(TooltipMiniModel tooltipMiniModel, InputModel tooltipInputModel, PlotDefenseBlockDurabilityView view, DefenseBlockPrivateModel block, RaidLocalization raidLocalization, SettlementBonusModel settlementBonusModel, PlayerEntityModel playerEntityModel, PlotModel plotModel, DefenseBlockPrivateModel defenseBlockModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateDurabilityView()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
