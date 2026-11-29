using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.References.Helicopter;

namespace Game.Battle;

public class HelicopterTooltipContext : ITooltipContext
{
	public HelicopterDescription Description { get; }

	public VehicleTooltipOptions Options { get; }

	public HelicopterTooltipContext(HelicopterDescription description, VehicleTooltipOptions options = VehicleTooltipOptions.None)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
