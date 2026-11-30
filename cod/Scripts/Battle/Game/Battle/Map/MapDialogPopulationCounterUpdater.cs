using System.Collections.Generic;
using Core.Updater;
using Game.Global;
using Models.Models.PlotSlot;
using Models.Models.Settlement;
using Models.References;

namespace Game.Battle.Map
{
	public class MapDialogPopulationCounterUpdater : IUpdater
	{
		private readonly MapCounterPopulationView _counterPopulation;

		private readonly SettlementModel _settlementModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> _plotSlot;

		private bool _wasSettlement;

		private int _settlementPopulation;

		public MapDialogPopulationCounterUpdater(MapCounterPopulationView counterPopulation, SettlementModel settlementModel, RealmBattleStateModel realmBattleStateModel)
		{
		}

		public void Update()
		{
		}

		private int GetSettlementPopulation()
		{
			return 0;
		}
	}
}
