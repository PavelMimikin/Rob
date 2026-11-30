using Core.Updater;
using Models.Models.DetentionPoints;
using Models.References.DetentionPoints;

namespace Game.Battle.Fines
{
	public class FinesProgressUpdater : IUpdater
	{
		private readonly FinesView _finesView;

		private readonly DetentionPointsConfig _detentionPointsConfig;

		private readonly DetentionPointsModel _detentionPointsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private int _amount;

		public FinesProgressUpdater(FinesView finesView, DetentionPointsConfig detentionPointsConfig, DetentionPointsModel detentionPointsModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
