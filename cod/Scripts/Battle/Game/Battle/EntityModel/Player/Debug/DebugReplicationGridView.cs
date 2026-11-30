using System.Collections.Generic;
using Models.References.Replication;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugReplicationGridView : MonoBehaviour
	{
		[SerializeField]
		private bool _midRangeDynamic;

		[SerializeField]
		private bool _longRangeDynamic;

		[SerializeField]
		private bool _shortRangeStatic;

		[SerializeField]
		private bool _longRangeStatic;

		private readonly Dictionary<ReplicationGridLayer, bool> _layers;

		private void Update()
		{
		}

		public bool IsActive(ReplicationGridLayer replicationGridLayer)
		{
			return false;
		}
	}
}
