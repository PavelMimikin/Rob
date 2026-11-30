using System.Runtime.CompilerServices;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.References.Car;

namespace Game.Battle
{
	public class CarTooltipContext : ITooltipContext
	{
		[CompilerGenerated]
		private readonly CarDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTooltipOptions _003COptions_003Ek__BackingField;

		public CarDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public VehicleTooltipOptions Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		public CarTooltipContext(CarDescription description, VehicleTooltipOptions vehicleTooltipOptions = VehicleTooltipOptions.None)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
