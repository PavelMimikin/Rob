using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.HoldingCell
{
	[BinarySerializable]
	public class HoldingCellEntityDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellDescription _003CDescription_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public HoldingCellDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public HoldingCellEntityDescription(string id, int index, int entityId, HoldingCellDescription description)
			: base(null, 0)
		{
		}
	}
}
