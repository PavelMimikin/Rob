using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class HealItemDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CHealth_003Ek__BackingField;

		public int Health
		{
			[CompilerGenerated]
			get
			{
				return _003CHealth_003Ek__BackingField;
			}
		}

		public HealItemDescription(string id, int index, int health)
			: base(null, 0)
		{
		}
	}
}
