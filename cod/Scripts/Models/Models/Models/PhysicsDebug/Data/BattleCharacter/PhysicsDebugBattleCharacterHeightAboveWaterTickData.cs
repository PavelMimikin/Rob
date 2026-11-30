using System.Numerics;

namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugBattleCharacterHeightAboveWaterTickData
	{
		public bool WaterFound;

		public Vector3 BodyPosition;

		public float CapsuleLength;

		public float CapsuleRadius;

		public float CharacterCapsuleLength;

		public float CharacterCapsuleRadius;

		public float WaterZoneSurfacePlaneDistance;

		public float CharacterTopPointY;

		public float CharacterHeightAboveWater;

		public bool EnteredDeepWaterByCrouch;

		public bool CharacterHeightAboveWaterChangedByCrouch;

		public float CharacterHeightAboveWaterByCrouch;

		public bool EnteredDeepWaterByKnockout;

		public float CharacterHeightAboveWaterResult;

		public void Clear()
		{
		}

		public void CopyFrom(PhysicsDebugBattleCharacterHeightAboveWaterTickData source)
		{
		}
	}
}
