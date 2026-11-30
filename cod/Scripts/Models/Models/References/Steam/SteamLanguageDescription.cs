using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Steam
{
	[BinarySerializable]
	public class SteamLanguageDescription : MyEnumItem
	{
		public SteamLanguageDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
