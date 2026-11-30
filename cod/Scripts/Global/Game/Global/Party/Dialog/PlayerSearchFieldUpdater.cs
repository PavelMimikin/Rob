using Core.Updater;
using Game.Common;
using Game.Global.Clan.ClanSettings;
using Game.Global.Localization;
using UI;

namespace Game.Global.Party.Dialog
{
	public class PlayerSearchFieldUpdater : IUpdater
	{
		private readonly int _minPublicIdLength;

		private readonly int _maxPublicIdLength;

		private readonly PartyManagerDialogView _dialogView;

		private readonly PartyModel _partyModel;

		private readonly PartyManagerDialogModel _partyManagerDialogModel;

		private readonly FieldValidationLocalization _fieldValidationLocalization;

		private readonly PartyLocalization _partyLocalization;

		private readonly Text<int> _nameLengthValidation;

		private bool _wasFocusedOnce;

		public PlayerSearchFieldUpdater(PartyManagerDialogView dialogView, PartyModel partyModel, PartyManagerDialogModel partyManagerDialogModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private bool IsNameValid(string name, out IText errorMessage)
		{
			errorMessage = null;
			return false;
		}

		private InputFieldWithErrorView.InputFieldState GetState(bool isValid, IText nameValidText, out IText tip)
		{
			tip = null;
			return InputFieldWithErrorView.InputFieldState.Default;
		}
	}
}
