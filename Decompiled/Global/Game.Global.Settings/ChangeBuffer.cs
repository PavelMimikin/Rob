using System;
using System.Runtime.CompilerServices;
using Game.Battle.Settings;

namespace Game.Global.Settings;

public class ChangeBuffer<T> : IChangeBufferValue<T>, IChangeBuffer
{
	[CompilerGenerated]
	private Action<T> m_OnValueSet;

	private readonly Action<T> _apply;

	private T _temporaryValue;

	public T CurrentValue { get; private set; }

	public T TemporaryValue
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool IsDirty => false;

	public event Action<T> OnValueSet
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public ChangeBuffer(Action<T> apply, T currentValue)
	{
	}

	public void SetTemporaryValueWithoutNotify(T value)
	{
	}

	public void Discard()
	{
	}

	public void Apply()
	{
	}
}
