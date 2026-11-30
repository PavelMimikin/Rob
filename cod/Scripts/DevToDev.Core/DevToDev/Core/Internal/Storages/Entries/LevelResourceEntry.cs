namespace DevToDev.Core.Internal.Storages.Entries
{
	internal class LevelResourceEntry : DbModel
	{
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

		public ResourceType Type
		{
			get
			{
				return ResourceType.Earned;
			}
			set
			{
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long Amount
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}
	}
}
