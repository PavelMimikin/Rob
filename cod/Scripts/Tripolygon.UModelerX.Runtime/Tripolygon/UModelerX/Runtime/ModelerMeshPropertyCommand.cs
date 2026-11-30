using System;
using System.Reflection;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public sealed class ModelerMeshPropertyCommand : PropertyCommand
	{
		[SerializeField]
		private UModelerXEditableMesh modelerMesh;

		[SerializeField]
		private int modelerMeshInstanceID;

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

		private PropertyInfo PropertyInfo
		{
			get
			{
				return null;
			}
		}

		protected override object GetValue()
		{
			return null;
		}

		protected override void SetValue(object value)
		{
		}
	}
}
