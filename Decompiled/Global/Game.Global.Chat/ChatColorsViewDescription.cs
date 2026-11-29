using System;
using System.Collections.Generic;
using ColorTheme;
using UnityEngine;

namespace Game.Global.Chat;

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

	private readonly Dictionary<ChatMessageType, (string color, PaletteColor backgroundColor)> _colorDict;

	public (string, PaletteColor) GetColor(ChatMessageType type)
	{
		return default;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
