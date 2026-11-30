using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.LookDirection;
using Models.Models.Sprint;
using Models.Models.TransformModel;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "characterController", "sprint", "transform", "lookDirection" })]
	public class AdaptMoveInputToSprintSystem : System<ValueTuple<CharacterControllerModel, SprintModel, ITransformModel, LookDirectionModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private static Vector2 RotateYawVectorTowardsMoveInput(Vector2 current, Vector2 target, PhysicsCharacterConfig config)
		{
			return default(Vector2);
		}

		public AdaptMoveInputToSprintSystem()
			: base(0)
		{
		}
	}
}
