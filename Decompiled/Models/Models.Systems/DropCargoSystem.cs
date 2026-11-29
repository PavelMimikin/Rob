using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.DropCargoModel;
using Models.Models.EventModel;
using Models.Models.TransformModel;

namespace Models.Systems;

public class DropCargoSystem : System<(IEventModel dropCargoEvent, CharacterCargoModel cargoModel, ITransformModel transformModel, CharacterControllerModel characterControllerModel)>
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
