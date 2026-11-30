using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Car;
using Game.Battle.EntityModel.Helicopter;
using Game.Common;
using Game.Global.UI.Tooltip;

namespace Game.Battle.UiUpdater
{
	public class BattleSimpleInventoryTooltipContextAdapter : SimpleInventoryTooltipContextAdapter
	{
		private readonly BattleScreenContent _battleScreenContent;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		public override bool IsVehicleActive
		{
			get
			{
				return false;
			}
		}

		public override VehicleCharacteristicTooltipData UpgradeStats
		{
			get
			{
				return null;
			}
		}

		public override TooltipContextVehicle VehicleStats
		{
			get
			{
				return default(TooltipContextVehicle);
			}
		}

		[TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })]
		public override IReadOnlyList<ValueTuple<string, string, bool>> ItemStatsStrings
		{
			get
			{
				return null;
			}
		}

		public BattleSimpleInventoryTooltipContextAdapter(GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
			: base(null, null)
		{
		}
	}
}
