using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using References.Attributes;

namespace Models.References.KinematicObject
{
	[BinarySerializable]
	public class KinematicObjectMovementDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition2_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation2_003Ek__BackingField;

		public Vector3 Position1
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition1_003Ek__BackingField;
			}
		}

		public Quaternion Orientation1
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation1_003Ek__BackingField;
			}
		}

		public Vector3 Position2
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition2_003Ek__BackingField;
			}
		}

		public Quaternion Orientation2
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation2_003Ek__BackingField;
			}
		}

		public KinematicObjectMovementDescription([In][IsReadOnly] ref Vector3 position1, [In][IsReadOnly] ref Quaternion orientation1, [In][IsReadOnly] ref Vector3 position2, [In][IsReadOnly] ref Quaternion orientation2)
		{
		}
	}
}
