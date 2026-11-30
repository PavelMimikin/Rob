using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Descriptions.Vehicle
{
	public static class VehicleInteractDescriptions
	{
		private static readonly Enum<VehicleInteractDescription> _enum;

		[CompilerGenerated]
		private static readonly VehicleInteractDescription _003CDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VehicleInteractDescription _003CTruck_003Ek__BackingField;

		public static ReadOnlyEnum<VehicleInteractDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VehicleInteractDescription Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public static VehicleInteractDescription Truck
		{
			[CompilerGenerated]
			get
			{
				return _003CTruck_003Ek__BackingField;
			}
		}

		private static VehicleInteractDescription New(string id, float subscribeOffsetDistance)
		{
			return null;
		}
	}
}
