using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.EntityGrid;
using Models.Models.PositionModel;
using Models.RegularGrid;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "positionModel", "battleCharacterStateModel", "entityGridModel" })]
	public class CharacterGridSystem : System<ValueTuple<int, IPositionModel, IBattleCharacterStateModel, EntityGridModel>>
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
}
