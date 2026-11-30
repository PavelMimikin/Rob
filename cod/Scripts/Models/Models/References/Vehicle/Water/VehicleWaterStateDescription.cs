using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Vehicle.Water
{
	public class VehicleWaterStateDescription : EnumItem
	{
		private static readonly Enum<VehicleWaterStateDescription> _enum;

		[CompilerGenerated]
		private static readonly VehicleWaterStateDescription _003CNotInWater_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleWaterStateDescription _003CUnderWater_003Ek__BackingField;

		public static ReadOnlyEnum<VehicleWaterStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VehicleWaterStateDescription NotInWater
		{
			[CompilerGenerated]
			get
			{
				return _003CNotInWater_003Ek__BackingField;
			}
		}

		public static VehicleWaterStateDescription UnderWater
		{
			[CompilerGenerated]
			get
			{
				return _003CUnderWater_003Ek__BackingField;
			}
		}

		private VehicleWaterStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
