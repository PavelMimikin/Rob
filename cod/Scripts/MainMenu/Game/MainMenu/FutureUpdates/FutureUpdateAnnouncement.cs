using System;
using UI;
using UnityEngine;

namespace Game.MainMenu.FutureUpdates
{
	[Serializable]
	public class FutureUpdateAnnouncement
	{
		[field: SerializeField]
		public Sprite Banner { get; private set; }

		[field: SerializeField]
		public Text Title { get; private set; }
	}
}
