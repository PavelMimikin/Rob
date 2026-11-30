using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal struct InterlockedBoolean
	{
		private int _value;

		private const int True = 1;

		private const int False = 0;

		[Browsable(false)]
		internal int ValueForTests
		{
			get
			{
				return 0;
			}
		}

		public InterlockedBoolean()
		{
			_value = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public InterlockedBoolean(bool value)
		{
			_value = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator bool(InterlockedBoolean @this)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator InterlockedBoolean(bool @this)
		{
			return default(InterlockedBoolean);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Exchange(bool newValue)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool CompareExchange(bool value, bool comparand)
		{
			return false;
		}
	}
}
