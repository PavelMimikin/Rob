using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.PlayerContextMenu
{
	[Serializable]
	public class PlayerContextMenuViewDescription
	{
		[field: SerializeField]
		public LocalizedString LocalizedString { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }
	}
}
