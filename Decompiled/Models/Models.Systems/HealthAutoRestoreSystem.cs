using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Health;
using Models.Models.Knockout;
using Models.Models.PrimitiveModel;
using Models.Models.RestoreHealth;
using Models.References.Battle;

namespace Models.Systems;

public class HealthAutoRestoreSystem : System<(HealthModel health, KnockoutModel knockoutModel, RestoreHealthModel restoreHealth, IPrimitiveModel<PlayerRoleDescription> role)>
{
	protected override void Tick(ITick tick)
	{
	}

	public HealthAutoRestoreSystem()
		: base(0)
	{
	}
}
