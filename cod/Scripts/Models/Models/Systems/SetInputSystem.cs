using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Input;
using Models.Models.Inputs;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "inputs", "input", "lastInput" })]
	public class SetInputSystem : System<ValueTuple<InputsModel, InputModel, InputModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public SetInputSystem()
			: base(0)
		{
		}
	}
}
