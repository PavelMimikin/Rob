using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class SlideDoorPartDescription
	{
		[CompilerGenerated]
		private readonly DoorPartDescription _003CDoorPartDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSlideOffset_003Ek__BackingField;

		public DoorPartDescription DoorPartDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorPartDescription_003Ek__BackingField;
			}
		}

		public Vector3 SlideOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CSlideOffset_003Ek__BackingField;
			}
		}

		public SlideDoorPartDescription(DoorPartDescription doorPartDescription, Vector3 slideOffset)
		{
		}
	}
}
