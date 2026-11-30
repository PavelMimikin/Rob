using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateGameObjectInfo : StateInfo<GameObject>
	{
		[SerializeField]
		private bool _active;

		public bool Active
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override void Apply(GameObject target)
		{
		}

		public override void Take(GameObject target)
		{
		}
	}
}
