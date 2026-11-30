using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Car.Settings
{
	[BinarySerializable]
	public class CarConfig
	{
		[CompilerGenerated]
		private readonly float _003CSuspensionLimitAllowedPenetration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionLimitErrorCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionLimitRestitution_003Ek__BackingField;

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
		private readonly long _003CDisableSirenDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnvironmentCollisionVerticalFrictionVerticalDotLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnvironmentCollisionEdgesFrictionVerticalDotSoftLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnvironmentCollisionEdgesFrictionVerticalDotHardLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnvironmentCollisionEdgesFrictionHorizontalDotHardLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEnvironmentCollisionFlipFrictionVerticalDotLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<byte, float> _003CWheelsFrictionStiffnessModifiersBySurfaceType_003Ek__BackingField;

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

		public long DisableSirenDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CDisableSirenDelay_003Ek__BackingField;
			}
		}

		public float EnvironmentCollisionVerticalFrictionVerticalDotLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironmentCollisionVerticalFrictionVerticalDotLimit_003Ek__BackingField;
			}
		}

		public float EnvironmentCollisionEdgesFrictionVerticalDotSoftLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironmentCollisionEdgesFrictionVerticalDotSoftLimit_003Ek__BackingField;
			}
		}

		public float EnvironmentCollisionEdgesFrictionVerticalDotHardLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironmentCollisionEdgesFrictionVerticalDotHardLimit_003Ek__BackingField;
			}
		}

		public float EnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit_003Ek__BackingField;
			}
		}

		public float EnvironmentCollisionEdgesFrictionHorizontalDotHardLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironmentCollisionEdgesFrictionHorizontalDotHardLimit_003Ek__BackingField;
			}
		}

		public float EnvironmentCollisionFlipFrictionVerticalDotLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironmentCollisionFlipFrictionVerticalDotLimit_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<byte, float> WheelsFrictionStiffnessModifiersBySurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelsFrictionStiffnessModifiersBySurfaceType_003Ek__BackingField;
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

		public CarConfig(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, long disableSirenDelay, float environmentCollisionVerticalFrictionVerticalDotLimit, float environmentCollisionEdgesFrictionVerticalDotSoftLimit, float environmentCollisionEdgesFrictionVerticalDotHardLimit, float environmentCollisionEdgesFrictionHorizontalDotSoftLimit, float environmentCollisionEdgesFrictionHorizontalDotHardLimit, float environmentCollisionFlipFrictionVerticalDotLimit, IReadOnlyDictionary<byte, float> wheelsFrictionStiffnessModifiersBySurfaceType, float deathFromWaterOffsetY)
		{
		}
	}
}
