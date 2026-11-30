using System.Runtime.CompilerServices;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.References.Helicopter;

namespace Game.Battle
{
	public class HelicopterTooltipContext : ITooltipContext
	{
		[CompilerGenerated]
		private readonly HelicopterDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTooltipOptions _003COptions_003Ek__BackingField;

		public HelicopterDescription Description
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

		public HelicopterTooltipContext(HelicopterDescription description, VehicleTooltipOptions options = VehicleTooltipOptions.None)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
