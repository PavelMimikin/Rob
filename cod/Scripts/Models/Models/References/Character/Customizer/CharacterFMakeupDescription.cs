using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterFMakeupDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsClear_003Ek__BackingField;

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool IsClear
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClear_003Ek__BackingField;
			}
		}

		public CharacterFMakeupDescription(string id, int index, bool isHidden, bool isClear)
			: base(null, 0)
		{
		}
	}
}
