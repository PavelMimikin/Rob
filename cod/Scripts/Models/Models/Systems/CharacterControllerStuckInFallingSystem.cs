using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.LastPosition;
using Models.Models.TransformModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "transform", "lastPosition" })]
	public class CharacterControllerStuckInFallingSystem : System<ValueTuple<CharacterControllerModel, ITransformModel, LastPositionModel>>
	{
		private const float _eps = 0.01f;

		protected override void Tick(ITick tick)
		{
		}

		public CharacterControllerStuckInFallingSystem()
			: base(0)
		{
		}
	}
}
