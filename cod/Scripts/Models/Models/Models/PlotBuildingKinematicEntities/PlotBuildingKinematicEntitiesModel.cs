using System.Collections.Generic;
using Models.References.Trigger;

namespace Models.Models.PlotBuildingKinematicEntities
{
	public class PlotBuildingKinematicEntitiesModel
	{
		private readonly List<int> _kinematicObjectsControllers;

		private readonly List<LocationTriggerDescription> _triggers;

		public IEnumerable<LocationTriggerDescription> Triggers
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<int> KinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public void AddTrigger(LocationTriggerDescription trigger)
		{
		}

		public void AddKinematicObjectsController(int id)
		{
		}

		public int GetKinematicObjectsController(int index)
		{
			return 0;
		}

		public void Clear()
		{
		}
	}
}
