using System.Numerics;
using Models.References.Character;

namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData
	{
		public CharacterControllerStateDescription CharacterState;

		public bool IsWaterCheckState;

		public Vector3 BodyPosition;

		public float CapsuleLength;

		public float CapsuleRadius;

		public bool WaterFound;

		public int WaterEntityId;

		public float WaterSurfacePlaneDistance;

		public void Clear()
		{
		}

		public void CopyFrom(PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData source)
		{
		}
	}
}
