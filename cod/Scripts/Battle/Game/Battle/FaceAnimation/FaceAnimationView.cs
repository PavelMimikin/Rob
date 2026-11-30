using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.FaceAnimation
{
	public class FaceAnimationView : MonoBehaviour, ISerializationCallbackReceiver
	{
		private const float _maxBlendShapeWeight = 100f;

		[SerializeField]
		private List<SkinnedMeshRenderer> _blendShapeRenderers;

		[SerializeField]
		private List<string> _blendShapes;

		[SerializeField]
		private float _inBlendDuration;

		[SerializeField]
		private float _outBlendDuration;

		[Space]
		[SerializeField]
		private List<string> _blinkBlendShapes;

		[SerializeField]
		private AnimationCurve _blinkCurve;

		[SerializeField]
		[HideInInspector]
		private Vector2 _blinkDelayRange;

		[Space]
		[SerializeField]
		private FaceIdleAnimation _idleAnimation;

		private Dictionary<string, int> _blendShapeNameToIndexes;

		private float[] _startBlendShapeWeights;

		private float[] _currentBlendShapeWeights;

		private float[] _idleBlendShapeWeights;

		private float _blinkCurveDuration;

		private FaceAnimationViewDescription _faceAnimation;

		private bool _isPlaying;

		private float _time;

		private float _blend;

		private float _blendDuration;

		private float _blinkTime;

		public void Play(FaceAnimationViewDescription faceAnimation)
		{
		}

		public void Stop()
		{
		}

		private void Update()
		{
		}

		private void BlendToIdle()
		{
		}

		private void SetIdle()
		{
		}

		private bool IsVisible()
		{
			return false;
		}

		private void BlendToAnimation()
		{
		}

		private void ScheduleBlink()
		{
		}

		private void StartBlink()
		{
		}

		private float EvaluateBlink()
		{
			return 0f;
		}

		private void Blink()
		{
		}

		private void SetBlendShapeWeights()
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
