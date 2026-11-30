using System;
using UI;
using UnityEngine;

namespace Game.Battle
{
	[Serializable]
	public struct TipDescription
	{
		[Tooltip("Минимальный срок(включительно) заключения с которого совет активны.")]
		public int MinImprisonment;

		[Tooltip("Максимальный срок(включительно) заключения с которого совет активны. Если задать 0, то нет ограничения на max срок.")]
		public int MaxImprisonment;

		public Text Description;
	}
}
