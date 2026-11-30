using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.EventModel;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.Models.WeaponSpreadArgs;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "shotEvent", "weaponSpreadStateModel", "spreadModel", "weaponModel" })]
	public class WeaponSpreadSystem : System<ValueTuple<IEventModel, WeaponSpreadArgsModel, IPrimitiveModel<float>, IWeaponModel>>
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
}
