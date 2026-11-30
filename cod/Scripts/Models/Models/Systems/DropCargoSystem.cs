using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.DropCargoModel;
using Models.Models.EventModel;
using Models.Models.TransformModel;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "dropCargoEvent", "cargoModel", "transformModel", "characterControllerModel" })]
	public class DropCargoSystem : System<ValueTuple<IEventModel, CharacterCargoModel, ITransformModel, CharacterControllerModel>>
	{
		private readonly IDropCargoModel _dropCargoModel;

		public DropCargoSystem(IDropCargoModel dropCargoModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
