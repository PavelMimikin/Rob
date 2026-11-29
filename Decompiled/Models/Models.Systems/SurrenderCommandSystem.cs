using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.PrimitiveModel;
using Models.Models.SurrenderCommand;

namespace Models.Systems;

public class SurrenderCommandSystem : System<(IEventModel eventModel, SurrenderCommandModel surrenderCommandModel, IPrimitiveModel<long> copCryBuffEndTs)>
{
	protected override void Tick(ITick tick)
	{
	}

	public SurrenderCommandSystem()
		: base(0)
	{
	}
}
