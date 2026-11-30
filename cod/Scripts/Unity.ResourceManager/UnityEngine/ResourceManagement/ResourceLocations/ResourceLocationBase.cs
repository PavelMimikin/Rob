using System;
using System.Collections.Generic;

namespace UnityEngine.ResourceManagement.ResourceLocations
{
	public class ResourceLocationBase : IResourceLocation
	{
		private string m_Name;

		private string m_Id;

		private string m_ProviderId;

		private object m_Data;

		private int m_DependencyHashCode;

		private int m_HashCode;

		private Type m_Type;

		private List<IResourceLocation> m_Dependencies;

		private string m_PrimaryKey;

		public string InternalId
		{
			get
			{
				return null;
			}
		}

		public string ProviderId
		{
			get
			{
				return null;
			}
		}

		public IList<IResourceLocation> Dependencies
		{
			get
			{
				return null;
			}
		}

		public bool HasDependencies
		{
			get
			{
				return false;
			}
		}

		public object Data
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string PrimaryKey
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int DependencyHashCode
		{
			get
			{
				return 0;
			}
		}

		public Type ResourceType
		{
			get
			{
				return null;
			}
		}

		public int Hash(Type t)
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		public ResourceLocationBase(string name, string id, string providerId, Type t, params IResourceLocation[] dependencies)
		{
		}

		public void ComputeDependencyHash()
		{
		}
	}
}
