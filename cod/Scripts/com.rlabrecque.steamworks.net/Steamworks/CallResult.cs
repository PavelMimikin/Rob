using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Steamworks
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class CallResult
	{
		protected internal abstract Type GetCallbackType();

		protected internal abstract void OnRunCallResult(IntPtr pvParam, bool bFailed, ulong hSteamAPICall);

		protected internal abstract void SetUnregistered();
	}
	public sealed class CallResult<T> : CallResult, IDisposable
	{
		public delegate void APIDispatchDelegate(T param, bool bIOFailure);

		private SteamAPICall_t m_hAPICall;

		private bool m_bDisposed;

		public SteamAPICall_t Handle
		{
			get
			{
				return default(SteamAPICall_t);
			}
		}

		private event APIDispatchDelegate m_Func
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

		public static CallResult<T> Create(APIDispatchDelegate func = null)
		{
			return null;
		}

		public CallResult(APIDispatchDelegate func = null)
		{
		}

		~CallResult()
		{
		}

		public void Dispose()
		{
		}

		public void Set(SteamAPICall_t hAPICall, APIDispatchDelegate func = null)
		{
		}

		public bool IsActive()
		{
			return false;
		}

		public void Cancel()
		{
		}

		protected internal override Type GetCallbackType()
		{
			return null;
		}

		protected internal override void OnRunCallResult(IntPtr pvParam, bool bFailed, ulong hSteamAPICall_)
		{
		}

		protected internal override void SetUnregistered()
		{
		}
	}
}
