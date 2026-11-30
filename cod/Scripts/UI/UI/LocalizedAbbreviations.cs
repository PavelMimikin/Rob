using System;
using UnityEngine;
using UnityEngine.Localization;

namespace UI
{
	[Serializable]
	internal class LocalizedAbbreviations : ITimeAbbreviations
	{
		[SerializeField]
		private LocalizedString _days;

		[SerializeField]
		private LocalizedString _hours;

		[SerializeField]
		private LocalizedString _minutes;

		[SerializeField]
		private LocalizedString _extraMinutes;

		[SerializeField]
		private LocalizedString _seconds;

		public string GetDays()
		{
			return null;
		}

		public string GetHours()
		{
			return null;
		}

		public string GetMinutes()
		{
			return null;
		}

		public string GetExtraMinutes()
		{
			return null;
		}

		public string GetSeconds()
		{
			return null;
		}
	}
}
