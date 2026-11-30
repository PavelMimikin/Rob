using System;
using UnityEngine.Localization.SmartFormat.Core.Extensions;

namespace UI.Source
{
	[Serializable]
	public class IndexSource : ISource
	{
		public bool TryEvaluateSelector(ISelectorInfo selectorInfo)
		{
			return false;
		}

		private static bool TryToInt(string selector, out int selectorValue)
		{
			selectorValue = default(int);
			return false;
		}
	}
}
