using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct Definition
	{
		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Description
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LockedDisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LockedDescription
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String HiddenDescription
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CompletionDescription
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String UnlockedIconId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LockedIconId
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsHidden
		{
			[IsReadOnly]
			get;
			set; }

		public StatThresholds[] StatThresholds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
