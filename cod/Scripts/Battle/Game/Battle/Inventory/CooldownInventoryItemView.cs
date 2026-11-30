using System;
using Game.Battle.Ui;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class CooldownInventoryItemView : MonoBehaviour
	{
		[SerializeField]
		private MinSecTimerView _cooldown;

		public void SetTime(TimeSpan timeSpan)
		{
		}
	}
}
