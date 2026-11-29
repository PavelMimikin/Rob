using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering;

public struct Observable<T>
{
	[CompilerGenerated]
	private Action<T> m_onValueChanged = null;

	private T m_Value = default;

	public T value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public event Action<T> onValueChanged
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

	public Observable(T newValue)
	{
	}
}
