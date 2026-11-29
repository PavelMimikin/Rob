using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;

namespace Models.Systems;

public class CharacterControllerExtraHorizontalVelocitySystem : System<(CharacterControllerModel character, float airControlAcceleration, float airControlMaxVelocity, BattleCharacterDamageZoneModel battleCharacterDamageZone)>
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
		airControlVelocityX = default;
		airControlIntegratedVelocityX = default;
		airControlVelocityZ = default;
		airControlIntegratedVelocityZ = default;
	}

	private void SetAirControlVelocity(CharacterControllerModel character, float airControlVelocityX, float airControlIntegratedVelocityX, float airControlVelocityZ, float airControlIntegratedVelocityZ)
	{
	}
}
