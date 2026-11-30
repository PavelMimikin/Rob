using System;
using UnityEngine;

namespace UI
{
	public class DateView : BaseDateView
	{
		[SerializeField]
		private string _datePattern;

		public override void Set(DateTime date)
		{
		}

		public override void Set(long milliseconds)
		{
		}
	}
}
