using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DefenseBlock
{
	[BinarySerializable]
	public class DefenseBlockDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CBaseDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDefenseModuleSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSpecialModuleSlotsCount_003Ek__BackingField;

		public int BaseDefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseDefensePoints_003Ek__BackingField;
			}
		}

		public int DefenseModuleSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModuleSlotsCount_003Ek__BackingField;
			}
		}

		public int SpecialModuleSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialModuleSlotsCount_003Ek__BackingField;
			}
		}

		public DefenseBlockDescription(string id, int index, int baseDefensePoints, int defenseModuleSlotsCount, int specialModuleSlotsCount)
			: base(null, 0)
		{
		}
	}
}
