using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;

namespace Game.Global.SkinCenter.UI.ViewUpdaters
{
	public class SkinCenterRequirementViewUpdater : IUpdater
	{
		private readonly SkinCenterConfirmModel _confirmModel;

		private readonly SkinCenterDialogRequirementsView _requirementsView;

		public SkinCenterRequirementViewUpdater(SkinCenterConfirmModel confirmModel, SkinCenterDialogRequirementsView requirementsView)
		{
		}

		public void Update()
		{
		}
	}
}
