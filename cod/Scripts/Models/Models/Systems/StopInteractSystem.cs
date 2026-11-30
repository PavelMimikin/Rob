using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterValidation;
using Models.Models.Interact;
using Models.Models.PositionModel;
using Models.Models.WorldEntities;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "validationModel", "interactModel", "positionModel" })]
	public class StopInteractSystem : System<ValueTuple<CharacterValidationModel, InteractModel, IPositionModel>>
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		public StopInteractSystem(WorldEntitiesModel worldEntitiesModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
