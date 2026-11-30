using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterMarkDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public CharacterMarkDescription(string id, int index, bool isHidden)
			: base(null, 0)
		{
		}
	}
}
