using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	[Serializable]
	public class QuitScreenLocalize
	{
		[field: SerializeField]
		public LocalizedString Header { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public LocalizedString CancelButton { get; private set; }
	}
}
