using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BreakableCollider
{
	[BinarySerializable]
	public class BreakableCollidersResetConfig : MyEnumItem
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

		public BreakableCollidersResetConfig(string id, int index, long resetTime, long prolongResetTime)
			: base(null, 0)
		{
		}
	}
}
