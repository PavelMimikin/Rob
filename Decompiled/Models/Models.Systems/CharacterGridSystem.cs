using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.EntityGrid;
using Models.Models.PositionModel;
using Models.RegularGrid;

namespace Models.Systems;

public class CharacterGridSystem : System<(int id, IPositionModel positionModel, IBattleCharacterStateModel battleCharacterStateModel, EntityGridModel entityGridModel)>
{
	private readonly IRegularGrid _grid;

	public CharacterGridSystem(IRegularGrid grid)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}
}
