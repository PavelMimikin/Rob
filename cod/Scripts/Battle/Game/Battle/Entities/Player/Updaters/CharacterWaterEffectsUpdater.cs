using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Soaking;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterWaterEffectsUpdater : IUpdater
	{
		private readonly CharacterWaterZonesModel _characterWaterZonesModel;

		private readonly ParticleSystem _particleSystem;

		private readonly float _defaultEmissionRate;

		private EmissionModule _emissionModule;

		private bool _previousIsCharacterInWater;

		public CharacterWaterEffectsUpdater(CharacterWaterZonesModel characterWaterZonesModel, ParticleSystem waterEffectsParticleSystem)
		{
		}

		public void Update()
		{
		}

		private void UpdateEmission(bool isCharacterInWater)
		{
		}
	}
}
