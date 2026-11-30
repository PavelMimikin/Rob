using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Utils.CustomLoggers
{
	[IsReadOnly]
	public struct LogEnrichment
	{
		[CompilerGenerated]
		private readonly string[] _003CFingerprints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<string, object> _003CParameters_003Ek__BackingField;

		public string[] Fingerprints
		{
			[CompilerGenerated]
			get
			{
				return _003CFingerprints_003Ek__BackingField;
			}
		}

		public Dictionary<string, object> Parameters
		{
			[CompilerGenerated]
			get
			{
				return _003CParameters_003Ek__BackingField;
			}
		}

		public LogEnrichment(string[] fingerprints)
		{
			_003CFingerprints_003Ek__BackingField = null;
			_003CParameters_003Ek__BackingField = null;
		}

		public LogEnrichment([TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] parameters)
		{
			_003CFingerprints_003Ek__BackingField = null;
			_003CParameters_003Ek__BackingField = null;
		}

		public LogEnrichment(string[] fingerprints, [TupleElementNames(new string[] { "key", "value" })] params ValueTuple<string, object>[] parameters)
		{
			_003CFingerprints_003Ek__BackingField = null;
			_003CParameters_003Ek__BackingField = null;
		}
	}
}
