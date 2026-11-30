using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.PoopPile
{
	[BinarySerializable]
	public class PoopPileConfig
	{
		[CompilerGenerated]
		private readonly int _003CUsersLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRemovePoopPileTime_003Ek__BackingField;

		public int UsersLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CUsersLimit_003Ek__BackingField;
			}
		}

		public long RemovePoopPileTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRemovePoopPileTime_003Ek__BackingField;
			}
		}

		public PoopPileConfig(int usersLimit, long removePoopPileTime)
		{
		}
	}
}
