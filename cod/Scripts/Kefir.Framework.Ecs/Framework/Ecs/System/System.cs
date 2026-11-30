using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Ecs.Tick;

namespace Framework.Ecs.System
{
	[global::System.Runtime.CompilerServices.NullableContext(1)]
	[global::System.Runtime.CompilerServices.Nullable(0)]
	public abstract class System<T> : ISystem<T>, IUpdateSystem
	{
		private readonly List<Action> _commands;

		private readonly Dictionary<int, int> _idToIndex;

		private int[] _ids;

		protected T[] _components;

		private bool _hasCommands;

		protected int _count;

		protected System(int startCapacity = 2)
		{
		}

		protected bool TryGetComponentIndex(int id, out int index)
		{
			index = default(int);
			return false;
		}

		public void Add(int id, T component)
		{
		}

		public void Remove(int id)
		{
		}

		public void Update(ITick tick)
		{
		}

		private void AddEntity(int id, T component)
		{
		}

		private void RemoveEntity(int id)
		{
		}

		private void Expand()
		{
		}

		protected abstract void Tick(ITick tick);
	}
}
