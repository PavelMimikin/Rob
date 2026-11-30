using System;
using System.Runtime.CompilerServices;
using ColorTheme;
using UnityEngine;

namespace Game.Battle.Achievement.StickerFx
{
	[Serializable]
	public struct StickerGlowState
	{
		[field: SerializeField]
		public PaletteColor Color
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float OutlineWidth
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Range(0.001f, 1f)]
		public float GlowRadius
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Range(0.1f, 8f)]
		public float GlowFalloff
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		[field: Range(0f, 5f)]
		public float GlowIntensity
		{
			[IsReadOnly]
			get;
			private set; }
	}
}
