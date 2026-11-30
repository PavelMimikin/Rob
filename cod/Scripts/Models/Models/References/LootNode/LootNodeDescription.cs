using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootNode
{
	[BinarySerializable]
	public class LootNodeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsLocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompletelyLootedCumulativePoints_003Ek__BackingField;

		public bool IsLocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLocked_003Ek__BackingField;
			}
		}

		public int CompletelyLootedCumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCompletelyLootedCumulativePoints_003Ek__BackingField;
			}
		}

		public LootNodeDescription(string id, int index, bool isLocked, int completelyLootedCumulativePoints)
			: base(null, 0)
		{
		}
	}
}
