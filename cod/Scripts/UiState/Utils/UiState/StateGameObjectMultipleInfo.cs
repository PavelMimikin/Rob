using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateGameObjectMultipleInfo : StateInfo<GameObjectMultiple>
	{
		[SerializeField]
		private bool _isActive;

		[SerializeField]
		[HideInInspector]
		private StateGameObjectMultiple _state;

		public override void Apply(GameObjectMultiple target)
		{
		}

		public override void Take(GameObjectMultiple target)
		{
		}
	}
}
