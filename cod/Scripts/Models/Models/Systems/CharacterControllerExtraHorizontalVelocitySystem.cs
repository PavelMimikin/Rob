using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "airControlAcceleration", "airControlMaxVelocity", "battleCharacterDamageZone" })]
	public class CharacterControllerExtraHorizontalVelocitySystem : System<ValueTuple<CharacterControllerModel, float, float, BattleCharacterDamageZoneModel>>
	{
		private const float _eps = 1E-08f;

		private readonly float _tickDeltaTime;

		public CharacterControllerExtraHorizontalVelocitySystem(float tickDeltaTime)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void UpdateDisabledMovementHorizontalVelocity(CharacterControllerModel character)
		{
		}

		private void UpdateGroundMovementHorizontalVelocity(CharacterControllerModel character)
		{
		}

		private void UpdateSwimmingMovementHorizontalVelocity(CharacterControllerModel character)
		{
		}

		private void UpdateAirMovementHorizontalVelocity(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity)
		{
		}

		private void UpdateBunnyHopMovementHorizontalVelocity(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity)
		{
		}

		private void RecalculateAirControlVelocity(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity, float oldAirControlVelocityX, float oldAirControlVelocityZ, out float airControlVelocityX, out float airControlIntegratedVelocityX, out float airControlVelocityZ, out float airControlIntegratedVelocityZ)
		{
			airControlVelocityX = default(float);
			airControlIntegratedVelocityX = default(float);
			airControlVelocityZ = default(float);
			airControlIntegratedVelocityZ = default(float);
		}

		private void SetAirControlVelocity(CharacterControllerModel character, float airControlVelocityX, float airControlIntegratedVelocityX, float airControlVelocityZ, float airControlIntegratedVelocityZ)
		{
		}
	}
}
