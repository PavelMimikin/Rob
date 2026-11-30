using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Surrender
{
	[BinarySerializable]
	public class SurrenderCommandConfig
	{
		[CompilerGenerated]
		private readonly long _003CCooldownTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CScreamTime_003Ek__BackingField;

		public long CooldownTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownTime_003Ek__BackingField;
			}
		}

		public long ScreamTime
		{
			[CompilerGenerated]
			get
			{
				return _003CScreamTime_003Ek__BackingField;
			}
		}

		public SurrenderCommandConfig(long cooldownTime, long screamTime)
		{
		}
	}
}
