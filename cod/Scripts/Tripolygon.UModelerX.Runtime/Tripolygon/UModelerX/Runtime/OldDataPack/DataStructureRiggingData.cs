using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureRiggingData
	{
		[SerializeField]
		[FormerlySerializedAs("bindAllPosesTRS")]
		public DataStructureUMXTRS[] AllBonesPoseTRS;

		[SerializeField]
		[FormerlySerializedAs("bindAllTransform")]
		private Transform[] allBonesTransform;

		[SerializeField]
		[FormerlySerializedAs("riggingEnvelopes")]
		private DataStructureRiggingEnvelopeData[] allRiggingEnvelopes;

		[SerializeField]
		[FormerlySerializedAs("bindAllPosesNames")]
		public DataStructurePathData[] allBonesPoseName;

		public RiggingAllTransformPathData AllTransformNames;

		[SerializeField]
		public DataStructurePathData rootBoneName;

		[SerializeField]
		[FormerlySerializedAs("bindPoses")]
		public Matrix4x4[] bindBonesPose;

		[SerializeField]
		[FormerlySerializedAs("boneNames")]
		public DataStructurePathData[] bindBonesName;

		public void Deserialize(RiggingData riggingData)
		{
		}
	}
}
