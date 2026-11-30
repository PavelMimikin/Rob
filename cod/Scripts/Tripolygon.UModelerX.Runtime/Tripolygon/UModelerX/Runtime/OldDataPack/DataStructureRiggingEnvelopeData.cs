using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public struct DataStructureRiggingEnvelopeData
	{
		[SerializeField]
		public bool IsEnable;

		[SerializeField]
		public Vector3 startPosition;

		[SerializeField]
		public Vector3 endPosition;

		[SerializeField]
		public float startRadius;

		[SerializeField]
		public float endRadius;

		[SerializeField]
		public float startInnerRadius;

		[SerializeField]
		public float endInnerRadius;
	}
}
