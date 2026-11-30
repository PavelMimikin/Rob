using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "LimbIKPrecision", menuName = "ScriptableObjects/IK/LimbIKPrecision")]
	internal class LimbIKPrecision : ScriptableObject, ISerializationCallbackReceiver
	{
		private readonly Dictionary<VisibleDistance, int> _iterationsByDistance;

		[field: Header("Iterations count per distance")]
		[field: SerializeField]
		[field: Range(0f, 10f)]
		public int None { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 10f)]
		public int Close { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 10f)]
		public int Medium { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 10f)]
		public int Far { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public int GetIterationsCount(VisibleDistance distance)
		{
			return 0;
		}
	}
}
