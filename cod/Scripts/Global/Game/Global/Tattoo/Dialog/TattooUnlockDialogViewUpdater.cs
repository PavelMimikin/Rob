using Core;
using Core.Updater;
using Game.Global.ImprisonmentYears;
using Game.Global.Prison;
using Game.Global.Tattoo.Dialog.Elements;
using Models.References.Tattoo;
using UI;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockDialogViewUpdater : IUpdater
	{
		private readonly TattooUnlockDialogModel _dialogModel;

		private readonly TattooUnlockAnimationSubdialogView _animationDialogView;

		private readonly TattooViewDescriptions _viewDescriptions;

		private readonly TattooUnlockInfoViewDescriptions _tattooUnlockInfoViewDescriptions;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly Text<int> _disableNextRewardLocalized;

		private readonly Text<int> _availableNextRewardLocalized;

		private TattooDescription _tattooDescription;

		private int _currentGradeImprisonmentIndex;

		private int _nextGradeImprisonmentIndex;

		private int _gradeImprisonmentYear;

		private bool _isRewardAvailable;

		public TattooUnlockDialogViewUpdater(TattooUnlockDialogModel dialogModel, TattooUnlockDialogView dialogView, TattooViewDescriptions viewDescriptions, TattooUnlockInfoViewDescriptions tattooUnlockInfoViewDescriptions, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateButtonPointers()
		{
		}

		private void UpdateButtons()
		{
		}

		private void UpdateDialogData()
		{
		}
	}
}
