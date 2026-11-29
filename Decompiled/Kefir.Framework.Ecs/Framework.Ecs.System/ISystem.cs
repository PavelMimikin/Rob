namespace Framework.Ecs.System;

public interface ISystem<in T> where T : notnull
{
	void Add(int id, T component);

	void Remove(int id);
}
