using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PrimitiveModel;
using Models.Models.Request;
using Models.References.Input;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "leftShoulderViewRequest", "isLeftShoulderView" })]
	public class LeftShoulderViewSystem : System<ValueTuple<RequestModel<LeftShoulderViewInputDescription>, IPrimitiveModel<bool>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public LeftShoulderViewSystem()
			: base(0)
		{
		}
	}
}
