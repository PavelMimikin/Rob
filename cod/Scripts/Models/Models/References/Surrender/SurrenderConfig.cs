using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Surrender
{
	[BinarySerializable]
	public class SurrenderConfig
	{
		[CompilerGenerated]
		private readonly long _003CEnterTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCooldownTime_003Ek__BackingField;

		public long EnterTime
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterTime_003Ek__BackingField;
			}
		}

		public long CooldownTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownTime_003Ek__BackingField;
			}
		}

		public SurrenderConfig(long enterTime, long cooldownTime)
		{
		}
	}
}
