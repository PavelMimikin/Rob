using Core.Pool;
using Core.Updater;
using Models.Models.DescriptionModel;
using Models.References.Shelving;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingTitleDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private CargoCollectionDialogView _cargoCollectionDialogView;

		private ShelvingViewDescriptions _shelvingViewDescriptions;

		private DescriptionModel<LocationShelvingDescription> _descriptionModel;

		private LocationShelvingDescription _currentDescription;

		public ShelvingTitleDialogUpdater Init(CargoCollectionDialogView cargoCollectionDialogView, ShelvingViewDescriptions shelvingViewDescriptions, DescriptionModel<LocationShelvingDescription> descriptionModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
