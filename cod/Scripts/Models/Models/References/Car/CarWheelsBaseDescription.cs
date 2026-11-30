using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarWheelsBaseDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CWheelBaseLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWheelBaseWidth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWheelBaseOffsetZ_003Ek__BackingField;

		public float WheelBaseLength
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelBaseLength_003Ek__BackingField;
			}
		}

		public float WheelBaseWidth
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelBaseWidth_003Ek__BackingField;
			}
		}

		public float WheelBaseOffsetZ
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelBaseOffsetZ_003Ek__BackingField;
			}
		}

		public CarWheelsBaseDescription(string id, int index, float wheelBaseLength, float wheelBaseWidth, float wheelBaseOffsetZ)
			: base(null, 0)
		{
		}
	}
}
