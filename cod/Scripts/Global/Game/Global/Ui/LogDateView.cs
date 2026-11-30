using System;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI
{
	public class LogDateView : MonoBehaviour
	{
		[SerializeField]
		private EnumStateElement<DateType> _dateState;

		[field: SerializeField]
		public DateView Date { get; private set; }

		public void SetDate(DateTime date, DateTime currentDate)
		{
		}
	}
}
