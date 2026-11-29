using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.EventModel;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Models.Systems;

public class CharacterControllerStateByGroundAndWaterSystem : System<(CharacterControllerModel character, IEventModel groundedEvent, IEventModel swimmingStartEvent, IPrimitiveModel<long> timeFalling)>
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
