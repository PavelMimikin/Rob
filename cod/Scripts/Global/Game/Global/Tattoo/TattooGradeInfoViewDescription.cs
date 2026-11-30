using System;
using AK.Wwise;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.Tattoo
{
	[Serializable]
	public class TattooGradeInfoViewDescription
	{
		[field: SerializeField]
		public Text<LocalizeStringEvent> Name { get; private set; }

		[field: SerializeField]
		public Text<LocalizeStringEvent> Description { get; private set; }

		[field: SerializeField]
		public TattooUnlockAnimationViewDescription Animation { get; private set; }

		[field: SerializeField]
		public bool IsHairVisible { get; private set; }

		[field: Space]
		[field: SerializeField]
		public Event TattooEvent { get; private set; }

		[field: SerializeField]
		public Event ShowDialogEvent { get; private set; }
	}
}
