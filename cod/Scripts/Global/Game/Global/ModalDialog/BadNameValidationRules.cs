using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.Global.ModalDialog
{
	public static class BadNameValidationRules
	{
		private static readonly HashSet<string> _badNames;

		private static readonly Regex _afroBadWordRegex;

		private static readonly Regex _sexBadWordRegex;

		private static readonly Regex _genitalBadWordRegex;

		private static readonly Regex _extremistBadWordRegex;

		public static bool IsValid(string name)
		{
			return false;
		}

		static BadNameValidationRules()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void InitializeOnStartup()
		{
		}
	}
}
