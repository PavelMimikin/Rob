using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace UI
{
	[Serializable]
	public class Text<T1> : ISerializationCallbackReceiver, IText
	{
		[Serializable]
		public struct ReadOnly
		{
			[SerializeField]
			internal LocalizedString _localizedString;

			public Text<T1> Clone()
			{
				return null;
			}

			public static implicit operator Text<T1>(ReadOnly readOnlyText)
			{
				return null;
			}
		}

		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		[SerializeField]
		internal LocalizedString _localizedString;

		internal static Configuration[] _configuration;

		public T1 Arg1
		{
			set
			{
			}
		}

		public LocalizedString StringReference
		{
			get
			{
				return null;
			}
		}

		private Text()
		{
		}

		public Text(LocalizedString localizedString)
		{
		}

		public Text<T1> Set(T1 arg1)
		{
			return null;
		}

		static Text()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public string GetLocalizedString()
		{
			return null;
		}
	}
	[Serializable]
	public class Text<T1, T2> : ISerializationCallbackReceiver, IText
	{
		[Serializable]
		public struct ReadOnly
		{
			[SerializeField]
			internal LocalizedString _localizedString;

			public Text<T1, T2> Clone()
			{
				return null;
			}

			public static implicit operator Text<T1, T2>(ReadOnly readOnlyText)
			{
				return null;
			}
		}

		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		internal ILocalizationArgument<T2> _arg2;

		[SerializeField]
		internal LocalizedString _localizedString;

		internal static Configuration[] _configuration;

		public T1 Arg1
		{
			set
			{
			}
		}

		public T2 Arg2
		{
			set
			{
			}
		}

		public LocalizedString StringReference
		{
			get
			{
				return null;
			}
		}

		private Text()
		{
		}

		public Text(LocalizedString localizedString)
		{
		}

		public Text<T1, T2> Set(T1 arg1, T2 arg2)
		{
			return null;
		}

		static Text()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public string GetLocalizedString()
		{
			return null;
		}
	}
	[Serializable]
	public class Text<T1, T2, T3> : ISerializationCallbackReceiver, IText
	{
		[Serializable]
		public struct ReadOnly
		{
			[SerializeField]
			internal LocalizedString _localizedString;

			public Text<T1, T2, T3> Clone()
			{
				return null;
			}

			public static implicit operator Text<T1, T2, T3>(ReadOnly readOnlyText)
			{
				return null;
			}
		}

		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		internal ILocalizationArgument<T2> _arg2;

		internal ILocalizationArgument<T3> _arg3;

		[SerializeField]
		private LocalizedString _localizedString;

		internal static Configuration[] _configuration;

		public T1 Arg1
		{
			set
			{
			}
		}

		public T2 Arg2
		{
			set
			{
			}
		}

		public T3 Arg3
		{
			set
			{
			}
		}

		public LocalizedString StringReference
		{
			get
			{
				return null;
			}
		}

		private Text()
		{
		}

		public Text(LocalizedString localizedString)
		{
		}

		public Text<T1, T2, T3> Set(T1 arg1, T2 arg2, T3 arg3)
		{
			return null;
		}

		static Text()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public string GetLocalizedString()
		{
			return null;
		}
	}
	[Serializable]
	public class Text<T1, T2, T3, T4> : ISerializationCallbackReceiver, IText
	{
		[Serializable]
		public struct ReadOnly
		{
			[SerializeField]
			internal LocalizedString _localizedString;

			public Text<T1, T2, T3, T4> Clone()
			{
				return null;
			}

			public static implicit operator Text<T1, T2, T3, T4>(ReadOnly readOnlyText)
			{
				return null;
			}
		}

		internal readonly List<object> _arguments;

		internal ILocalizationArgument<T1> _arg1;

		internal ILocalizationArgument<T2> _arg2;

		internal ILocalizationArgument<T3> _arg3;

		internal ILocalizationArgument<T4> _arg4;

		[SerializeField]
		private LocalizedString _localizedString;

		internal static Configuration[] _configuration;

		public T1 Arg1
		{
			set
			{
			}
		}

		public T2 Arg2
		{
			set
			{
			}
		}

		public T3 Arg3
		{
			set
			{
			}
		}

		public T4 Arg4
		{
			set
			{
			}
		}

		LocalizedString IText.StringReference
		{
			get
			{
				return null;
			}
		}

		private Text()
		{
		}

		public Text(LocalizedString localizedString)
		{
		}

		public Text<T1, T2, T3, T4> Set(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			return null;
		}

		static Text()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public string GetLocalizedString()
		{
			return null;
		}
	}
	[Serializable]
	public class Text : IText
	{
		[SerializeField]
		private LocalizedString _localizedString;

		public LocalizedString StringReference
		{
			get
			{
				return null;
			}
		}

		private Text()
		{
		}

		public Text(LocalizedString localizedString)
		{
		}

		public string GetLocalizedString()
		{
			return null;
		}
	}
}
