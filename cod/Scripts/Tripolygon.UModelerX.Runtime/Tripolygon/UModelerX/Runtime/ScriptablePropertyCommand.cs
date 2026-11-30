using System;
using System.Reflection;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class ScriptablePropertyCommand<T> : PropertyCommand where T : ScriptableObject
	{
		[ValidationNotNull]
		public T Target { get; set; }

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
