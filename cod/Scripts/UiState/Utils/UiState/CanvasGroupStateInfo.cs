using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class CanvasGroupStateInfo : StateInfo<CanvasGroup>
	{
		[SerializeField]
		private float _alpha;

		public float Alpha
		{
			get
			{
				return 0f;
			}
		}

		public override void Apply(CanvasGroup target)
		{
		}

		public override void Take(CanvasGroup target)
		{
		}
	}
}
