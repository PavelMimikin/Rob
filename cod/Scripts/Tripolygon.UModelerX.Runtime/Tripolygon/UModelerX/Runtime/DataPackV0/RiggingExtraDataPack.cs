using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct RiggingExtraDataPack
	{
		[Key(0)]
		public IRiggingBoneExtraDataPack[] collections;

		public void Serialize(RiggingExtraDataCollection riggingEnvelopeData)
		{
		}

		public void Deserialize(out RiggingExtraDataCollection riggingEnvelopeData)
		{
			riggingEnvelopeData = null;
		}
	}
}
