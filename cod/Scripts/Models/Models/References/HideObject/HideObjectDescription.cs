using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.HideObject
{
	[BinarySerializable]
	public class HideObjectDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CHideTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCheckTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CHideOutPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CHideInPosition_003Ek__BackingField;

		public long HideTime
		{
			[CompilerGenerated]
			get
			{
				return _003CHideTime_003Ek__BackingField;
			}
		}

		public long CheckTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckTime_003Ek__BackingField;
			}
		}

		public Vector3 HideOutPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CHideOutPosition_003Ek__BackingField;
			}
		}

		public Vector3 HideInPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CHideInPosition_003Ek__BackingField;
			}
		}

		public HideObjectDescription(string id, int index, long hideTime, long checkTime, Vector3 hideOutPosition, Vector3 hideInPosition)
			: base(null, 0)
		{
		}
	}
}
