using System;
using UnityEngine;
using UnityEngine.Localization;

namespace UI
{
	public class LocalizedDateView : BaseDateView
	{
		[SerializeField]
		private LocalizedString _datePattern;

		public override void Set(DateTime date)
		{
		}

		public override void Set(long milliseconds)
		{
		}
	}
}
