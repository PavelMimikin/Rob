using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.BodyId;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterControllerGround;
using Models.Models.CharacterControllerWater;
using Models.Models.GroundConstraints;
using Models.Models.PrimitiveModel;
using Models.Models.WaterConstraints;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.Models.CharacterController
{
	public class CharacterControllerModel
	{
		private readonly BodyIdModel _bodyIdModel;

		private readonly ICapsuleColliderParamsModel _capsuleColliderParams;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _state;

		private readonly CharacterControllerGroundModel _characterControllerGround;

		private readonly CharacterControllerWaterModel _characterControllerWater;

		private readonly GroundConstraintsModel _groundConstraintsModel;

		private readonly WaterConstraintsModel _waterConstraintsModel;

		private readonly CharacterControllerData _data;

		[CompilerGenerated]
		private readonly PhysicsCharacterConfig _003CConfig_003Ek__BackingField;

		public PhysicsBodyId BodyId
		{
			get
			{
				return default(PhysicsBodyId);
			}
		}

		public PhysicsCharacterConfig Config
		{
			[CompilerGenerated]
			get
			{
				return _003CConfig_003Ek__BackingField;
			}
		}

		public CharacterControllerStateDescription State
		{
			get
			{
				return null;
			}
		}

		public float CapsuleColliderRadius
		{
			get
			{
				return 0f;
			}
		}

		public float CapsuleColliderLength
		{
			get
			{
				return 0f;
			}
		}

		public float CapsuleColliderDistanceToGround
		{
			get
			{
				return 0f;
			}
		}

		public bool GroundFound
		{
			get
			{
				return false;
			}
		}

		public Vector3 GroundPoint
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 GroundNormal
		{
			get
			{
				return default(Vector3);
			}
		}

		public byte GroundSurfaceType
		{
			get
			{
				return 0;
			}
		}

		public bool GroundConstraintContains
		{
			get
			{
				return false;
			}
		}

		public int GroundConstraintId
		{
			get
			{
				return 0;
			}
		}

		public float HeightAboveWater { get; private set; }

		public bool WaterFound
		{
			get
			{
				return false;
			}
		}

		public float WaterZoneSurfacePlaneDistance
		{
			get
			{
				return 0f;
			}
		}

		public bool WaterFoundBySphereCast
		{
			get
			{
				return false;
			}
		}

		public int WaterZoneEntityIdBySphereCast
		{
			get
			{
				return 0;
			}
		}

		public bool WaterFoundByCollision
		{
			get
			{
				return false;
			}
		}

		public int WaterZoneEntityIdByCollision
		{
			get
			{
				return 0;
			}
		}

		public bool WaterConstraintContains
		{
			get
			{
				return false;
			}
		}

		public int WaterConstraintId
		{
			get
			{
				return 0;
			}
		}

		public bool ForwardMovementConstraintContains { get; private set; }

		public int ForwardMovementConstraintId1 { get; private set; }

		public int ForwardMovementConstraintId2 { get; private set; }

		public Vector2 MoveInput { get; private set; }

		public Vector3 LookInput { get; private set; }

		public Vector3 InputVelocityDirection { get; set; }

		public float InputVelocityMagnitude { get; set; }

		public float LastInputVelocityX
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float LastInputVelocityY
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float LastInputVelocityZ
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector3 LastInputVelocity
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public float AirVelocityY
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float AirIntegratedVelocityY { get; set; }

		public float AirControlVelocityX
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float AirControlVelocityZ
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float AirControlIntegratedVelocityX { get; set; }

		public float AirControlIntegratedVelocityZ { get; set; }

		public Vector3 ImpulseVelocity { get; set; }

		public bool JumpEvent { get; set; }

		public CharacterMovementType CharacterMovementType { get; set; }

		public byte StuckInFallingStateCounter
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public CharacterControllerModel(BodyIdModel bodyIdModel, ICapsuleColliderParamsModel capsuleColliderParams, IPrimitiveModel<CharacterControllerStateDescription> state, CharacterControllerGroundModel characterControllerGround, CharacterControllerWaterModel characterControllerWater, GroundConstraintsModel groundConstraintsModel, WaterConstraintsModel waterConstraintsModel, PhysicsCharacterConfig config, CharacterControllerData data)
		{
		}

		public void SetState(CharacterControllerStateDescription state)
		{
		}

		public void SetCapsuleColliderParams(float radius, float length, float distanceToGround)
		{
		}

		public void UpdateGround(bool groundFound, Vector3 groundPoint, Vector3 groundNormal, byte groundSurfaceType)
		{
		}

		public void ClearGround()
		{
		}

		public void SetGroundConstraint(int id)
		{
		}

		public void ClearGroundConstraint()
		{
		}

		public void SetHeightAboveWater(float heightAboveWater)
		{
		}

		public void SetWater(float waterZoneSurfacePlaneDistance)
		{
		}

		public void ClearWater()
		{
		}

		public void SetWaterBySphereCast(int waterZoneEntityId)
		{
		}

		public void ClearWaterBySphereCast()
		{
		}

		public void SetWaterByCollision(int waterZoneEntityId)
		{
		}

		public void ClearWaterByCollision()
		{
		}

		public void SetWaterConstraint(int id)
		{
		}

		public void ClearWaterConstraint()
		{
		}

		public void SetForwardMovementConstraint(int id1, int id2)
		{
		}

		public void ClearForwardMovementConstraint()
		{
		}

		public void SetInput(Vector2 move, Vector3 look)
		{
		}

		public void IntegrateVelocity(float oldVelocity, float acceleration, float dt, out float newVelocity, out float newIntegratedVelocity)
		{
			newVelocity = default(float);
			newIntegratedVelocity = default(float);
		}

		public void RecalculateVelocityByIntegratedVelocity(float integratedVelocity, float acceleration, float dt, out float newVelocity, out float newIntegratedVelocity)
		{
			newVelocity = default(float);
			newIntegratedVelocity = default(float);
		}
	}
}
