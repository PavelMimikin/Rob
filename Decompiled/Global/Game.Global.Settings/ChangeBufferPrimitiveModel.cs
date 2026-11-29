using System;
using System.Runtime.CompilerServices;
using Game.Battle.Settings;
using Models.Models.PrimitiveModel;

namespace Game.Global.Settings;

public class ChangeBufferPrimitiveModel<T> : IChangeBufferValue<T>, IChangeBuffer
{
	[CompilerGenerated]
	private Action<T> m_OnValueSet;

	private readonly IPrimitiveModel<T> _model;

	private T _temporaryValue;

	public bool IsDirty => false;

	public T CurrentValue => default;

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

	public ChangeBufferPrimitiveModel(IPrimitiveModel<T> model)
	{
	}

	public void Discard()
	{
	}

	public void Apply()
	{
	}

	public void SetTemporaryValueWithoutNotify(T value)
	{
	}
}
