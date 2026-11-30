using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Aiming;
using Models.Models.CharacterController;
using Models.Models.CharacterVelocity;
using Models.Models.Crouch;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.Models.WeaponSpreadArgs;
using Models.References.Character;
using Models.References.Weapon;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "weapon", "weaponSpreadStateModel", "spreadModel", "characterController", "aiming", "crouchModel", "velocity", "description", null })]
	public class WeaponSpreadArgsSystem : System<ValueTuple<IWeaponModel, WeaponSpreadArgsModel, IPrimitiveModel<float>, CharacterControllerModel, AimingModel, CrouchModel, CharacterVelocityModel, ValueTuple<BattleCharacterConfig>>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private WeaponStateSpread GetStateSpread(WeaponSpread weaponSpread, CharacterControllerModel characterController, CrouchModel crouchModel, CharacterVelocityModel velocity, BattleCharacterConfig config, AimingModel aiming)
		{
			return null;
		}

		private float Clamp(float value, float min, float max)
		{
			return 0f;
		}

		public WeaponSpreadArgsSystem()
			: base(0)
		{
		}
	}
}
