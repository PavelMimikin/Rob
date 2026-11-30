using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using UI;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsTagDialogUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly InputFieldWithErrorView _inputField;

		private readonly ClanLocalization _clanLocalization;

		private readonly FieldValidationLocalization _fieldValidationLocalization;

		private readonly ClanModel _clanModel;

		private readonly Text<int> _clanTagLengthValidationTip;

		private bool _wasFocusedOnce;

		public ClanSettingsTagDialogUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, InputFieldWithErrorView inputField, InputFieldWithLimitCounterView inputFieldWithLimitCounterView, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private InputFieldWithErrorView.InputFieldState GetState(bool isTagValid, IText tagValidText, out IText tip)
		{
			tip = null;
			return InputFieldWithErrorView.InputFieldState.Default;
		}

		private string UpdateTag()
		{
			return null;
		}

		private bool IsTagValid(string name, out IText errorMessage)
		{
			errorMessage = null;
			return false;
		}
	}
}
