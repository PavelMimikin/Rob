using UnityEngine;

namespace Utils.UiState
{
	public abstract class StateBehaviourInfoBase<TBehaviour> : StateInfo<TBehaviour> where TBehaviour : Behaviour
	{
		[SerializeField]
		private bool _enable;

		public bool Enable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override void Apply(TBehaviour target)
		{
		}

		public override void Take(TBehaviour target)
		{
		}
	}
}
