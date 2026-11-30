using System;
using System.Runtime.CompilerServices;
using UnityEngine.Localization.SmartFormat.Core.Parsing;

namespace UnityEngine.Localization.SmartFormat.Core.Formatting
{
	public class FormattingException : Exception
	{
		[CompilerGenerated]
		private readonly string _003CFormat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FormatItem _003CErrorItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CIssue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		public string Format
		{
			[CompilerGenerated]
			get
			{
				return _003CFormat_003Ek__BackingField;
			}
		}

		public FormatItem ErrorItem
		{
			[CompilerGenerated]
			get
			{
				return _003CErrorItem_003Ek__BackingField;
			}
		}

		public string Issue
		{
			[CompilerGenerated]
			get
			{
				return _003CIssue_003Ek__BackingField;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public override string Message
		{
			get
			{
				return null;
			}
		}

		public FormattingException(FormatItem errorItem, Exception formatException, int index)
		{
		}

		public FormattingException(FormatItem errorItem, string issue, int index)
		{
		}
	}
}
