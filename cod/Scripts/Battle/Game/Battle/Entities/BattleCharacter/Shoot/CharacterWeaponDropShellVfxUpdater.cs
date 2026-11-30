using System.Collections.Generic;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.ParticleUtility;
using Models.Models.BattleCharacter;
using Models.Models.PublicId;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class CharacterWeaponDropShellVfxUpdater : LODUpdater
	{
		private readonly long _publicId;

		private readonly CharacterClientModel _characterClientModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly BattleCharacterModel _characterModel;

		private readonly PublicIdModel _globalPublicIdModel;

		private readonly ParticleSpawnerLate _particleSpawnerLate;

		private readonly Queue<float> _vfxSpawnTimes;

		private float _lastVfxSpawnTime;

		public CharacterWeaponDropShellVfxUpdater(long publicId, CharacterClientModel characterClientModel, SelectedWeaponModel selectedWeaponModel, BattleCharacterModel characterModel, PublicIdModel globalGlobalPublicIdModel, ParticleSpawnerLate particleSpawnerLate)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void EnqueueParticles()
		{
		}

		private bool IsFirstPersonOpticsActive()
		{
			return false;
		}

		private void EmitDelayedVfx()
		{
		}
	}
}
