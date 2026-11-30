using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.Prediction.Models;
using Game.Global.Party;

namespace Game.Battle.Entities.Vehicles.Models
{
	public abstract class VehicleClientModel
	{
		[CompilerGenerated]
		private readonly SetMovementModel _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleRotationModel _003CRotation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSuspensionLimitCollisionModel _003CSuspensionLimitCollision_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineTimeOffsetTargetModel _003CTimeOffsetTarget_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineTimeOffsetModel _003CTimeOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EntityDeadReckoningModel _003CDeadReckoning_003Ek__BackingField;

		public SetMovementModel Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public VehicleRotationModel Rotation
		{
			[CompilerGenerated]
			get
			{
				return _003CRotation_003Ek__BackingField;
			}
		}

		public VehicleSuspensionLimitCollisionModel SuspensionLimitCollision
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionLimitCollision_003Ek__BackingField;
			}
		}

		public TimelineTimeOffsetTargetModel TimeOffsetTarget
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeOffsetTarget_003Ek__BackingField;
			}
		}

		public TimelineTimeOffsetModel TimeOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeOffset_003Ek__BackingField;
			}
		}

		public EntityDeadReckoningModel DeadReckoning
		{
			[CompilerGenerated]
			get
			{
				return _003CDeadReckoning_003Ek__BackingField;
			}
		}

		public float SqrDistanceToPlayer { get; set; }
	}
}
