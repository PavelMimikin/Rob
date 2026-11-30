using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TranslateEnvelopeCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private EnvelopeBoneExtraData backupEnvelopeData;

		[field: SerializeField]
		public int BoneIndex { get; set; }

		[field: SerializeField]
		public EnvelopeBoneExtraData envelopeBoneExtraData { get; set; }

		public Vector3 CapsuleStart
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 CapsuleEnd
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public float RadiusStart
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float RadiusEnd
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float RadiusInnerStart
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float RadiusInnerEnd
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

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

		public void UpdateEnvelopeData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public TranslateEnvelopeCommand()
		{
		}

		public TranslateEnvelopeCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex)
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
