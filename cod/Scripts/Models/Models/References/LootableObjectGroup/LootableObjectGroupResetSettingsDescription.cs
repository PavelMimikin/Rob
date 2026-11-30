using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.LootableObjectGroup
{
	[BinarySerializable]
	public class LootableObjectGroupResetSettingsDescription
	{
		[CompilerGenerated]
		private readonly long _003CResetTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CProlongResetTime_003Ek__BackingField;

		public long ResetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CResetTime_003Ek__BackingField;
			}
		}

		public long ProlongResetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongResetTime_003Ek__BackingField;
			}
		}

		public LootableObjectGroupResetSettingsDescription(long resetTime, long prolongResetTime)
		{
		}
	}
}
