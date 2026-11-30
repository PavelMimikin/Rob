using System;
using Game.Battle.Settings;

namespace Game.Global.Settings
{
	public interface IChangeBufferValue<TValue> : IChangeBuffer
	{
		TValue CurrentValue { get; }

		TValue TemporaryValue { get; set; }

		event Action<TValue> OnValueSet;

		void SetTemporaryValueWithoutNotify(TValue value);
	}
}
