using System.Collections.Generic;
using UnityEngine;
using Utils.Constraints.Data;

namespace Utils.Constraints.Components
{
	public class ConstraintIslandComponent : MonoBehaviour, ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		public Transform Parent;

		[HideInInspector]
		[SerializeField]
		public List<ConstraintComponent> Constraints;

		[HideInInspector]
		[SerializeField]
		public List<ConstraintHierarchyNodeComponentData> HierarchyNodes;

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public void SaveCurrentStateToCache()
		{
		}
	}
}
