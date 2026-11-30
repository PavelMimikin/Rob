using Models.Models.PlotBuildingKinematicEntities;

namespace Models.Models.TriggerContext
{
	public class PlotTriggerContext : ITriggerContext
	{
		private readonly PlotBuildingKinematicEntitiesModel _plotBuildingKinematicEntitiesModel;

		public PlotTriggerContext(PlotBuildingKinematicEntitiesModel plotBuildingKinematicEntitiesModel)
		{
		}

		public int GetKinematicObjectsController(int index)
		{
			return 0;
		}
	}
}
