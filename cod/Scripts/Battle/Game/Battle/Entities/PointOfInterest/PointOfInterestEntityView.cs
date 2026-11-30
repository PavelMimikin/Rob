using System;
using Game.Battle.EntityModel.PointOfInterest;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.PointOfInterest
{
	[Serializable]
	public class PointOfInterestEntityView
	{
		[field: SerializeField]
		public int EntityId { get; private set; }

		[field: SerializeField]
		public PointOfInterestView PointOfInterestView { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		public PointOfInterestEntityView(int entityId, PointOfInterestView view, TargetObjectView targetObjectView)
		{
		}
	}
}
