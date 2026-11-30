using Models.Models.KinematicObjectsControllerStateModel;
using Models.Timeline.Data.Entity;

namespace Models.Models.TimelineDataModel
{
	public class KinematicObjectsControllerTimelineDataModel : ITimelineDataModel<KinematicObjectsControllerTimelineData>
	{
		private readonly IKinematicObjectsControllerStateModel _state;

		public KinematicObjectsControllerTimelineDataModel(IKinematicObjectsControllerStateModel state)
		{
		}

		public KinematicObjectsControllerTimelineData Build()
		{
			return default(KinematicObjectsControllerTimelineData);
		}
	}
}
