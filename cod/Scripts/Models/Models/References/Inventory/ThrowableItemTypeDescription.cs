using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class ThrowableItemTypeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CCooldown_003Ek__BackingField;

		public bool HasCooldown
		{
			get
			{
				return false;
			}
		}

		public long Cooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldown_003Ek__BackingField;
			}
		}

		public ThrowableItemTypeDescription(string id, int index, long cooldown)
			: base(null, 0)
		{
		}
	}
}
