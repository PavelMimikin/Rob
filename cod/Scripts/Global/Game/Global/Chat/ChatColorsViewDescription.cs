using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ColorTheme;
using UnityEngine;

namespace Game.Global.Chat
{
	public class ChatColorsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		private struct ColorByType
		{
			public ChatMessageType Type;

			public PaletteColor PaletteColor;

			public PaletteColor BackgroundColor;
		}

		[SerializeField]
		private List<ColorByType> _colors;

		[TupleElementNames(new string[] { "color", "backgroundColor" })]
		private readonly Dictionary<ChatMessageType, ValueTuple<string, PaletteColor>> _colorDict;

		public ValueTuple<string, PaletteColor> GetColor(ChatMessageType type)
		{
			return default(ValueTuple<string, PaletteColor>);
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
