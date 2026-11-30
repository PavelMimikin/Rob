using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.Localization.SmartFormat.Core.Parsing
{
	public class Placeholder : FormatItem
	{
		[CompilerGenerated]
		private readonly List<Selector> _003CSelectors_003Ek__BackingField;

		public int NestedDepth { get; set; }

		public List<Selector> Selectors
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectors_003Ek__BackingField;
			}
		}

		public int Alignment { get; set; }

		public string FormatterName { get; set; }

		public string FormatterOptions { get; set; }

		public Format Format { get; set; }

		public void ReleaseToPool()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
