using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public class TransformReference : ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _transformName;

		public int? TransformHash { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
