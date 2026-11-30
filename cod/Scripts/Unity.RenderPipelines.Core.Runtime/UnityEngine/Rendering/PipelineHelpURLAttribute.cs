using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	[Conditional("UNITY_EDITOR")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum, AllowMultiple = true)]
	public class PipelineHelpURLAttribute : HelpURLAttribute
	{
		[CompilerGenerated]
		private readonly string _003CpipelineName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CpageName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CpageHash_003Ek__BackingField;

		private string pipelineName
		{
			[CompilerGenerated]
			get
			{
				return _003CpipelineName_003Ek__BackingField;
			}
		}

		private string pageName
		{
			[CompilerGenerated]
			get
			{
				return _003CpageName_003Ek__BackingField;
			}
		}

		private string pageHash
		{
			[CompilerGenerated]
			get
			{
				return _003CpageHash_003Ek__BackingField;
			}
		}

		public override string URL
		{
			get
			{
				return null;
			}
		}

		public PipelineHelpURLAttribute(string pipelineName, string pageName, string pageHash = "")
			: base((string)null)
		{
		}
	}
}
