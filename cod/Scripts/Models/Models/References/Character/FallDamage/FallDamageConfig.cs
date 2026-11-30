using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character.FallDamage
{
	[BinarySerializable]
	public class FallDamageConfig
	{
		[CompilerGenerated]
		private readonly float _003CStartTrackVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDamageMinDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDamageMaxDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxDamage_003Ek__BackingField;

		public float StartTrackVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTrackVelocity_003Ek__BackingField;
			}
		}

		public float DamageMinDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageMinDistance_003Ek__BackingField;
			}
		}

		public float DamageMaxDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageMaxDistance_003Ek__BackingField;
			}
		}

		public int MinDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CMinDamage_003Ek__BackingField;
			}
		}

		public int MaxDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDamage_003Ek__BackingField;
			}
		}

		public FallDamageConfig(float startTrackVelocity, float damageMinDistance, float damageMaxDistance, int minDamage, int maxDamage)
		{
		}
	}
}
