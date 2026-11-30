using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterSkinColorDescription : MyEnumItem
	{
		public CharacterSkinColorDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
