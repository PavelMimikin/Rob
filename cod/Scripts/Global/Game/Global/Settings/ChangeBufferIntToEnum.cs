using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Settings;

namespace Game.Global.Settings
{
	public class ChangeBufferIntToEnum<TEnum> : IChangeBufferValue<TEnum>, IChangeBuffer where TEnum : Enum
	{
		private static readonly Type _enumType;

		private static readonly Dictionary<int, TEnum> _valuesByInt;

		private readonly Dictionary<Action<TEnum>, Action<int>> _events;

		private readonly IChangeBufferValue<int> _intBuffer;

		public bool IsDirty
		{
			get
			{
				return false;
			}
		}

		public TEnum CurrentValue
		{
			get
			{
				return default(TEnum);
			}
		}

		public TEnum TemporaryValue
		{
			get
			{
				return default(TEnum);
			}
			set
			{
			}
		}

		public event Action<TEnum> OnValueSet
		{
			add
			{
			}
			remove
			{
			}
		}

		public ChangeBufferIntToEnum(IChangeBufferValue<int> intBuffer)
		{
		}

		public void Discard()
		{
		}

		public void Apply()
		{
		}

		public void SetTemporaryValueWithoutNotify(TEnum value)
		{
		}

		private static Dictionary<int, TEnum> BuildValuesByInt()
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private TEnum Cast(int value)
		{
			return default(TEnum);
		}
	}
}
