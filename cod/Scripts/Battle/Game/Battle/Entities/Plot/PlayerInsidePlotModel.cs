using Models.Models.Plot;

namespace Game.Battle.Entities.Plot
{
	public class PlayerInsidePlotModel
	{
		public PlotModel Plot;

		public bool IsInsidePlot(out PlotModel plotModel)
		{
			plotModel = null;
			return false;
		}
	}
}
