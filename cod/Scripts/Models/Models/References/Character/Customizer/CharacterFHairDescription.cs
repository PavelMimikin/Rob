using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterFHairDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNoHair_003Ek__BackingField;

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool NoHair
		{
			[CompilerGenerated]
			get
			{
				return _003CNoHair_003Ek__BackingField;
			}
		}

		public CharacterFHairDescription(string id, int index, bool isHidden, bool noHair)
			: base(null, 0)
		{
		}
	}
}
