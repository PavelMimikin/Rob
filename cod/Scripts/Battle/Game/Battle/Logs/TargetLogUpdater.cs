using Core.Updater;
using Game.Battle.Inputs;
using Game.Battle.Target;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Logs
{
	public class TargetLogUpdater : IUpdater
	{
		private const string _sentryTargetKey = "game.battle.interaction.target";

		private const string _sentryProviderKey = "game.battle.interaction.provider";

		private const string _sentryTimeKey = "game.battle.interaction.time";

		private readonly InputModel _useInputModel;

		private readonly InputModel _inVehicleUseInputModel;

		private readonly TargetSubsystemFilters _targetSubsystems;

		private bool _hasInput;

		public TargetLogUpdater(InputModel useInputModel, InputModel inVehicleUseInputModel, TargetSubsystemFilters targetSubsystems)
		{
		}

		public void Update()
		{
		}

		private string GetTargetName(TargetName targetName)
		{
			return null;
		}

		private string GetLocalizationKey(LocalizedString localizedString)
		{
			return null;
		}

		private void SetSentryData(string target, string provider, string time)
		{
		}
	}
}
