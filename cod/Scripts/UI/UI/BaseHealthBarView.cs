using UnityEngine;
using Utils.TweenAnimation;

namespace UI
{
	public abstract class BaseHealthBarView : MonoBehaviour
	{
		private enum State
		{
			None = 0,
			Increasing = 1,
			Decreasing = 2
		}

		[SerializeField]
		private float _speed;

		private State _state;

		private float _target;

		protected float _current;

		private const float _epsilon = 0.0001f;

		[field: SerializeField]
		public TweenAnimation BlinkTween { get; private set; }

		public void SetAmountInstantly(float amount)
		{
		}

		public void SetAmount(float amount)
		{
		}

		private void SetIncreaseState()
		{
		}

		private void SetDecreaseState()
		{
		}

		private void Update()
		{
		}

		private void OnEnable()
		{
		}

		protected void ReapplyValue()
		{
		}

		protected abstract void ApplyColor(bool isIncrease);

		protected abstract void SetValue(float current, float target);
	}
}
