using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.DropCargoModel;
using Models.Models.Request;
using Models.Models.Surrender;
using Models.References.Surrender;

namespace Models.Systems;

public class PredictSurrenderSystem : System<(int id, RequestModel<SurrenderInputDescription> surrenderRequest, CharacterValidationModel validationModel, SurrenderModel surrenderModel, CharacterCargoModel cargoModel, CharacterInterruptModel characterInterruptModel)>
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
