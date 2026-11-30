using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class EmotionBlendTreeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CAnimationContentId_003Ek__BackingField;

		public int AnimationContentId
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimationContentId_003Ek__BackingField;
			}
		}

		public EmotionBlendTreeDescription(string id, int index, int animationContentId)
			: base(null, 0)
		{
		}
	}
}
