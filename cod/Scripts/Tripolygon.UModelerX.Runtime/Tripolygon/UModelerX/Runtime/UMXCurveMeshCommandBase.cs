using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class UMXCurveMeshCommandBase : UMXCommand, ICommandPrefabModel
	{
		[SerializeField]
		private UModelerXCurveMesh curveMeshComponent;

		[SerializeField]
		private int curveComponentInstanceID;

		[SerializeField]
		private int sceneHandleIndex;

		[ValidationNotNull]
		public UModelerXCurveMesh CurveMeshComponent
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UModelerXCurveMesh GetCurveMeshComponent()
		{
			return null;
		}

		protected override void OnPreExecute()
		{
		}

		protected override void OnPreUndo()
		{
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

		int ICommandPrefabModel.GetSceneHandleIndex()
		{
			return 0;
		}
	}
}
