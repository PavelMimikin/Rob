using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponStateSpread
	{
		[CompilerGenerated]
		private readonly float _003CMin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMax_003Ek__BackingField;

		public float Min
		{
			[CompilerGenerated]
			get
			{
				return _003CMin_003Ek__BackingField;
			}
		}

		public float Max
		{
			[CompilerGenerated]
			get
			{
				return _003CMax_003Ek__BackingField;
			}
		}

		public WeaponStateSpread(float min, float max)
		{
		}
	}
}
