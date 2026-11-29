using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.WeaponMagazine;

namespace Models.Systems;

public class WeaponRoundsSystem : System<(IEventModel shotEvent, WeaponMagazineModel weaponMagazine)>
{
	protected override void Tick(ITick tick)
	{
	}

	public WeaponRoundsSystem()
		: base(0)
	{
	}
}
