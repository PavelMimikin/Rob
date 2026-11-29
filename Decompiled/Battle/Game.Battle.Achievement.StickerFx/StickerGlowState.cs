using System;
using ColorTheme;
using UnityEngine;

namespace Game.Battle.Achievement.StickerFx;

[Serializable]
public struct StickerGlowState
{
	[field: SerializeField]
	public PaletteColor Color { get; private set; }

	[field: SerializeField]
	[field: Range(0f, 1f)]
	public float OutlineWidth { get; private set; }

	[field: SerializeField]
	[field: Range(0.001f, 1f)]
	public float GlowRadius { get; private set; }

	[field: SerializeField]
	[field: Range(0.1f, 8f)]
	public float GlowFalloff { get; private set; }

	[field: SerializeField]
	[field: Range(0f, 5f)]
	public float GlowIntensity { get; private set; }
}
