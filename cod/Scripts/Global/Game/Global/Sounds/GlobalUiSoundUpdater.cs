using Core;
using Core.Updater;
using Game.Shared.Models;
using SharedType;
using UnityEngine;

namespace Game.Global.Sounds
{
	public class GlobalUiSoundUpdater : IUpdater
	{
		private readonly GlobalUISoundsViewDescription _soundsDescription;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly GameObject _uiEventObject;

		public GlobalUiSoundUpdater(GlobalUISoundsViewDescription soundsDescription, GlobalUISoundModel uiSoundModel, GameObject uiEventObject, IRegisterDisposable registerDisposable)
		{
		}

		private void PlaySound(GlobalUISoundType uiSoundType)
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
