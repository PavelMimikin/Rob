using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq
{
	[NullableContext(1)]
	[Nullable(0)]
	public class JTokenReader : JsonReader, IJsonLineInfo
	{
		private readonly JToken _root;

		[Nullable(2)]
		private string _initialPath;

		[Nullable(2)]
		private JToken _parent;

		[Nullable(2)]
		private JToken _current;

		[Nullable(2)]
		public JToken CurrentToken
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		int IJsonLineInfo.LineNumber
		{
			get
			{
				return 0;
			}
		}

		int IJsonLineInfo.LinePosition
		{
			get
			{
				return 0;
			}
		}

		public override string Path
		{
			get
			{
				return null;
			}
		}

		public JTokenReader(JToken token)
		{
		}

		public JTokenReader(JToken token, string initialPath)
		{
		}

		public override bool Read()
		{
			return false;
		}

		private bool ReadOver(JToken t)
		{
			return false;
		}

		private bool ReadToEnd()
		{
			return false;
		}

		private JsonToken? GetEndToken(JContainer c)
		{
			return null;
		}

		private bool ReadInto(JContainer c)
		{
			return false;
		}

		private bool SetEnd(JContainer c)
		{
			return false;
		}

		private void SetToken(JToken token)
		{
		}

		[NullableContext(2)]
		private string SafeToString(object value)
		{
			return null;
		}

		bool IJsonLineInfo.HasLineInfo()
		{
			return false;
		}
	}
}
