using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PointOfInterest
{
	[BinarySerializable]
	public class PointOfInterestDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CUseTime_003Ek__BackingField;

		public long UseTime
		{
			[CompilerGenerated]
			get
			{
				return _003CUseTime_003Ek__BackingField;
			}
		}

		public PointOfInterestDescription(string id, int index, long useTime)
			: base(null, 0)
		{
		}
	}
}
