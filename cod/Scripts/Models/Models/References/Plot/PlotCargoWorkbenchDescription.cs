using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;

namespace Models.References.Plot
{
	public class PlotCargoWorkbenchDescription
	{
		[CompilerGenerated]
		private readonly PlotBuildingCargoWorkbenchSlotDescription _003CSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoWorkbenchTypeDescription _003CWorkbenchType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		public PlotBuildingCargoWorkbenchSlotDescription SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
			}
		}

		public CargoWorkbenchTypeDescription WorkbenchType
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbenchType_003Ek__BackingField;
			}
		}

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

		public PlotCargoWorkbenchDescription(PlotBuildingCargoWorkbenchSlotDescription slot, CargoWorkbenchTypeDescription type, Vector3 position, Quaternion orientation)
		{
		}
	}
}
