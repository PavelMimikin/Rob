using Core.Updater;
using Framework.Core.Now;
using UI;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerArmorBarUpdater : IUpdater
	{
		private readonly INow _now;

		private readonly SegmentedHealthBarView _healthBarView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private int _oldArmorSegments;

		private int _oldArmorAmount;

		private bool _isInited;

		public PlayerArmorBarUpdater(INow now, SegmentedHealthBarView healthBarView, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
