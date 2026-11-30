using System;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.LocalizeTimelineEventTrack
{
	[Serializable]
	public class LocalizeTimelineEventEntry
	{
		[SerializeField]
		private LocaleIdentifier _locale;

		[SerializeField]
		private Event _event;

		public LocaleIdentifier Locale
		{
			get
			{
				return default(LocaleIdentifier);
			}
		}

		public Event Event
		{
			get
			{
				return null;
			}
		}
	}
}
