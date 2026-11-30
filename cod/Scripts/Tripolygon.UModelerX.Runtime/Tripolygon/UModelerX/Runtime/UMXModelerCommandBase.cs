using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class UMXModelerCommandBase : UMXCommand, ICommandPrefabModel
	{
		[SerializeField]
		private UModelerXEditableMesh modelerMesh;

		[SerializeField]
		private int modelerMeshInstanceID;

		[SerializeField]
		private int sceneHandleIndex;

		[SerializeField]
		public bool undoRedoSelectObject;

		[SerializeField]
		private EdMeshBackup edMeshBackup;

		[field: SerializeField]
		public SourceMesh sourceMesh { get; set; }

		[ValidationNotNull]
		public UModelerXEditableMesh ModelerMesh
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Browsable(false)]
		public EdMeshBackup EdMeshBackup
		{
			get
			{
				return null;
			}
		}

		protected virtual bool ModelerRequired
		{
			get
			{
				return false;
			}
		}

		public virtual UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		public virtual EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected virtual EdMesh GetEdMesh()
		{
			return null;
		}

		public UModelerXEditableMesh GetModeler()
		{
			return null;
		}

		protected EdElemSelection GetSelection()
		{
			return null;
		}

		protected override void OnPreExecute()
		{
		}

		private void SourceMeshBackup()
		{
		}

		protected override void OnPreUndo()
		{
		}

		public virtual void BackupData()
		{
		}

		public virtual void RestoreData()
		{
		}

		public virtual bool Verify()
		{
			return false;
		}

		private void PreUndoRedo()
		{
		}

		protected override void OnPostExecute(UMXCommandContext commandContext)
		{
		}

		internal override void OnPostUndo()
		{
		}

		public virtual IUMXBuildObject GetBuildObject()
		{
			return null;
		}

		public virtual void EnqueueLateEdMeshBuilding()
		{
		}

		int ICommandPrefabModel.GetSceneHandleIndex()
		{
			return 0;
		}
	}
}
