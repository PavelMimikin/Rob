using System;
using System.Runtime.CompilerServices;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using References.Attributes;

namespace Models.References.CargoWorkbench
{
	[BinarySerializable]
	public class CargoWorkbenchTypeConfig
	{
		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003CCommonTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003CLaboratoryTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchTypeDescription> _003CGardenBedsTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchTypeDescription> _003CMethFreezerTypeFunc_003Ek__BackingField;

		public CargoWorkbenchTypeDescription CommonType
		{
			get
			{
				return null;
			}
		}

		public CargoWorkbenchTypeDescription LaboratoryType
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchTypeDescription GardenBedsType
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchTypeDescription MethFreezerType
		{
			get
			{
				return null;
			}
		}

		public Func<CargoWorkbenchTypeDescription> CommonTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonTypeFunc_003Ek__BackingField;
			}
		}

		public Func<CargoWorkbenchTypeDescription> LaboratoryTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLaboratoryTypeFunc_003Ek__BackingField;
			}
		}

		public Func<CargoChargeWorkbenchTypeDescription> GardenBedsTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CGardenBedsTypeFunc_003Ek__BackingField;
			}
		}

		public Func<CargoChargeWorkbenchTypeDescription> MethFreezerTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMethFreezerTypeFunc_003Ek__BackingField;
			}
		}

		public CargoWorkbenchTypeConfig(Func<CargoWorkbenchTypeDescription> commonTypeFunc, Func<CargoWorkbenchTypeDescription> laboratoryTypeFunc, Func<CargoChargeWorkbenchTypeDescription> gardenBedsTypeFunc, Func<CargoChargeWorkbenchTypeDescription> methFreezerTypeFunc)
		{
		}
	}
}
