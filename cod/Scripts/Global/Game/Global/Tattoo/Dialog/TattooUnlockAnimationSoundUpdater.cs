using Core;
using Core.Updater;
using Game.Common;
using Game.Global.SoundEmit;
using Models.Models.BattleCharacter;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockAnimationSoundUpdater : IUpdater
	{
		private readonly TattooUnlockDialogModel _dialogModel;

		private readonly TattooGradeInfoViewDescription _tattooGradeViewDescription;

		private readonly SoundEmitterView _soundEmitterView;

		private TattooUnlockDialogModel.TattooUnlockDialogState _dialogState;

		public TattooUnlockAnimationSoundUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, TattooUnlockSceneView tattooUnlockSceneView, BattleCharacterModel playerServerModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void StopSound()
		{
		}
	}
}
