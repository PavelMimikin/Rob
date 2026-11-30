using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Newtonsoft.Json
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct JsonPosition
	{
		private static readonly char[] SpecialCharacters;

		internal JsonContainerType Type;

		internal int Position;

		[Nullable(2)]
		internal string PropertyName;

		internal bool HasIndex;

		public JsonPosition(JsonContainerType type)
		{
			Type = JsonContainerType.None;
			Position = 0;
			PropertyName = null;
			HasIndex = false;
		}

		internal int CalculateLength()
		{
			return 0;
		}

		[NullableContext(2)]
		internal void WriteTo([Nullable(1)] StringBuilder sb, ref StringWriter writer, ref char[] buffer)
		{
		}

		internal static bool TypeHasIndex(JsonContainerType type)
		{
			return false;
		}

		internal static string BuildPath(List<JsonPosition> positions, JsonPosition? currentPosition)
		{
			return null;
		}

		internal static string FormatMessage([Nullable(2)] IJsonLineInfo lineInfo, string path, string message)
		{
			return null;
		}
	}
}
