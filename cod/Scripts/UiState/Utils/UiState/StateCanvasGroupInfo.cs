using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateCanvasGroupInfo : StateInfo<CanvasGroup>
	{
		[SerializeField]
		private float _alpha;

		[SerializeField]
		private bool _interactable;

		[SerializeField]
		private bool _blocksRaycasts;

		[SerializeField]
		private bool _ignoreParentGroups;

		public override void Apply(CanvasGroup target)
		{
		}

		public override void Take(CanvasGroup target)
		{
		}
	}
}
