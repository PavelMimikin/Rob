using System;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	[Serializable]
	public class LocationDefenseBlockEntityView
	{
		[field: SerializeField]
		public int EntityId { get; private set; }

		[field: SerializeField]
		public LocationDefenseBlockView DefenseBlockView { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		public LocationDefenseBlockEntityView(int entityId, LocationDefenseBlockView view, TargetObjectView targetObjectView)
		{
		}
	}
}
