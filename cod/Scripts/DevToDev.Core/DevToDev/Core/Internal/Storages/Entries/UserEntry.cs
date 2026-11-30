namespace DevToDev.Core.Internal.Storages.Entries
{
	internal class UserEntry : DbModel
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

		public bool IsDefault
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsLevelResourcesSuspended
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long Level
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool Registered
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long LastForeground
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long LastBackground
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long DevtodevId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long CrossPlatformDevtodevId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public string CrossPlatformId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string PreviousCrossPlatformId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long SessionId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long DevtodevIdTimestamp
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool IsBalanceSent { get; set; }
	}
}
