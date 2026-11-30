using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench
{
	public static class CargoChargeWorkbenchTypeDescriptions
	{
		private static readonly Enum<CargoChargeWorkbenchTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoChargeWorkbenchTypeDescription _003CGardenBed_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoChargeWorkbenchTypeDescription _003CLabFreezer_003Ek__BackingField;

		public static ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoChargeWorkbenchTypeDescription GardenBed
		{
			[CompilerGenerated]
			get
			{
				return _003CGardenBed_003Ek__BackingField;
			}
		}

		public static CargoChargeWorkbenchTypeDescription LabFreezer
		{
			[CompilerGenerated]
			get
			{
				return _003CLabFreezer_003Ek__BackingField;
			}
		}

		private static CargoChargeWorkbenchTypeDescription New(string id)
		{
			return null;
		}
	}
}
