using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterWheelsBaseDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003COffsetFromPivotY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003COffsetFromPivotZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWidth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLength_003Ek__BackingField;

		public float OffsetFromPivotY
		{
			[CompilerGenerated]
			get
			{
				return _003COffsetFromPivotY_003Ek__BackingField;
			}
		}

		public float OffsetFromPivotZ
		{
			[CompilerGenerated]
			get
			{
				return _003COffsetFromPivotZ_003Ek__BackingField;
			}
		}

		public float Width
		{
			[CompilerGenerated]
			get
			{
				return _003CWidth_003Ek__BackingField;
			}
		}

		public float Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

		public HelicopterWheelsBaseDescription(string id, int index, float offsetFromPivotY, float offsetFromPivotZ, float width, float length)
			: base(null, 0)
		{
		}
	}
}
