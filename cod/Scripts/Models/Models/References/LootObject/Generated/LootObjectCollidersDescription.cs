using System.Runtime.CompilerServices;
using Models.References.Colliders;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootObject.Generated
{
	[BinarySerializable]
	public class LootObjectCollidersDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public LootObjectCollidersDescription(string id, int index, CollidersDescription colliders)
			: base(null, 0)
		{
		}
	}
}
