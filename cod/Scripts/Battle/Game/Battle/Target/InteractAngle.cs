using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Target
{
	[Serializable]
	public struct InteractAngle : ISerializationCallbackReceiver
	{
		[SerializeField]
		[Range(0f, 180f)]
		private float _angle;

		public float Value
		{
			get
			{
				return 0f;
			}
		}

		public float Cos
		{
			[IsReadOnly]
			get;
			private set; }

		public InteractAngle(float angle)
		{
			_angle = 0f;
			Cos = 0f;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
