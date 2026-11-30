using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Linq
{
	public class JsonCloneSettings
	{
		[Nullable(1)]
		internal static readonly JsonCloneSettings SkipCopyAnnotations;

		public bool CopyAnnotations { get; set; }
	}
}
