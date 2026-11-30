using System.Numerics;
using Models.References.Character;

namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData
	{
		public CharacterControllerStateDescription CharacterState;

		public bool IsGroundAndWaterCheckState;

		public Vector3 SphereCastFrom;

		public Vector3 SphereCastDirection;

		public float SphereCastLengthDefault;

		public float SphereCastRadiusDefault;

		public float SphereCastLengthVsCharacter;

		public float SphereCastRadiusVsCharacter;

		public bool GroundFound;

		public Vector3 GroundContactPosition;

		public Vector3 GroundContactNormal;

		public float GroundContactDistance;

		public byte GroundContactSurfaceType;

		public bool WaterFound;

		public Vector3 WaterContactPosition;

		public Vector3 WaterContactNormal;

		public float WaterContactDistance;

		public byte WaterContactSurfaceType;

		public float WaterSurfacePlaneDistance;

		public void Clear()
		{
		}

		public void CopyFrom(PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData source)
		{
		}
	}
}
