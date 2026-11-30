using System.Collections.Generic;
using DevToDev.Core.Internal.Storages;

namespace DevToDev.Core.Internal.Domain.Models.ABTests
{
	internal sealed class RemoteConfigParameters : DbModel
	{
		public long ProjectId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long UserId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long RemoteVersion
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public IDictionary<string, object> Defaults
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IDictionary<string, object> Parameters
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsInvalidated
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
