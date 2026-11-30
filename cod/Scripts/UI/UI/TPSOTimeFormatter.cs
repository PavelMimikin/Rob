using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.Core.Parsing;

namespace UI
{
	[Serializable]
	public class TPSOTimeFormatter : FormatterBase
	{
		private const string _dynamicFormat = "dyn";

		private const string _hhmmFormat = "hm";

		private const string _staticDHFormat = "stadh";

		private const string _extraStaticDHFormat = "estadh";

		private const string _rawSecondsFormat = "rawsec";

		[SerializeField]
		private LocalizedAbbreviations _localizedAbbreviations;

		[CompilerGenerated]
		private readonly string[] _003CDefaultNames_003Ek__BackingField;

		public override string[] DefaultNames
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultNames_003Ek__BackingField;
			}
		}

		public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
		{
			return false;
		}

		private bool TryWrite(object value, IFormattingInfo formattingInfo, TimeSetDescription.TimeFormat timeFormat)
		{
			return false;
		}

		private void WriteConvertible(IConvertible convertible, IFormattingInfo formattingInfo, TimeSetDescription.TimeFormat format)
		{
		}

		private void WriteTimeSpan(TimeSpan timeSpan, IFormattingInfo formattingInfo, TimeSetDescription.TimeFormat format)
		{
		}

		private TimeSetDescription.TimeFormat GetTimeFormat(Format format)
		{
			return TimeSetDescription.TimeFormat.Static;
		}

		public override void OnAfterDeserialize()
		{
		}
	}
}
