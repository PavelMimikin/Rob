using System;
using UI;
using UnityEngine;

namespace Game.Global.Clan
{
	public class TimeStatusView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<int, int> _time;

		public void Set(TimeSpan timeSpan)
		{
		}

		public void Set(int time, TimeStatus timeStatus)
		{
		}
	}
}
