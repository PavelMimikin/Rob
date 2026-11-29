using System.Runtime.CompilerServices;

namespace Common.ReactCore;

public class Property<T> : IProperty<T>, ISetProperty<T>
{
	[CompilerGenerated]
	private PropertyChangedHandler<T> m_Changed;

	private T _value;

	public T Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public event PropertyChangedHandler<T> Changed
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

	public Property(T value = default(T))
	{
	}

	public override string ToString()
	{
		return null;
	}
}
