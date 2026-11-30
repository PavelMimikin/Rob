using System.Runtime.CompilerServices;
using Models.References.Character;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponCharacterSpeedDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly CharacterSpeed _003CValue_003Ek__BackingField;

		public CharacterSpeed Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public WeaponCharacterSpeedDescription(string id, int index, CharacterSpeed value)
			: base(null, 0)
		{
		}
	}
}
