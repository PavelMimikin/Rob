using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.SimpleDotPhysics.Models;

namespace Game.Battle.Entities.VehicleLoot
{
	public class VehicleLootClientModel
	{
		[CompilerGenerated]
		private readonly EntityDataStateModel _003CDataState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MovementTimeline _003CMovementTimeline_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetMovementModel _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SleepStateSimpleDotPhysicsModel _003CSleepState_003Ek__BackingField;

		public EntityDataStateModel DataState
		{
			[CompilerGenerated]
			get
			{
				return _003CDataState_003Ek__BackingField;
			}
		}

		public MovementTimeline MovementTimeline
		{
			[CompilerGenerated]
			get
			{
				return _003CMovementTimeline_003Ek__BackingField;
			}
		}

		public SetMovementModel Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public SleepStateSimpleDotPhysicsModel SleepState
		{
			[CompilerGenerated]
			get
			{
				return _003CSleepState_003Ek__BackingField;
			}
		}
	}
}
