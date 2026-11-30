using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct ReportInputStateOptions
	{
		public InputStateButtonFlags ButtonDownFlags
		{
			[IsReadOnly]
			get;
			set; }

		public bool AcceptIsFaceButtonRight
		{
			[IsReadOnly]
			get;
			set; }

		public bool MouseButtonDown
		{
			[IsReadOnly]
			get;
			set; }

		public uint MousePosX
		{
			[IsReadOnly]
			get;
			set; }

		public uint MousePosY
		{
			[IsReadOnly]
			get;
			set; }

		public uint GamepadIndex
		{
			[IsReadOnly]
			get;
			set; }

		public float LeftStickX
		{
			[IsReadOnly]
			get;
			set; }

		public float LeftStickY
		{
			[IsReadOnly]
			get;
			set; }

		public float RightStickX
		{
			[IsReadOnly]
			get;
			set; }

		public float RightStickY
		{
			[IsReadOnly]
			get;
			set; }

		public float LeftTrigger
		{
			[IsReadOnly]
			get;
			set; }

		public float RightTrigger
		{
			[IsReadOnly]
			get;
			set; }
	}
}
