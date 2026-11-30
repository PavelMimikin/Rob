using Core.Updater;
using Game.Global.ContextActions;
using UI;

namespace Game.Battle.Map
{
	public class MapSettlementNameReportInteractableUpdater : IUpdater
	{
		private readonly GeneralContextActionRules _contextActionRules;

		private readonly CompositeButtonView _button;

		private bool _isInteractable;

		public MapSettlementNameReportInteractableUpdater(GeneralContextActionRules contextActionRules, CompositeButtonView button)
		{
		}

		public void Update()
		{
		}

		private void SetInteractable(bool isInteractable)
		{
		}
	}
}
