using System;
using System.Runtime.InteropServices;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace WbElevation.Helpers;

public class InternalStructs32
{
	public struct LIST_ENTRY32
	{
		public uint Flink;

		public uint Blink;
	}

	public struct PEB_LDR_DATA32
	{
		public uint Length;

		public bool Initialized;

		public uint SsHandle;

		public LIST_ENTRY32 InLoadOrderModuleList;

		public LIST_ENTRY32 InMemoryOrderModuleList;

		public LIST_ENTRY32 InInitializationOrderModuleList;

		public uint EntryInProgress;

		public bool ShutdownInProgress;

		public uint ShutdownThreadId;
	}

	public struct UNICODE_STRING32
	{
		public ushort Length;

		public ushort MaximumLength;

		public uint Buffer;
	}

	public struct LDR_DATA_TABLE_ENTRY32_SNAP
	{
		public LIST_ENTRY32 InLoadOrderLinks;

		public LIST_ENTRY32 InMemoryOrderLinks;

		public LIST_ENTRY32 InInitializationOrderLinks;

		public uint DllBase;

		public uint EntryPoint;

		public uint SizeOfImage;

		public UNICODE_STRING32 FullDllName;

		public UNICODE_STRING32 BaseDllName;
	}

	public struct IMAGE_OPTIONAL_HEADER32
	{
		public ushort Magic;

		public byte MajorLinkerVersion;

		public byte MinorLinkerVersion;

		public uint SizeOfCode;

		public uint SizeOfInitializedData;

		public uint SizeOfUninitializedData;

		public uint AddressOfEntryPoint;

		public uint BaseOfCode;

		public uint BaseOfData;

		public uint ImageBase;

		public uint SectionAlignment;

		public uint FileAlignment;

		public ushort MajorOperatingSystemVersion;

		public ushort MinorOperatingSystemVersion;

		public ushort MajorImageVersion;

		public ushort MinorImageVersion;

		public ushort MajorSubsystemVersion;

		public ushort MinorSubsystemVersion;

		public uint Win32VersionValue;

		public uint SizeOfImage;

		public uint SizeOfHeaders;

		public uint CheckSum;

		public ushort Subsystem;

		public ushort DllCharacteristics;

		public uint SizeOfStackReserve;

		public uint SizeOfStackCommit;

		public uint SizeOfHeapReserve;

		public uint SizeOfHeapCommit;

		public uint LoaderFlags;

		public uint NumberOfRvaAndSizes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public InternalStructs.IMAGE_DATA_DIRECTORY[] DataDirectory;
	}

	public struct IMAGE_NT_HEADERS32
	{
		public uint Signature;

		public InternalStructs.IMAGE_FILE_HEADER FileHeader;

		public IMAGE_OPTIONAL_HEADER32 OptionalHeader;
	}

	public struct STRING32
	{
		public ushort Length;

		public ushort MaximumLength;

		public uint Buffer;
	}

	public struct _RTL_DRIVE_LETTER_CURDIR32
	{
		public ushort Flags;

		public ushort Length;

		public int TimeStamp;

		public STRING32 DosPath;
	}

	public struct _CURDIR32
	{
		public UNICODE_STRING32 DosPath;

		public uint Handle;
	}

	public struct RTL_USER_PROCESS_PARAMETERS32
	{
		public uint MaximumLength;

		public uint Length;

		public uint Flags;

		public uint DebugFlags;

		public uint ConsoleHandle;

		public uint ConsoleFlags;

		public uint StandardInput;

		public uint StandardOutput;

		public uint StandardError;

		public _CURDIR32 CurrentDirectory;

		public UNICODE_STRING32 DllPath;

		public UNICODE_STRING32 ImagePathName;

		public UNICODE_STRING32 CommandLine;

		public uint Environment;

		public uint StartingX;

		public uint StartingY;

		public uint CountX;

		public uint CountY;

		public uint CountCharsX;

		public uint CountCharsY;

		public uint FillAttribute;

		public uint WindowFlags;

		public uint ShowWindowFlags;

		public UNICODE_STRING32 WindowTitle;

		public UNICODE_STRING32 DesktopInfo;

		public UNICODE_STRING32 ShellInfo;

		public UNICODE_STRING32 RuntimeData;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public _RTL_DRIVE_LETTER_CURDIR32[] CurrentDirectores;

		public uint EnvironmentSize;

		public uint EnvironmentVersion;

		public uint PackageDependencyData;

		public uint ProcessGroupId;

		public uint LoaderThreads;

		public UNICODE_STRING32 RedirectionDllName;

		public UNICODE_STRING32 HeapPartitionName;

		public uint DefaultThreadpoolCpuSetMasks;

		public uint DefaultThreadpoolCpuSetMaskCount;

		public uint DefaultThreadpoolThreadMaximum;
	}

	internal static InternalStructs32 JabM25UfRgmljKvUsZ8;

	public static IntPtr GetLdr32(IntPtr addr)
	{
		return addr + 12;
	}

	public static IntPtr GetRTL32(IntPtr addr)
	{
		return N2aee4U0fwZu0s3wprT(addr, 16);
	}

	public InternalStructs32()
	{
		PpVCkwUooeGRuTc42Vq();
		olv5hOUqvQwSfcrHFqo();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d2e4f6766501480998b4b9e928b1dfd6 == 0)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	internal static bool AlUPClU3f9fXWpoTCwa()
	{
		return JabM25UfRgmljKvUsZ8 == null;
	}

	internal static InternalStructs32 XisFEpUreA4HaikO0fX()
	{
		return JabM25UfRgmljKvUsZ8;
	}

	internal static IntPtr N2aee4U0fwZu0s3wprT(IntPtr P_0, int P_1)
	{
		return P_0 + P_1;
	}

	internal static void PpVCkwUooeGRuTc42Vq()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
	}

	internal static void olv5hOUqvQwSfcrHFqo()
	{
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
	}
}
