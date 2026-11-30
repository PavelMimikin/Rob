using System;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace UI
{
	public class RadioGroupView : MonoBehaviour
	{
		[Serializable]
		public class Toggle
		{
			[field: SerializeField]
			public ToggleStateView View { get; private set; }

			[field: SerializeField]
			public LocalizeStringEvent Label { get; private set; }
		}

		[field: SerializeField]
		public Toggle[] Toggles { get; private set; }
	}
}
