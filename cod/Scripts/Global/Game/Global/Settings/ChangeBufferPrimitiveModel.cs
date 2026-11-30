using System;
using System.Runtime.CompilerServices;
using Game.Battle.Settings;
using Models.Models.PrimitiveModel;

namespace Game.Global.Settings
{
	public class ChangeBufferPrimitiveModel<T> : IChangeBufferValue<T>, IChangeBuffer
	{
		private readonly IPrimitiveModel<T> _model;

		private T _temporaryValue;

		public bool IsDirty
		{
			get
			{
				return false;
			}
		}

		public T CurrentValue
		{
			get
			{
				return default(T);
			}
		}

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
}
