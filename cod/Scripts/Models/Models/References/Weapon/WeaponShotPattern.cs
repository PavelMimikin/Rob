using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponShotPattern
	{
		[CompilerGenerated]
		private readonly float _003CMandatoryYaw_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMandatoryPitch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRandomYaw_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRandomPitch_003Ek__BackingField;

		public float MandatoryYaw
		{
			[CompilerGenerated]
			get
			{
				return _003CMandatoryYaw_003Ek__BackingField;
			}
		}

		public float MandatoryPitch
		{
			[CompilerGenerated]
			get
			{
				return _003CMandatoryPitch_003Ek__BackingField;
			}
		}

		public float RandomYaw
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomYaw_003Ek__BackingField;
			}
		}

		public float RandomPitch
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomPitch_003Ek__BackingField;
			}
		}

		public WeaponShotPattern(float mandatoryYaw = 0f, float mandatoryPitch = 0f, float randomYaw = 0f, float randomPitch = 0f)
		{
		}
	}
}
