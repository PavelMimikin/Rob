using System.Collections.Generic;
using Game.Battle.Car;
using Game.Battle.EntityModel.Helicopter;
using Game.Common;
using Game.Global.UI.Tooltip;

namespace Game.Battle.UiUpdater;

public class BattleSimpleInventoryTooltipContextAdapter : SimpleInventoryTooltipContextAdapter
{
	private readonly BattleScreenContent _battleScreenContent;

	private readonly CarViewDescriptions _carViewDescriptions;

	private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

	public override bool IsVehicleActive => false;

	public override VehicleCharacteristicTooltipData UpgradeStats => null;

	public override TooltipContextVehicle VehicleStats => default;

	public override IReadOnlyList<(string StatName, string StatValue, bool Enabled)> ItemStatsStrings => null;

	public BattleSimpleInventoryTooltipContextAdapter(GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent)
		: base(null, null)
	{
	}
}
