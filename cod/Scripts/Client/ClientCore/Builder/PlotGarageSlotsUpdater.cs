using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.Utils;
using Models.Models.Plot;
using Models.Models.WorldEntities;

namespace ClientCore.Builder
{
	public class PlotGarageSlotsUpdater : IClientUpdater
	{
		private readonly IDataModel _dataModel;

		private readonly List<IClientUpdater> _updater;

		private long _dataTickIndex;

		public PlotGarageSlotsUpdater(PlotModel plotModel, WorldEntitiesModel worldEntitiesModel, IDataModel dataModel)
		{
		}

		public void Update()
		{
		}
	}
}
