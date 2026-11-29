using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.References.Car;

namespace Game.Battle;

public class CarTooltipContext : ITooltipContext
{
	public CarDescription Description { get; }

	public VehicleTooltipOptions Options { get; }

	public CarTooltipContext(CarDescription description, VehicleTooltipOptions vehicleTooltipOptions = VehicleTooltipOptions.None)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
