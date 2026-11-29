using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.CharacterInterrupt;
using Models.Models.DropCargoModel;
using Models.Models.EventModel;
using Models.Models.TransformModel;
using Models.Models.WorldInterruptModel;

namespace Models.Systems;

public class BattleCharacterInterruptionsByCharacterControllerSystem : System<(CharacterControllerModel character, IEventModel swimmingStartEvent, IEventModel enteredDeepWaterEvent, CharacterInterruptModel interrupt, CharacterCargoModel characterCargo, ITransformModel transform)>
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
