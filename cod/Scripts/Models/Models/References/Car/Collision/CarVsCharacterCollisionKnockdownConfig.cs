using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Collision
{
	[BinarySerializable]
	public class CarVsCharacterCollisionKnockdownConfig
	{
		[CompilerGenerated]
		private readonly float _003CCharacterStartImpulseSpeed_003Ek__BackingField;

		public float CharacterStartImpulseSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterStartImpulseSpeed_003Ek__BackingField;
			}
		}

		public CarVsCharacterCollisionKnockdownConfig(float characterStartImpulseSpeed)
		{
		}
	}
}
