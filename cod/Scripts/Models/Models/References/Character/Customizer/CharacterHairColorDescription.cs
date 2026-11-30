using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterHairColorDescription : MyEnumItem
	{
		public CharacterHairColorDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
