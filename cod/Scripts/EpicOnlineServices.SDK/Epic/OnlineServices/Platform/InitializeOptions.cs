using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct InitializeOptions
	{
		public IntPtr AllocateMemoryFunction
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr ReallocateMemoryFunction
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr ReleaseMemoryFunction
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductVersion
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr Reserved
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr SystemInitializeOptions
		{
			[IsReadOnly]
			get;
			set; }

		public InitializeThreadAffinity? OverrideThreadAffinity
		{
			[IsReadOnly]
			get;
			set; }
	}
}
