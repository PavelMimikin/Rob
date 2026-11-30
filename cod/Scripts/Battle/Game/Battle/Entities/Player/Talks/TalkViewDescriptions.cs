using System;
using Core;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks
{
	public class TalkViewDescriptions : ViewDescriptions<TalkDescription, TalkViewDescription>
	{
		[Serializable]
		private struct FadeValue
		{
			public Vector2 Value;
		}

		[SerializeField]
		private FadeValue _fade;

		[field: SerializeField]
		public Text<string>.ReadOnly TalkTemplate { get; private set; }

		[field: SerializeField]
		public long MillisecDelayShowVariants { get; private set; }

		[field: SerializeField]
		public long MillisecForOneSymbol { get; private set; }

		[field: SerializeField]
		public float DefaultTextSize { get; private set; }

		[field: SerializeField]
		public float LocalizedTextSize { get; private set; }

		public Vector2 Fade
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}
	}
}
