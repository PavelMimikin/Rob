using System;
using AK.Wwise;
using UnityEngine;

namespace Game.Locations
{
	[Serializable]
	public class LocationAlarmView
	{
		[field: SerializeField]
		public Vector3[] Points { get; set; }

		[field: SerializeField]
		public Event SoundEvent { get; set; }
	}
}
