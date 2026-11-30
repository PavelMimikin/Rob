using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AvatarHumanBoneCommand : UMXModelerCommandBase
	{
		[SerializeField]
		public int avatarHumanBoneIndex;

		[SerializeField]
		public Vector3 Min;

		[SerializeField]
		public Vector3 Max;

		[SerializeField]
		public Vector3 Center;

		[SerializeField]
		public float AxisLength;

		[SerializeField]
		public bool UseDefaultValues;

		[SerializeField]
		private AvatarHumanBoneExtraData backupEnvelopeData;

		[SerializeField]
		private bool isBackupEnvelopeData;

		[field: SerializeField]
		public int BoneIndex { get; set; }

		public AvatarHumanBoneExtraData BackupAvatarHumanBoneData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool CheckHumanBoneIndex()
		{
			return false;
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public AvatarHumanBoneCommand()
		{
		}

		public AvatarHumanBoneCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex, int avatarHumanBoneIndex)
		{
		}

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}
	}
}
