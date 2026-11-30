using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Plot;

namespace Models.Data.Settlement.Doors
{
	public class DatabaseKinematicObjectsControllersData : ReferenceMapData<PlotKinematicObjectsControllerSlotDescription, DatabaseKinematicObjectsControllerData>
	{
		public DatabaseKinematicObjectsControllersData()
			: base((IEnum<PlotKinematicObjectsControllerSlotDescription>)null, (Func<PlotKinematicObjectsControllerSlotDescription, DatabaseKinematicObjectsControllerData>)null)
		{
		}
	}
}
