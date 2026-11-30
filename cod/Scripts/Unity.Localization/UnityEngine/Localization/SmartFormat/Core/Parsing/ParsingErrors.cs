using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.Localization.SmartFormat.Core.Parsing
{
	public class ParsingErrors : Exception
	{
		public class ParsingIssue
		{
			[CompilerGenerated]
			private readonly int _003CIndex_003Ek__BackingField;

			[CompilerGenerated]
			private readonly int _003CLength_003Ek__BackingField;

			[CompilerGenerated]
			private readonly string _003CIssue_003Ek__BackingField;

			public int Index
			{
				[CompilerGenerated]
				get
				{
					return _003CIndex_003Ek__BackingField;
				}
			}

			public int Length
			{
				[CompilerGenerated]
				get
				{
					return _003CLength_003Ek__BackingField;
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

			public ParsingIssue(string issue, int index, int length)
			{
			}
		}

		private Format result;

		[CompilerGenerated]
		private readonly List<ParsingIssue> _003CIssues_003Ek__BackingField;

		public List<ParsingIssue> Issues
		{
			[CompilerGenerated]
			get
			{
				return _003CIssues_003Ek__BackingField;
			}
		}

		public bool HasIssues
		{
			get
			{
				return false;
			}
		}

		public string MessageShort
		{
			get
			{
				return null;
			}
		}

		public override string Message
		{
			get
			{
				return null;
			}
		}

		public void Init(Format result)
		{
		}

		public void Clear()
		{
		}

		public void AddIssue(string issue, int startIndex, int endIndex)
		{
		}
	}
}
