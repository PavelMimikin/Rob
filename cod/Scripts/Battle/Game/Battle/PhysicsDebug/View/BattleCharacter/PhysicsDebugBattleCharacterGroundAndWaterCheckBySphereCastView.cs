using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.BattleCharacter
{
	[Serializable]
	public struct PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastView
	{
		[Space]
		public string CharacterState;

		public bool IsGroundAndWaterCheckState;

		[Space]
		public Vector3 SphereCastFrom;

		public Vector3 SphereCastDirection;

		public float SphereCastLengthDefault;

		public float SphereCastRadiusDefault;

		public float SphereCastLengthVsCharacter;

		public float SphereCastRadiusVsCharacter;

		[Space]
		public bool GroundFound;

		public Vector3 GroundContactPosition;

		public Vector3 GroundContactNormal;

		public float GroundContactDistance;

		public byte GroundContactSurfaceType;

		[Space]
		public bool WaterFound;

		public Vector3 WaterContactPosition;

		public Vector3 WaterContactNormal;

		public float WaterContactDistance;

		public byte WaterContactSurfaceType;

		public float WaterSurfacePlaneDistance;

		[Space]
		[Header("Debug Draw Settings")]
		public bool ShowRawSphereCastDefault;

		public bool ShowRawSphereCastVsCharacter;

		public bool ShowSphereCastGroundHitDefault;

		public bool ShowSphereCastGroundHitVsCharacter;

		public bool ShowSphereCastWaterHit;

		[IsReadOnly]
		public void OnDrawGizmos()
		{
		}

		[IsReadOnly]
		private void DrawGizmosSphereCast([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius, bool hasContact, [In][IsReadOnly] ref Vector3 contactPosition, [In][IsReadOnly] ref Vector3 contactNormal, Color color, float alpha, Color contactColor)
		{
		}
	}
}
