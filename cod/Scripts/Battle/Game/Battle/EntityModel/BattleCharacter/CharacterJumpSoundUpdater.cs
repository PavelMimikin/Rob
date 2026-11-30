using AK.Wwise;
using Models.Models.PrimitiveModel;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterJumpSoundUpdater : LODUpdater
	{
		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private readonly Event _soundEvent;

		private readonly GameObject _objectEventView;

		private CharacterControllerStateDescription _oldState;

		public CharacterJumpSoundUpdater(IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, GameObject objectEventView, Event soundEvent)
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
