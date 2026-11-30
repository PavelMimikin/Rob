using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.References.Emotion;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[CreateAssetMenu(fileName = "EmotionViewDescriptions", menuName = "ScriptableObjects/ViewDescription/EmotionViewDescriptions")]
	public class EmotionViewDescriptions : SkinCenterCellViewDescriptions<EmotionDescription, EmotionViewDescription>
	{
		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyCell { get; private set; }

		[field: SerializeField]
		public SkinCenterEmptyCellViewDescription EmptyEmotion { get; private set; }

		[field: SerializeField]
		public AnimationClip PrecastClipForOverride { get; private set; }

		[field: SerializeField]
		public AnimationClip CastClipForOverride { get; private set; }

		[field: SerializeField]
		public AnimationClip PrecastClipForOverride2 { get; private set; }

		[field: SerializeField]
		public AnimationClip CastClipForOverride2 { get; private set; }
	}
}
