using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct DefinitionV2
	{
		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String UnlockedDisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String UnlockedDescription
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

		public Utf8String FlavorText
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String UnlockedIconURL
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String LockedIconURL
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
