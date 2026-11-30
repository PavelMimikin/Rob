using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct RiggingAvatarDataPack
	{
		[Key(0)]
		public float upperArmTwist;

		[Key(1)]
		public float lowerArmTwist;

		[Key(2)]
		public float upperLegTwist;

		[Key(3)]
		public float lowerLegTwist;

		[Key(4)]
		public float armStretch;

		[Key(5)]
		public float legStretch;

		[Key(6)]
		public float feetSpacing;

		[Key(7)]
		public bool hasTranslationDoF;

		public void Serialize(RiggingData riggingData)
		{
		}

		public void Deserialize(ref RiggingData riggingData)
		{
		}
	}
}
