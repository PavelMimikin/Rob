using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Vehicle.Trunk
{
	public static class PoliceCarTrunkDescriptions
	{
		private static readonly Enum<PoliceCarTrunkDescription> _enum;

		[CompilerGenerated]
		private static readonly PoliceCarTrunkDescription _003CPoliceCar_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PoliceCarTrunkDescription _003CPoliceLonghornWild_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PoliceCarTrunkDescription _003CPoliceLonghornOutrider_003Ek__BackingField;

		public static ReadOnlyEnum<PoliceCarTrunkDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PoliceCarTrunkDescription PoliceCar
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceCar_003Ek__BackingField;
			}
		}

		public static PoliceCarTrunkDescription PoliceLonghornWild
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceLonghornWild_003Ek__BackingField;
			}
		}

		public static PoliceCarTrunkDescription PoliceLonghornOutrider
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceLonghornOutrider_003Ek__BackingField;
			}
		}

		private static PoliceCarTrunkDescription New(string id, CarTrunkDescription carTrunk)
		{
			return null;
		}
	}
}
