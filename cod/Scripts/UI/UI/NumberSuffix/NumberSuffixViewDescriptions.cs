using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.Localization;

namespace UI.NumberSuffix
{
	public class NumberSuffixViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<NumberSuffixViewDescription> _list;

		[SerializeField]
		private NumberSuffixViewDescription.Threshold[] _thresholds;

		private List<NumberSuffixViewDescription.Threshold> _defaultThresholds;

		private readonly Dictionary<string, List<NumberSuffixViewDescription.Threshold>> _thresholdsByLocale;

		private readonly StringBuilder _stringBuilder;

		private string _selectedLocaleCode;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnSelectedLocaleChanged(Locale selectedLocale)
		{
		}

		public string GetShortenedAmount(long amount, NumberFormatInfo numberFormat)
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
