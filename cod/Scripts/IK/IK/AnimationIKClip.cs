using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "AnimationIKClip", menuName = "ScriptableObjects/IK/Animation")]
	public class AnimationIKClip : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<AnimationProperty> _animationProperties;

		[field: SerializeField]
		public float Duration { get; private set; }

		[field: SerializeField]
		public float BlendDuration { get; private set; }

		[field: SerializeField]
		public bool IsLooped { get; private set; }

		public List<AnimationProperty> Properties
		{
			get
			{
				return null;
			}
		}

		public float DurationDiv { get; private set; }

		public float BlendDurationDiv { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
