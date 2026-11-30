using System.Collections.Generic;
using Game.Battle.Markers;
using Game.Targets;
using Models.References;
using UnityEngine;

namespace Game.Battle
{
	public class PingMarkerCollidersModel
	{
		private readonly Dictionary<Collider, PingMarkerInfo> _dict;

		public void Add(ITargetObject targetObject, PingMarkTypeDescription type)
		{
		}

		public void Add(Collider collider, PingMarkerInfo info)
		{
		}

		public void Add(Collider collider, PingMarkTypeDescription type)
		{
		}

		public void Remove(ITargetObject targetObject)
		{
		}

		public void Remove(Collider collider)
		{
		}

		public bool TryGet(Collider collider, out PingMarkerInfo result)
		{
			result = default(PingMarkerInfo);
			return false;
		}
	}
}
