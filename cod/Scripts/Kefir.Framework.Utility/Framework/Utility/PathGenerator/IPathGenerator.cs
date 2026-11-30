using System.Runtime.CompilerServices;

namespace Framework.Utility.PathGenerator
{
	[NullableContext(1)]
	public interface IPathGenerator
	{
		string Generate();
	}
}
