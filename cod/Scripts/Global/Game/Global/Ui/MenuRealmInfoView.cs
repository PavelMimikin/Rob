using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.UI
{
	[Serializable]
	public class MenuRealmInfoView
	{
		[field: SerializeField]
		public GameObject Root { get; private set; }

		[field: SerializeField]
		public TextLabel<LocalizedString, string, int> RealmIdLabel { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, int>.ReadOnly RealmIdFormat { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CopyButton { get; private set; }

		[field: SerializeField]
		public Text HiddenId { get; private set; }
	}
}
