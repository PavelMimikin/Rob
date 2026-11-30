using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.FaceAnimation;
using Game.Global.Settings;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks
{
	[Serializable]
	public class TalkSoundLanguageViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<SoundLocalizationDescription> Identified { get; private set; }

		[field: SerializeField]
		public FaceAnimationViewDescription FaceAnimationViewDescription { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
