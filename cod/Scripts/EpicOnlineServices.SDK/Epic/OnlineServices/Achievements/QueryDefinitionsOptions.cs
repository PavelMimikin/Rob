using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct QueryDefinitionsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId EpicUserId_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] HiddenAchievementIds_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }
	}
}
