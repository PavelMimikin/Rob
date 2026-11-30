using System;
using System.Runtime.CompilerServices;
using Game.Battle.Settings;

namespace Game.Global.Settings
{
	public class ChangeBuffer<T> : IChangeBufferValue<T>, IChangeBuffer
	{
		private readonly Action<T> _apply;

		private T _temporaryValue;

		public T CurrentValue { get; private set; }

		public T TemporaryValue
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		public bool IsDirty
		{
			get
			{
				return false;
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
}
