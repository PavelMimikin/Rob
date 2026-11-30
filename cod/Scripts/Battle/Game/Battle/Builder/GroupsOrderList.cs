using System;
using System.Collections.Generic;
using Framework.Core.Collections;
using UnityEngine;

namespace Game.Battle.Builder
{
	[Serializable]
	public class GroupsOrderList : ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<string> _list;

		public ReadOnly.List<string> List { get; private set; }

		public void UpdateGroups(HashSet<string> needGroupsOrder)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
