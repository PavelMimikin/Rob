using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Helicopter.Settings
{
	[BinarySerializable]
	public class HelicopterConfig
	{
		[CompilerGenerated]
		private readonly float _003CSuspensionLimitAllowedPenetration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionLimitErrorCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionLimitRestitution_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinTouchGroundWheelsForGroundedHandlingState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxAngleFromWheelsToGroundSurfaceInDegree_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLargeSlopeGroundSurfaceAngleInDegree_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxAngleFromWheelsToGroundSurfaceCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLargeSlopeGroundSurfaceAngleCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CTakeLargeSlopeAsGround_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDeathFromWaterOffsetY_003Ek__BackingField;

		public float SuspensionLimitAllowedPenetration
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionLimitAllowedPenetration_003Ek__BackingField;
			}
		}

		public float SuspensionLimitErrorCorrection
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionLimitErrorCorrection_003Ek__BackingField;
			}
		}

		public float SuspensionLimitRestitution
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionLimitRestitution_003Ek__BackingField;
			}
		}

		public int MinTouchGroundWheelsForGroundedHandlingState
		{
			[CompilerGenerated]
			get
			{
				return _003CMinTouchGroundWheelsForGroundedHandlingState_003Ek__BackingField;
			}
		}

		public float MaxAngleFromWheelsToGroundSurfaceInDegree
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxAngleFromWheelsToGroundSurfaceInDegree_003Ek__BackingField;
			}
		}

		public float LargeSlopeGroundSurfaceAngleInDegree
		{
			[CompilerGenerated]
			get
			{
				return _003CLargeSlopeGroundSurfaceAngleInDegree_003Ek__BackingField;
			}
		}

		public float MaxAngleFromWheelsToGroundSurfaceCos
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxAngleFromWheelsToGroundSurfaceCos_003Ek__BackingField;
			}
		}

		public float LargeSlopeGroundSurfaceAngleCos
		{
			[CompilerGenerated]
			get
			{
				return _003CLargeSlopeGroundSurfaceAngleCos_003Ek__BackingField;
			}
		}

		public bool TakeLargeSlopeAsGround
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeLargeSlopeAsGround_003Ek__BackingField;
			}
		}

		public float DeathFromWaterOffsetY
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathFromWaterOffsetY_003Ek__BackingField;
			}
		}

		public HelicopterConfig(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, int minTouchGroundWheelsForGroundedHandlingState, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, float deathFromWaterOffsetY)
		{
		}
	}
}
