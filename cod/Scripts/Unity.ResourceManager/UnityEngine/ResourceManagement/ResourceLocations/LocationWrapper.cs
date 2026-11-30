using System;
using System.Collections.Generic;

namespace UnityEngine.ResourceManagement.ResourceLocations
{
	internal class LocationWrapper : IResourceLocation
	{
		private IResourceLocation m_InternalLocation;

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

		public int DependencyHashCode
		{
			get
			{
				return 0;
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
		}

		public string PrimaryKey
		{
			get
			{
				return null;
			}
		}

		public Type ResourceType
		{
			get
			{
				return null;
			}
		}

		public LocationWrapper(IResourceLocation location)
		{
		}

		public int Hash(Type resultType)
		{
			return 0;
		}
	}
}
