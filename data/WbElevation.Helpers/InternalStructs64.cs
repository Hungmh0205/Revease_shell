using System.Runtime.InteropServices;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace WbElevation.Helpers;

public class InternalStructs64
{
	public struct PROCESS_BASIC_INFORMATION64
	{
		public int ExitStatus;

		public ulong PebBaseAddress;

		public ulong AffinityMask;

		public uint BasePriority;

		public ulong UniqueProcessId;

		public ulong InheritedFromUniqueProcessId;
	}

	public struct LIST_ENTRY64
	{
		public ulong Flink;

		public ulong Blink;
	}

	public struct PEB_LDR_DATA64
	{
		public uint Length;

		public bool Initialized;

		public ulong SsHandle;

		public LIST_ENTRY64 InLoadOrderModuleList;

		public LIST_ENTRY64 InMemoryOrderModuleList;

		public LIST_ENTRY64 InInitializationOrderModuleList;

		public ulong EntryInProgress;

		public bool ShutdownInProgress;

		public ulong ShutdownThreadId;
	}

	public struct UNICODE_STRING64
	{
		public ushort Length;

		public ushort MaximumLength;

		public ulong Buffer;
	}

	public struct STRING64
	{
		public ushort Length;

		public ushort MaximumLength;

		public ulong Buffer;
	}

	public struct LDR_DATA_TABLE_ENTRY64_SNAP
	{
		public LIST_ENTRY64 InLoadOrderLinks;

		public LIST_ENTRY64 InMemoryOrderLinks;

		public LIST_ENTRY64 InInitializationOrderLinks;

		public ulong DllBase;

		public ulong EntryPoint;

		public uint SizeOfImage;

		public UNICODE_STRING64 FullDllName;

		public UNICODE_STRING64 BaseDllName;
	}

	public struct IMAGE_OPTIONAL_HEADER64
	{
		public ushort Magic;

		public byte MajorLinkerVersion;

		public byte MinorLinkerVersion;

		public uint SizeOfCode;

		public uint SizeOfInitializedData;

		public uint SizeOfUninitializedData;

		public uint AddressOfEntryPoint;

		public uint BaseOfCode;

		public ulong ImageBase;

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

		public ulong SizeOfStackReserve;

		public ulong SizeOfStackCommit;

		public ulong SizeOfHeapReserve;

		public ulong SizeOfHeapCommit;

		public uint LoaderFlags;

		public uint NumberOfRvaAndSizes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public InternalStructs.IMAGE_DATA_DIRECTORY[] DataDirectory;
	}

	public struct IMAGE_NT_HEADERS64
	{
		public uint Signature;

		public InternalStructs.IMAGE_FILE_HEADER FileHeader;

		public IMAGE_OPTIONAL_HEADER64 OptionalHeader;
	}

	public struct _RTL_DRIVE_LETTER_CURDIR
	{
		public ushort Flags;

		public ushort Length;

		public int TimeStamp;

		public STRING64 DosPath;
	}

	public struct _CURDIR
	{
		public UNICODE_STRING64 DosPath;

		public ulong Handle;
	}

	public struct RTL_USER_PROCESS_PARAMETERS64
	{
		public uint MaximumLength;

		public uint Length;

		public uint Flags;

		public uint DebugFlags;

		public ulong ConsoleHandle;

		public uint ConsoleFlags;

		public ulong StandardInput;

		public ulong StandardOutput;

		public ulong StandardError;

		public _CURDIR CurrentDirectory;

		public UNICODE_STRING64 DllPath;

		public UNICODE_STRING64 ImagePathName;

		public UNICODE_STRING64 CommandLine;

		public ulong Environment;

		public uint StartingX;

		public uint StartingY;

		public uint CountX;

		public uint CountY;

		public uint CountCharsX;

		public uint CountCharsY;

		public uint FillAttribute;

		public uint WindowFlags;

		public uint ShowWindowFlags;

		public UNICODE_STRING64 WindowTitle;

		public UNICODE_STRING64 DesktopInfo;

		public UNICODE_STRING64 ShellInfo;

		public UNICODE_STRING64 RuntimeData;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public _RTL_DRIVE_LETTER_CURDIR[] CurrentDirectores;

		public ulong EnvironmentSize;

		public ulong EnvironmentVersion;

		public ulong PackageDependencyData;

		public uint ProcessGroupId;

		public uint LoaderThreads;

		public UNICODE_STRING64 RedirectionDllName;

		public UNICODE_STRING64 HeapPartitionName;

		public ulong DefaultThreadpoolCpuSetMasks;

		public uint DefaultThreadpoolCpuSetMaskCount;

		public uint DefaultThreadpoolThreadMaximum;
	}

	public struct CLIENT_ID64
	{
		public ulong UniqueProcess;

		public ulong UniqueThread;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class THREAD_BASIC_INFORMATION64
	{
		public uint ExitStatus;

		public ulong TebBaseAddress;

		public CLIENT_ID64 ClientId;

		public ulong AffinityMask;

		public int Priority;

		public int BasePriority;

		internal static THREAD_BASIC_INFORMATION64 a0xq8ooBXZQx54yK9cx;

		public THREAD_BASIC_INFORMATION64()
		{
			jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
			iXr3lcofn9BCJNLA3ex();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bce4b204c5eb439e85306ab3613964ca == 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		internal static void iXr3lcofn9BCJNLA3ex()
		{
			XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		}

		internal static bool gUNnCIojUkR3WqTLD6Z()
		{
			return a0xq8ooBXZQx54yK9cx == null;
		}

		internal static THREAD_BASIC_INFORMATION64 pWuEmIoYSjO9SoFB5QV()
		{
			return a0xq8ooBXZQx54yK9cx;
		}
	}

	private static InternalStructs64 QNQEcmUkZ6SCRD73nxZ;

	public static ulong GetLdr64(ulong addr)
	{
		return addr + 24;
	}

	public static ulong GetRTL64(ulong addr)
	{
		return addr + 32;
	}

	public InternalStructs64()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a849996e41fa467d89f39224cc60ea65 == 0)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	internal static bool iOcfU7UPZ9rIqYUaSnG()
	{
		return QNQEcmUkZ6SCRD73nxZ == null;
	}

	internal static InternalStructs64 R3agwqUVY4sV9qbbiIm()
	{
		return QNQEcmUkZ6SCRD73nxZ;
	}
}
