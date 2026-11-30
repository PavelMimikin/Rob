using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Backends
{
	internal class Package
	{
		public JObject Json { get; set; }

		public string Uuid { get; set; }
	}
}
