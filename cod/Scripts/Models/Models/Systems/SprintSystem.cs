using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterInterrupt;
using Models.Models.Request;
using Models.Models.Sprint;
using Models.Models.WorldInterruptModel;
using Models.References.Input;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "sprintRequest", "sprintModel", "interruptModel" })]
	public class SprintSystem : System<ValueTuple<RequestModel<SprintInputDescription>, SprintModel, CharacterInterruptModel>>
	{
		private readonly IWorldInterruptModel _worldInterruptModel;

		public SprintSystem(IWorldInterruptModel worldInterruptModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
