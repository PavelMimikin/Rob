using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class CumulativeItemTypeDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CRequiresAuthority_003Ek__BackingField;

		public bool RequiresAuthority
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiresAuthority_003Ek__BackingField;
			}
		}

		public CumulativeItemTypeDescription(string id, int index, bool requiresAuthority)
			: base(null, 0)
		{
		}
	}
}
