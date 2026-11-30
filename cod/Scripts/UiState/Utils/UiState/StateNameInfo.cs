using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateNameInfo : StateInfo<StateElementBase>
	{
		[SerializeField]
		private string _stateName;

		public string StateName
		{
			get
			{
				return null;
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
