using Core.Updater;

namespace Game.Battle.Player
{
	public class SqrDistanceUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		public SqrDistanceUpdater(BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private float SqrDistance(float x1, float y1, float z1, float x2, float y2, float z2)
		{
			return 0f;
		}
	}
}
