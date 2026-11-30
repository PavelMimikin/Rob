using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.CargoOpenWorkbench;
using References.Attributes;

namespace Models.References.CargoWorkbench
{
	[BinarySerializable]
	public class CargoWorkbenchPlotConstructionSlotDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003CWorkbenchTypeFunc_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoWorkbenchTypeDescription WorkbenchType
		{
			get
			{
				return null;
			}
		}

		public CargoWorkbenchPlotConstructionSlotDescription(Vector3 position, Quaternion orientation, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc)
		{
		}
	}
}
