using Core.Updater;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;
using Utils.TweenAnimation;

namespace Game.Battle.Entities.Car.Updaters
{
	public class CarSpoilerViewUpdate : IUpdater
	{
		private readonly TweenAnimation _tween;

		private readonly CarViewDescriptions _carViewDescriptions;

		private bool _wasSpoilerActive;

		private readonly CarEntityModel _carEntityModel;

		public CarSpoilerViewUpdate(CarEntityModel carEntityModel, TweenAnimation tween, CarViewDescriptions carViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private float GetCarSpeed()
		{
			return 0f;
		}
	}
}
