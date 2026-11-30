using System.Runtime.CompilerServices;

namespace Framework.Utility.PathGenerator
{
	[NullableContext(1)]
	[Nullable(0)]
	public class RegularPathGenerator : IPathGenerator
	{
		private readonly string _path;

		public RegularPathGenerator(string path)
		{
		}

		public string Generate()
		{
			return null;
		}
	}
}
