using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Backends.Responses.Config
{
	internal sealed class ExcludeEvents
	{
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, IReadOnlyList<object>> _003CEvents_003Ek__BackingField;

		public bool All { get; private set; }

		public long? Version { get; private set; }

		public IReadOnlyDictionary<string, IReadOnlyList<object>> Events
		{
			[CompilerGenerated]
			get
			{
				return _003CEvents_003Ek__BackingField;
			}
		}

		public ExcludeEvents()
		{
		}

		public ExcludeEvents(string json)
		{
		}

		public JObject GetJson()
		{
			return null;
		}
	}
}
