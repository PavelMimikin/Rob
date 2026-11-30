using System;
using AK.Wwise;
using Game.Battle.Entities.KinematicObjectsController.Views;

namespace Game.Battle.Entities.KinematicObjectsController.Models
{
	[Serializable]
	public struct KinematicObjectsControllerKinematicObjectData
	{
		public KinematicObjectView View;

		public Event TransitionSound;

		public Event EndMovingToPoint1Event;

		public Event EndMovingToPoint2Event;
	}
}
