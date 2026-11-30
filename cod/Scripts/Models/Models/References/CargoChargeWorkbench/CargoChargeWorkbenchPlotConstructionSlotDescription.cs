using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench
{
	[BinarySerializable]
	public class CargoChargeWorkbenchPlotConstructionSlotDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchTypeDescription> _003CWorkbenchTypeFunc_003Ek__BackingField;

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

		public Func<CargoChargeWorkbenchTypeDescription> WorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchTypeDescription WorkbenchType
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchPlotConstructionSlotDescription(Vector3 position, Quaternion orientation, Func<CargoChargeWorkbenchTypeDescription> workbenchTypeFunc)
		{
		}
	}
}
