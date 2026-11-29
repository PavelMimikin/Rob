using System;
using System.Collections.Generic;
using Game.Battle.Settings;

namespace Game.Global.Settings;

public abstract class CompositeChangeBuffer : IChangeBuffer
{
	private readonly List<IChangeBuffer> _changeBuffers;

	private static readonly Type _changeBuffer;

	public bool IsDirty => false;

	public T Add<T>(T value) where T : IChangeBuffer
	{
		return default;
	}

	public void Apply()
	{
	}

	public void Discard()
	{
	}
}
