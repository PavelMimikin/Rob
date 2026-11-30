using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.DropCargoModel;
using Models.Models.Request;
using Models.Models.Surrender;
using Models.References.Surrender;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "surrenderRequest", "validationModel", "surrenderModel", "cargoModel", "characterInterruptModel" })]
	public class PredictSurrenderSystem : System<ValueTuple<int, RequestModel<SurrenderInputDescription>, CharacterValidationModel, SurrenderModel, CharacterCargoModel, CharacterInterruptModel>>
	{
		private readonly IDropCargoModel _dropCargoModel;

		public PredictSurrenderSystem(IDropCargoModel dropCargoModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
