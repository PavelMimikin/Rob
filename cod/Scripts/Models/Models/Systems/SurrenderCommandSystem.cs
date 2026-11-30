using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.PrimitiveModel;
using Models.Models.SurrenderCommand;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "eventModel", "surrenderCommandModel", "copCryBuffEndTs" })]
	public class SurrenderCommandSystem : System<ValueTuple<IEventModel, SurrenderCommandModel, IPrimitiveModel<long>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public SurrenderCommandSystem()
			: base(0)
		{
		}
	}
}
