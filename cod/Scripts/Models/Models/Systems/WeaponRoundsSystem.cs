using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.WeaponMagazine;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "shotEvent", "weaponMagazine" })]
	public class WeaponRoundsSystem : System<ValueTuple<IEventModel, WeaponMagazineModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public WeaponRoundsSystem()
			: base(0)
		{
		}
	}
}
