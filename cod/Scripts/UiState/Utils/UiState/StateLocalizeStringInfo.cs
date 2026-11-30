using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Utils.UiState
{
	[Serializable]
	public class StateLocalizeStringInfo : StateInfo<LocalizeStringEvent>
	{
		[SerializeField]
		private LocalizedString _localizeString;

		public override void Apply(LocalizeStringEvent target)
		{
		}

		public override void Take(LocalizeStringEvent target)
		{
		}
	}
}
