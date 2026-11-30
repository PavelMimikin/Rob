using System.Runtime.CompilerServices;
using Framework.Ecs.Tick;

namespace Framework.Ecs.System
{
	[global::System.Runtime.CompilerServices.NullableContext(1)]
	public interface IUpdateSystem
	{
		void Update(ITick tick);
	}
}
