using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.CharacterInterrupt;
using Models.Models.DropCargoModel;
using Models.Models.EventModel;
using Models.Models.TransformModel;
using Models.Models.WorldInterruptModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "swimmingStartEvent", "enteredDeepWaterEvent", "interrupt", "characterCargo", "transform" })]
	public class BattleCharacterInterruptionsByCharacterControllerSystem : System<ValueTuple<CharacterControllerModel, IEventModel, IEventModel, CharacterInterruptModel, CharacterCargoModel, ITransformModel>>
	{
		private readonly IDropCargoModel _dropCargoModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		public BattleCharacterInterruptionsByCharacterControllerSystem(IDropCargoModel dropCargoModel, IWorldInterruptModel worldInterruptModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
