using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.MetalDetector
{
	[BinarySerializable]
	public class PhysicBoxDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSize_003Ek__BackingField;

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

		public Vector3 Size
		{
			[CompilerGenerated]
			get
			{
				return _003CSize_003Ek__BackingField;
			}
		}

		public PhysicBoxDescription(Vector3 position, Quaternion orientation, Vector3 size)
		{
		}
	}
}
