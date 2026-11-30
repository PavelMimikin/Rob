using System;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	[Serializable]
	public class StateButtonInfo : StateBehaviourInfoBase<Button>
	{
		[SerializeField]
		private bool _interactable;

		public bool Interactable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public override void Apply(Button target)
		{
		}

		public override void Take(Button target)
		{
		}
	}
}
