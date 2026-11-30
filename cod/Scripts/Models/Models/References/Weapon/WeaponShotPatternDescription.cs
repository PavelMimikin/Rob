using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponShotPatternDescription : MyEnumItem
	{
		public const int MaxPatternsPerShot = 8;

		[CompilerGenerated]
		private readonly WeaponShotPattern[] _003CPatterns_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		public WeaponShotPattern[] Patterns
		{
			[CompilerGenerated]
			get
			{
				return _003CPatterns_003Ek__BackingField;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public WeaponShotPatternDescription(string id, int index, WeaponShotPattern[] patterns)
			: base(null, 0)
		{
		}
	}
}
