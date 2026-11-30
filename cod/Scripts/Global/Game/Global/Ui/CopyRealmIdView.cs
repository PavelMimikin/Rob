using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.UI
{
	[Serializable]
	public class CopyRealmIdView
	{
		[field: SerializeField]
		public TextLabel<LocalizedString, string, int> RealmIdLabel { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string, int>.ReadOnly RealmIdFormat { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CopyButton { get; private set; }
	}
}
