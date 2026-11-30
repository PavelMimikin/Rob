using System;

namespace UnityEngine.InputSystem.Utilities
{
	internal struct CallbackArray<TDelegate> where TDelegate : Delegate
	{
		private bool m_CannotMutateCallbacksArray;

		private InlinedArray<TDelegate> m_Callbacks;

		private InlinedArray<TDelegate> m_CallbacksToAdd;

		private InlinedArray<TDelegate> m_CallbacksToRemove;

		public int length
		{
			get
			{
				return 0;
			}
		}

		public TDelegate this[int index]
		{
			get
			{
				return null;
			}
		}

		public void Clear()
		{
		}

		public void AddCallback(TDelegate dlg)
		{
		}

		public void RemoveCallback(TDelegate dlg)
		{
		}

		public void LockForChanges()
		{
		}

		public void UnlockForChanges()
		{
		}
	}
}
