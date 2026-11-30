using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterEyeColorDescription : MyEnumItem
	{
		public CharacterEyeColorDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
