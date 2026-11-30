using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench
{
	public static class CargoWorkbenchTypeDescriptions
	{
		private static readonly Enum<CargoWorkbenchTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly CargoWorkbenchTypeDescription _003CCommonWorkbench_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CargoWorkbenchTypeDescription _003CLaboratoryWorkbench_003Ek__BackingField;

		public static ReadOnlyEnum<CargoWorkbenchTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CargoWorkbenchTypeDescription CommonWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonWorkbench_003Ek__BackingField;
			}
		}

		public static CargoWorkbenchTypeDescription LaboratoryWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CLaboratoryWorkbench_003Ek__BackingField;
			}
		}

		private static CargoWorkbenchTypeDescription New(string id)
		{
			return null;
		}
	}
}
