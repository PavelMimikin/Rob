using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.Models.WeaponSpreadArgs;

namespace Models.Systems;

public class WeaponSpreadSystem : System<(IEventModel shotEvent, WeaponSpreadArgsModel weaponSpreadStateModel, IPrimitiveModel<float> spreadModel, IWeaponModel weaponModel)>
{
	private const float _eps = 1E-05f;

	protected override void Tick(ITick tick)
	{
	}

	private float Clamp(float value, float min, float max)
	{
		return 0f;
	}

	public WeaponSpreadSystem()
		: base(0)
	{
	}
}
