using System;
using System.Numerics;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Request;
using Models.References.Grenade;

namespace Models.Systems
{
	public class PredictThrowGrenadeSystem : System<RequestModel<ValueTuple<GrenadeDescription, Vector3, Vector3>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public PredictThrowGrenadeSystem()
			: base(0)
		{
		}
	}
}
