using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Builder
{
	[BinarySerializable]
	public class PlotConstructionSlotDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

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

		public PlotConstructionSlotDescription(Vector3 position, Quaternion orientation)
		{
		}
	}
}
