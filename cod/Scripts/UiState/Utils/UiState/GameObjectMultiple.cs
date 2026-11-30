using System.Collections.Generic;
using UnityEngine;

namespace Utils.UiState
{
	[DisallowMultipleComponent]
	public class GameObjectMultiple : MonoBehaviour
	{
		private readonly HashSet<StateGameObjectMultiple> _summary;

		public void Add(StateGameObjectMultiple state)
		{
		}

		public void Remove(StateGameObjectMultiple state)
		{
		}

		private void UpdateState()
		{
		}
	}
}
