using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.LastLookDirection;
using Models.Models.LookDirectionInput;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "lookDirectionInput", "lastLookDirectionModel" })]
	public class ClearLookDirectionInputSystem : System<ValueTuple<LookDirectionInputModel, LastLookDirectionModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public ClearLookDirectionInputSystem()
			: base(0)
		{
		}
	}
}
