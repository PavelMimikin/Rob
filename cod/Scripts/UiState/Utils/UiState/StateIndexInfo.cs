using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateIndexInfo : StateInfo<StateElementBase>
	{
		[SerializeField]
		private int _state;

		public int State
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override void Apply(StateElementBase target)
		{
		}

		public override void Take(StateElementBase target)
		{
		}
	}
}
