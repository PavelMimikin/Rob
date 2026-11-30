using System;
using UI;
using UnityEngine;

namespace Game.Global.Localization
{
	[Serializable]
	public class LocaleIdentifierLocalization
	{
		[field: SerializeField]
		public string Identifer { get; private set; }

		[field: SerializeField]
		public Text Name { get; private set; }
	}
}
