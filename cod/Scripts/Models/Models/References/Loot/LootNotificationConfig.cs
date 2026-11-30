using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Loot
{
	[BinarySerializable]
	public class LootNotificationConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxCount_003Ek__BackingField;

		public int MaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCount_003Ek__BackingField;
			}
		}

		public LootNotificationConfig(int maxCount)
		{
		}
	}
}
