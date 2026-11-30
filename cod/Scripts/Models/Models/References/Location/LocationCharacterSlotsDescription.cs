using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location
{
	[BinarySerializable]
	public class LocationCharacterSlotsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattleCharacterSlotDescription> _003CSlots_003Ek__BackingField;

		public int SlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotsCount_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattleCharacterSlotDescription> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public LocationCharacterSlotsDescription(string id, int index, int slotsCount)
			: base(null, 0)
		{
		}
	}
}
