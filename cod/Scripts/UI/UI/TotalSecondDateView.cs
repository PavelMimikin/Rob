using System;
using UnityEngine;

namespace UI
{
	public class TotalSecondDateView : BaseDateView
	{
		private const string _datePattern = "ss";

		[SerializeField]
		private TextLabel<string> _time;

		public override void Set(DateTime date)
		{
		}

		public override void Set(long milliseconds)
		{
		}
	}
}
