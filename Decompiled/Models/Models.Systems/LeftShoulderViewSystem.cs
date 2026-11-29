using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PrimitiveModel;
using Models.Models.Request;
using Models.References.Input;

namespace Models.Systems;

public class LeftShoulderViewSystem : System<(RequestModel<LeftShoulderViewInputDescription> leftShoulderViewRequest, IPrimitiveModel<bool> isLeftShoulderView)>
{
	protected override void Tick(ITick tick)
	{
	}

	public LeftShoulderViewSystem()
		: base(0)
	{
	}
}
