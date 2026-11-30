using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Health;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using Models.Models.RestoreHealth;
using Models.References.Battle;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "health", "knockoutModel", "restoreHealth", "role" })]
	public class HealthAutoRestoreSystem : System<ValueTuple<HealthModel, KnockoutModel, RestoreHealthModel, IPrimitiveModel<PlayerRoleDescription>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public HealthAutoRestoreSystem()
			: base(0)
		{
		}
	}
}
