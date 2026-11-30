using Core.Updater;
using Game.Battle.Entities.Helicopter.Views;
using Game.Battle.EntityModel.Helicopter.Models;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterBladeBlurUpdater : IUpdater
	{
		private readonly HelicopterEngineClientModel _helicopterEngineClientModel;

		private readonly HelicopterBladeBlurView _helicopterBladeBlurView;

		private float _normalizedSpeed;

		private bool _isBladeRenderersActive;

		private bool _isBlurRenderersActive;

		public HelicopterBladeBlurUpdater(HelicopterEngineClientModel helicopterEngineClientModel, HelicopterBladeBlurView helicopterBladeBlurView)
		{
		}

		public void Update()
		{
		}
	}
}
