using Core.Updater;
using Game.Battle.Entities.RefillAmmo;
using Models.Models.InteractableObjectOpened;

namespace Game.Battle.Entities.Building.RefillAmmo
{
	public class RefillEquipBoxAnimationUpdater : IStoppedUpdater
	{
		private readonly InteractableObjectOpenedModel _interactableObjectOpenedModel;

		private readonly RefillAmmoView _refillAmmoView;

		public RefillEquipBoxAnimationUpdater(InteractableObjectOpenedModel interactableObjectOpenedModel, RefillAmmoView refillAmmoView)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
