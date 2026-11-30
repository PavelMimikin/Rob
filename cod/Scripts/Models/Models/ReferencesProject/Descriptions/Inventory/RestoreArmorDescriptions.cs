using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class RestoreArmorDescriptions
	{
		private static readonly Enum<RestoreArmorDescription> _enum;

		[CompilerGenerated]
		private static readonly RestoreArmorDescription _003CArmorPlateUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RestoreArmorDescription _003CArmorPlateEpic_003Ek__BackingField;

		public static ReadOnlyEnum<RestoreArmorDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static RestoreArmorDescription ArmorPlateUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorPlateUncommon_003Ek__BackingField;
			}
		}

		public static RestoreArmorDescription ArmorPlateEpic
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorPlateEpic_003Ek__BackingField;
			}
		}

		private static RestoreArmorDescription New(string id, int segmentsCount)
		{
			return null;
		}
	}
}
