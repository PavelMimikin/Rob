using System.Runtime.CompilerServices;

namespace Framework.Ecs.System
{
	[global::System.Runtime.CompilerServices.NullableContext(1)]
	public interface ISystem<in T>
	{
		void Add(int id, T component);

		void Remove(int id);
	}
}
