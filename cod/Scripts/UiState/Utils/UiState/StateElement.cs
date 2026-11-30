using UnityEngine;

namespace Utils.UiState
{
	public abstract class StateElement<TTarget, TStateInfo> : StateElementBase<TStateInfo> where TTarget : Object where TStateInfo : StateInfo<TTarget>, new()
	{
		[SerializeField]
		private TTarget _target;

		private bool _wasApplied;

		public TTarget Target
		{
			get
			{
				return default(TTarget);
			}
			set
			{
			}
		}

		public override int State
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override void ApplyStateToTarget(int index)
		{
		}

		public override void ApplyStateToTarget(string stateName)
		{
		}

		public void ApplyStateToTarget(string stateName, TTarget target)
		{
		}

		public override void TakeTargetToState(int index)
		{
		}

		public override void TakeTargetToState(string stateName)
		{
		}

		public void TakeTargetToState(string stateName, TTarget target)
		{
		}
	}
}
