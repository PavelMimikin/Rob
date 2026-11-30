using System.Threading.Tasks;
using UnityEngine;

namespace Content.ContentWrappers
{
	public interface ILoadedContent
	{
		float PercentComplete { get; }

		bool IsLoaded { get; }

		Task Load();

		Task Unload();
	}
	public interface ILoadedContent<out T> : ILoadedContent where T : Object
	{
		T Value { get; }
	}
}
