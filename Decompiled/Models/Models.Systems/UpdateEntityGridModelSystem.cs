using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EntityGrid;
using Models.Models.PositionModel;
using Models.Models.WorldTickData;
using Models.RegularGrid;

namespace Models.Systems;

public class UpdateEntityGridModelSystem : System<(IPositionModel positionModel, EntityGridModel entityGridModel)>
{
	private readonly IRegularGrid _grid;

	private readonly WorldTickData _worldTickData;

	public UpdateEntityGridModelSystem(IRegularGrid grid, WorldTickData worldTickData)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
