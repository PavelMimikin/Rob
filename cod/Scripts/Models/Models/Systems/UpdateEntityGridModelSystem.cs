using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EntityGrid;
using Models.Models.PositionModel;
using Models.Models.WorldTickData;
using Models.RegularGrid;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "positionModel", "entityGridModel" })]
	public class UpdateEntityGridModelSystem : System<ValueTuple<IPositionModel, EntityGridModel>>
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
}
