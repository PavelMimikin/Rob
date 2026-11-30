using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.EventModel;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "groundedEvent", "swimmingStartEvent", "timeFalling" })]
	public class CharacterControllerStateByGroundAndWaterSystem : System<ValueTuple<CharacterControllerModel, IEventModel, IEventModel, IPrimitiveModel<long>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private CharacterControllerStateDescription GetNewState(CharacterControllerModel character)
		{
			return null;
		}

		public CharacterControllerStateByGroundAndWaterSystem()
			: base(0)
		{
		}
	}
}
