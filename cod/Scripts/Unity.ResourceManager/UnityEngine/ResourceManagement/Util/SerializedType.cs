using System;
using System.Runtime.CompilerServices;
using UnityEngine.Serialization;

namespace UnityEngine.ResourceManagement.Util
{
	[Serializable]
	public struct SerializedType
	{
		[FormerlySerializedAs("m_assemblyName")]
		[SerializeField]
		private string m_AssemblyName;

		[FormerlySerializedAs("m_className")]
		[SerializeField]
		private string m_ClassName;

		private Type m_CachedType;

		public string AssemblyName
		{
			get
			{
				return null;
			}
		}

		public string ClassName
		{
			get
			{
				return null;
			}
		}

		public Type Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool ValueChanged
		{
			[IsReadOnly]
			get;
			set; }

		public override string ToString()
		{
			return null;
		}
	}
}
