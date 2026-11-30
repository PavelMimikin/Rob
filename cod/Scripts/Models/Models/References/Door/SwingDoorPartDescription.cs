using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class SwingDoorPartDescription
	{
		[CompilerGenerated]
		private readonly DoorPartDescription _003CDoorPartDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003COpeningAngleDegrees_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COpeningForwardRotation_003Ek__BackingField;

		public DoorPartDescription DoorPartDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorPartDescription_003Ek__BackingField;
			}
		}

		public float OpeningAngleDegrees
		{
			[CompilerGenerated]
			get
			{
				return _003COpeningAngleDegrees_003Ek__BackingField;
			}
		}

		public Quaternion OpeningForwardRotation
		{
			[CompilerGenerated]
			get
			{
				return _003COpeningForwardRotation_003Ek__BackingField;
			}
		}

		public SwingDoorPartDescription(DoorPartDescription doorPartDescription, float openingAngleDegrees)
		{
		}
	}
}
