using Framework.Ecs.Tick;

namespace Framework.Ecs.System;

public interface IUpdateSystem
{
	void Update(ITick tick);
}
