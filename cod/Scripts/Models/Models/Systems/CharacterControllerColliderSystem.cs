using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.Crouch;
using Models.Models.Knockout;
using Models.Models.PhysicsScene;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "crouchModel", "knockoutModel" })]
	public class CharacterControllerColliderSystem : System<ValueTuple<CharacterControllerModel, CrouchModel, KnockoutModel>>
	{
		private readonly PhysicsSceneModel _scene;

		public CharacterControllerColliderSystem(PhysicsSceneModel scene)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
