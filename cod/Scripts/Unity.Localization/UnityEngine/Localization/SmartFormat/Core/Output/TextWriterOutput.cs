using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine.Localization.SmartFormat.Core.Extensions;

namespace UnityEngine.Localization.SmartFormat.Core.Output
{
	public class TextWriterOutput : IOutput
	{
		[CompilerGenerated]
		private readonly TextWriter _003COutput_003Ek__BackingField;

		public TextWriter Output
		{
			[CompilerGenerated]
			get
			{
				return _003COutput_003Ek__BackingField;
			}
		}

		public TextWriterOutput(TextWriter output)
		{
		}

		public void Write(string text, IFormattingInfo formattingInfo)
		{
		}

		public void Write(string text, int startIndex, int length, IFormattingInfo formattingInfo)
		{
		}
	}
}
