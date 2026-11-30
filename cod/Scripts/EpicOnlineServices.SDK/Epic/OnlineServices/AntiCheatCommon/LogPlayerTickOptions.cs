using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerTickOptions
	{
		public IntPtr PlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? PlayerPosition
		{
			[IsReadOnly]
			get;
			set; }

		public Quat? PlayerViewRotation
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsPlayerViewZoomed
		{
			[IsReadOnly]
			get;
			set; }

		public float PlayerHealth
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonPlayerMovementState PlayerMovementState
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? PlayerViewPosition
		{
			[IsReadOnly]
			get;
			set; }
	}
}
