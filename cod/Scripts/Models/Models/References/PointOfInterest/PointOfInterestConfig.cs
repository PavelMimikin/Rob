using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.PointOfInterest
{
	[BinarySerializable]
	public class PointOfInterestConfig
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

		public PointOfInterestConfig(long useTime)
		{
		}
	}
}
