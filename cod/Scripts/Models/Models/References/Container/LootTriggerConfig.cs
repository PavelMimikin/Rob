using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class LootTriggerConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxTriggersPerLoot_003Ek__BackingField;

		public int MaxTriggersPerLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxTriggersPerLoot_003Ek__BackingField;
			}
		}

		public LootTriggerConfig(int maxTriggersPerLoot)
		{
		}
	}
}
