using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ResetEnvelopeCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private EnvelopeBoneExtraData backupEnvelopeData;

		[field: SerializeField]
		public int BoneIndex { get; set; }

		public EnvelopeBoneExtraData BackupEnvelopeData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public ResetEnvelopeCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex)
		{
		}

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
