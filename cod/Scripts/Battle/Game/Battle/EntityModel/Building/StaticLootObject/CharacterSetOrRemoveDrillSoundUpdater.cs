using Core;
using Game.Battle.Entities.SafeDoor;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.EntityModel.Building.StaticLootObject
{
	public class CharacterSetOrRemoveDrillSoundUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly SafeDoorViewDescription _safeDoorViewDescription;

		private readonly GameObject _soundEmitter;

		private bool _isSetInProcess;

		private bool _isRemoveInProcess;

		public CharacterSetOrRemoveDrillSoundUpdater(BattleCharacterModel serverModel, SafeDoorViewDescription safeDoorViewDescription, GameObject soundEmitter, IRegisterDisposable registerDisposable)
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
	}
}
