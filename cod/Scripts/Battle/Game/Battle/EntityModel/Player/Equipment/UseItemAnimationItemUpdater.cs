using Core;
using Core.Updater;
using Models.Models.ItemActionProcess;
using Utils.TweenAnimation;

namespace Game.Battle.EntityModel.Player.Equipment
{
	public class UseItemAnimationItemUpdater : IUpdater
	{
		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly TweenAnimation _tweenAnimation;

		private int _minSoundEvent;

		private bool _isInCast;

		public UseItemAnimationItemUpdater(ItemActionProcessModel itemActionProcessModel, IRegisterDisposable registerDisposable, TweenAnimation tweenAnimation)
		{
		}

		public void Update()
		{
		}

		private void Stop()
		{
		}
	}
}
