using Core;
using Core.Updater;
using Game.Shared.Models;
using SharedType;
using UnityEngine;

namespace Game.Battle.Sounds
{
	public class BattleUiSoundUpdater : IUpdater
	{
		private readonly BattleUISoundsViewDescription _soundsDescription;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly GameObject _uiEventObject;

		public BattleUiSoundUpdater(BattleUISoundsViewDescription soundsDescription, BattleUISoundModel uiSoundModel, GameObject uiEventObject, IRegisterDisposable registerDisposable)
		{
		}

		private void PlaySound(BattleUISoundType uiSoundType)
		{
		}

		public void Update()
		{
		}

		private void Init()
		{
		}
	}
}
