using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace UI
{
	[Serializable]
	public class TextLabel<T1> : ISerializationCallbackReceiver
	{
		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		[SerializeField]
		internal LocalizeStringEvent _string;

		internal static Configuration[] _configuration;

		public LocalizeStringEvent String
		{
			get
			{
				return null;
			}
		}

		private TextLabel()
		{
		}

		public void Set(T1 arg1)
		{
		}

		public void SetActive(bool state)
		{
		}

		public void Reassign()
		{
		}

		public void Update()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		static TextLabel()
		{
		}
	}
	[Serializable]
	public class TextLabel<T1, T2> : ISerializationCallbackReceiver
	{
		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		internal ILocalizationArgument<T2> _arg2;

		[SerializeField]
		internal LocalizeStringEvent _string;

		internal static Configuration _configuration1;

		internal static Configuration _configuration2;

		public LocalizeStringEvent String
		{
			get
			{
				return null;
			}
		}

		private TextLabel()
		{
		}

		public void Set(T1 arg1, T2 arg2)
		{
		}

		public void SetActive(bool state)
		{
		}

		public void Reassign()
		{
		}

		public void Update()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		static TextLabel()
		{
		}
	}
	[Serializable]
	public class TextLabel<T1, T2, T3> : ISerializationCallbackReceiver
	{
		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		internal ILocalizationArgument<T2> _arg2;

		internal ILocalizationArgument<T3> _arg3;

		[SerializeField]
		internal LocalizeStringEvent _string;

		internal static Configuration _configuration1;

		internal static Configuration _configuration2;

		internal static Configuration _configuration3;

		public LocalizeStringEvent String
		{
			get
			{
				return null;
			}
		}

		private TextLabel()
		{
		}

		public void Set(T1 arg1, T2 arg2, T3 arg3)
		{
		}

		public void SetActive(bool state)
		{
		}

		public void Reassign()
		{
		}

		public void Update()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		static TextLabel()
		{
		}
	}
	[Serializable]
	public class TextLabel<T1, T2, T3, T4> : ISerializationCallbackReceiver
	{
		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		internal ILocalizationArgument<T2> _arg2;

		internal ILocalizationArgument<T3> _arg3;

		internal ILocalizationArgument<T4> _arg4;

		[SerializeField]
		internal LocalizeStringEvent _string;

		internal static Configuration _configuration1;

		internal static Configuration _configuration2;

		internal static Configuration _configuration3;

		internal static Configuration _configuration4;

		private TextLabel()
		{
		}

		public void Set(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}

		public void SetActive(bool state)
		{
		}

		public void Update()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		static TextLabel()
		{
		}
	}
}
