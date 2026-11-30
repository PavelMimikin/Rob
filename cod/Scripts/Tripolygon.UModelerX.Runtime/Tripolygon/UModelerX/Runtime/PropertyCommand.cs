using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class PropertyCommand : UMXCommand
	{
		[SerializeField]
		private string propertyTypeName;

		[SerializeField]
		private string oldValue;

		[SerializeField]
		private string newValue;

		[SerializeField]
		private Object oldObject;

		[SerializeField]
		private Object newObject;

		[ValidationNotNull]
		public Type PropertyType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[ValidationString(AllowEmpty = false)]
		[field: SerializeField]
		public string PropertyName { get; set; }

		public object OldValue { get; set; }

		public object NewValue { get; set; }

		public virtual void UpdateValue(object newValue)
		{
		}

		protected abstract object GetValue();

		protected abstract void SetValue(object value);

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected override void OnAfterDeserialize()
		{
		}

		protected override void OnBeforeSerialize()
		{
		}

		protected override void OnValidate()
		{
		}
	}
}
