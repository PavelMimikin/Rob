using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Vehicle
{
	public class VehicleTypeDescription : EnumItem
	{
		private static readonly Enum<VehicleTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly VehicleTypeDescription _003CCar_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleTypeDescription _003CHelicopter_003Ek__BackingField;

		public static ReadOnlyEnum<VehicleTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VehicleTypeDescription Car
		{
			[CompilerGenerated]
			get
			{
				return _003CCar_003Ek__BackingField;
			}
		}

		public static VehicleTypeDescription Helicopter
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopter_003Ek__BackingField;
			}
		}

		private VehicleTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
