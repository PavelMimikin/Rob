using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Arrest
{
	[BinarySerializable]
	public class ArrestConfig
	{
		[CompilerGenerated]
		private readonly long _003CHandcuffTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CArrestingTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CInterruptArrestingTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CGettingUpTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSitTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CForceArrestTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSitFromKnockoutTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CArrestFinishedHideDelay_003Ek__BackingField;

		public long HandcuffTime
		{
			[CompilerGenerated]
			get
			{
				return _003CHandcuffTime_003Ek__BackingField;
			}
		}

		public long ArrestingTime
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestingTime_003Ek__BackingField;
			}
		}

		public long InterruptArrestingTime
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrestingTime_003Ek__BackingField;
			}
		}

		public long GettingUpTime
		{
			[CompilerGenerated]
			get
			{
				return _003CGettingUpTime_003Ek__BackingField;
			}
		}

		public long SitTime
		{
			[CompilerGenerated]
			get
			{
				return _003CSitTime_003Ek__BackingField;
			}
		}

		public long ForceArrestTime
		{
			[CompilerGenerated]
			get
			{
				return _003CForceArrestTime_003Ek__BackingField;
			}
		}

		public long SitFromKnockoutTime
		{
			[CompilerGenerated]
			get
			{
				return _003CSitFromKnockoutTime_003Ek__BackingField;
			}
		}

		public long ArrestFinishedHideDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestFinishedHideDelay_003Ek__BackingField;
			}
		}

		public ArrestConfig(long handcuffTime, long arrestingTime, long interruptArrestingTime, long gettingUpTime, long sitTime, long forceArrestTime, long sitFromKnockoutTime, long arrestFinishedHideDelay)
		{
		}
	}
}
