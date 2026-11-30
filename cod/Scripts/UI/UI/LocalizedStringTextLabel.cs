using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace UI
{
	[Serializable]
	[Obsolete("Use TextLabel<LocalizedString> instead of")]
	public class LocalizedStringTextLabel
	{
		[SerializeField]
		private LocalizeStringEvent _string;

		private LocalizedString _variable0;

		public void Set(LocalizedString arg0)
		{
		}

		public void SetActive(bool value)
		{
		}
	}
	[Serializable]
	[Obsolete("Use TextLabel<LocalizedString, T2> instead of")]
	public class LocalizedStringTextLabel<T1>
	{
		[SerializeField]
		private LocalizeStringEvent _string;

		private LocalizedString _variable0;

		private Variable<T1> _variable1;

		public void Set(LocalizedString arg0, T1 arg1)
		{
		}

		public void SetActive(bool value)
		{
		}
	}
	[Serializable]
	[Obsolete("Use TextLabel<LocalizedString, T2, T3> instead of")]
	public class LocalizedStringTextLabel<T1, T2>
	{
		[SerializeField]
		private LocalizeStringEvent _string;

		private LocalizedString _variable0;

		private Variable<T1> _variable1;

		private Variable<T2> _variable2;

		public void Set(LocalizedString arg0, T1 arg1, T2 arg2)
		{
		}

		public void SetActive(bool value)
		{
		}
	}
	[Serializable]
	[Obsolete("Use TextLabel<LocalizedString, T2, T3, T4> instead of")]
	public class LocalizedStringTextLabel<T1, T2, T3>
	{
		[SerializeField]
		private LocalizeStringEvent _string;

		private LocalizedString _variable0;

		private Variable<T1> _variable1;

		private Variable<T2> _variable2;

		private Variable<T3> _variable3;

		public void Set(LocalizedString arg0, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		public void SetActive(bool value)
		{
		}
	}
}
