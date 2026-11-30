using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.References.PlotContainers;

namespace Models.Data.Settlement.PlotContainer
{
	public class PlotContainersData : DictionaryData<PlotContainerDescription, PlotContainerData>
	{
		public PlotContainersData(DictionaryData<PlotContainerDescription, DatabasePlotContainerData> databasePlotContainersData)
			: base(0, (IPrimitiveSerializer<PlotContainerDescription>)null, (Func<PlotContainerDescription, PlotContainerData>)null)
		{
		}

		private static PlotContainerData BuildPlotContainerData(PlotContainerDescription plotContainerDescription, DictionaryData<PlotContainerDescription, DatabasePlotContainerData> databasePlotContainersData)
		{
			return null;
		}
	}
}
