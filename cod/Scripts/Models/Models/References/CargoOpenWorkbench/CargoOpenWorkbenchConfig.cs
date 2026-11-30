using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoOpenWorkbenchConfig
	{
		[CompilerGenerated]
		private readonly int _003CBaseAvailableSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003CCommonTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003CLaboratoryTypeFunc_003Ek__BackingField;

		public int BaseAvailableSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseAvailableSlotsCount_003Ek__BackingField;
			}
		}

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

		public CargoOpenWorkbenchConfig(int baseAvailableSlotsCount, Func<CargoWorkbenchTypeDescription> commonTypeFunc, Func<CargoWorkbenchTypeDescription> laboratoryTypeFunc)
		{
		}
	}
}
