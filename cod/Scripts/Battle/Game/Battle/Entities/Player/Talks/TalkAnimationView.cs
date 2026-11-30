using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks
{
	public class TalkAnimationView : MonoBehaviour
	{
		private static readonly int _talk;

		private static readonly int _talkIndex;

		private static readonly int[] _talkSpeeds;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private AnimationClip[] _clipsForOverride;

		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> _overrides;

		private AnimatorOverrideController _controller;

		private int _togglingIndex;

		public void Play(AnimationClip clip, float bodySpeed = 1f)
		{
		}

		public void Stop()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
