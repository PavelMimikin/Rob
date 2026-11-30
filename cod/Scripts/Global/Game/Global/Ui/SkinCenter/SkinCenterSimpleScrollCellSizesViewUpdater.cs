using Core.Updater;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.SkinCenter.ViewDescriptions;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterSimpleScrollCellSizesViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterDialogView _view;

		private readonly WeaponBaseViewDescriptions _weaponBaseViewDescriptions;

		private readonly SkinCenterCellSizesViewDescription _cellSizesViewDescription;

		private SkinCenterTab _lastTab;

		public SkinCenterSimpleScrollCellSizesViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterDialogView view, WeaponBaseViewDescriptions weaponBaseViewDescriptions, SkinCenterCellSizesViewDescription cellSizesViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
