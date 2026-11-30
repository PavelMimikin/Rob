using System;
using UnityEngine;

namespace Game.Global.Sounds
{
	public class UISoundEventView : MonoBehaviour
	{
		public Action<string> SoundEventPosted;

		public void PostEvent(string key)
		{
		}
	}
}
