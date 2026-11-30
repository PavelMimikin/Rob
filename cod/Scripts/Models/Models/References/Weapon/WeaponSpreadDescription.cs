using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponSpreadDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly WeaponSpread _003CValue_003Ek__BackingField;

		public WeaponSpread Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public WeaponSpreadDescription(string id, int index, WeaponSpread value)
			: base(null, 0)
		{
		}
	}
}
