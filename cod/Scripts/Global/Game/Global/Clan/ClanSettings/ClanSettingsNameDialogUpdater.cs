using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using UI;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsNameDialogUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly InputFieldWithErrorView _inputFieldWithErrorView;

		private readonly ClanLocalization _clanLocalization;

		private readonly FieldValidationLocalization _fieldValidationLocalization;

		private readonly ClanModel _clanModel;

		private bool _wasFocusedOnce;

		public ClanSettingsNameDialogUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, InputFieldWithErrorView inputFieldWithErrorView, InputFieldWithLimitCounterView inputFieldWithLimitCounterView, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private string UpdateName()
		{
			return null;
		}

		private bool IsNameValid(string name, out IText errorMessage)
		{
			errorMessage = null;
			return false;
		}

		private InputFieldWithErrorView.InputFieldState GetState(bool isNameValid, IText nameValidText, out IText tip)
		{
			tip = null;
			return InputFieldWithErrorView.InputFieldState.Default;
		}
	}
}
