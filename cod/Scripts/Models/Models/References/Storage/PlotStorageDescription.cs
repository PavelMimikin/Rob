using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.References.Storage
{
	public class PlotStorageDescription
	{
		[CompilerGenerated]
		private readonly StorageSlotDescription _003CSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		public StorageSlotDescription SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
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

		public PlotStorageDescription(StorageSlotDescription slotDescription, Vector3 position, Quaternion orientation)
		{
		}
	}
}
