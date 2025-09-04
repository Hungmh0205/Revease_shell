using System;
using System.Runtime.InteropServices;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace WbElevation.Helpers;

public static class InternalStructs
{
	public enum PROCESSINFOCLASS
	{
		ProcessBasicInformation,
		ProcessQuotaLimits,
		ProcessIoCounters,
		ProcessVmCounters,
		ProcessTimes,
		ProcessBasePriority,
		ProcessRaisePriority,
		ProcessDebugPort,
		ProcessExceptionPort,
		ProcessAccessToken,
		ProcessLdtInformation,
		ProcessLdtSize,
		ProcessDefaultHardErrorMode,
		ProcessIoPortHandlers,
		ProcessPooledUsageAndLimits,
		ProcessWorkingSetWatch,
		ProcessUserModeIOPL,
		ProcessEnableAlignmentFaultFixup,
		ProcessPriorityClass,
		ProcessWx86Information,
		ProcessHandleCount,
		ProcessAffinityMask,
		ProcessPriorityBoost,
		ProcessDeviceMap,
		ProcessSessionInformation,
		ProcessForegroundInformation,
		ProcessWow64Information,
		ProcessImageFileName,
		ProcessLUIDDeviceMapsEnabled,
		ProcessBreakOnTermination,
		ProcessDebugObjectHandle,
		ProcessDebugFlags,
		ProcessHandleTracing,
		ProcessIoPriority,
		ProcessExecuteFlags,
		ProcessResourceManagement,
		ProcessCookie,
		ProcessImageInformation,
		ProcessCycleTime,
		ProcessPagePriority,
		ProcessInstrumentationCallback,
		ProcessThreadStackAllocation,
		ProcessWorkingSetWatchEx,
		ProcessImageFileNameWin32,
		ProcessImageFileMapping,
		ProcessAffinityUpdateMode,
		ProcessMemoryAllocationMode,
		ProcessGroupInformation,
		ProcessTokenVirtualizationEnabled,
		ProcessConsoleHostProcess,
		ProcessWindowInformation,
		ProcessHandleInformation,
		ProcessMitigationPolicy,
		ProcessDynamicFunctionTableInformation,
		ProcessHandleCheckingMode,
		ProcessKeepAliveCount,
		ProcessRevokeFileHandles,
		ProcessWorkingSetControl,
		ProcessHandleTable,
		ProcessCheckStackExtentsMode,
		ProcessCommandLineInformation,
		ProcessProtectionInformation,
		ProcessMemoryExhaustion,
		ProcessFaultInformation,
		ProcessTelemetryIdInformation,
		ProcessCommitReleaseInformation,
		ProcessDefaultCpuSetsInformation,
		ProcessAllowedCpuSetsInformation,
		ProcessSubsystemProcess,
		ProcessJobMemoryInformation,
		ProcessInPrivate,
		ProcessRaiseUMExceptionOnInvalidHandleClose,
		ProcessIumChallengeResponse,
		ProcessChildProcessInformation,
		ProcessHighGraphicsPriorityInformation,
		ProcessSubsystemInformation,
		ProcessEnergyValues,
		ProcessActivityThrottleState,
		ProcessActivityThrottlePolicy,
		ProcessWin32kSyscallFilterInformation,
		ProcessDisableSystemAllowedCpuSets,
		ProcessWakeInformation,
		ProcessEnergyTrackingState,
		ProcessManageWritesToExecutableMemory,
		ProcessCaptureTrustletLiveDump,
		ProcessTelemetryCoverage,
		ProcessEnclaveInformation,
		ProcessEnableReadWriteVmLogging,
		ProcessUptimeInformation,
		ProcessImageSection,
		ProcessDebugAuthInformation,
		ProcessSystemResourceManagement,
		ProcessSequenceNumber,
		ProcessLoaderDetour,
		ProcessSecurityDomainInformation,
		ProcessCombineSecurityDomainsInformation,
		ProcessEnableLogging,
		ProcessLeapSecondInformation,
		ProcessFiberShadowStackAllocation,
		ProcessFreeFiberShadowStackAllocation,
		MaxProcessInfoClass
	}

	public enum THREADINFOCLASS : uint
	{
		ThreadBasicInformation,
		ThreadTimes,
		ThreadPriority,
		ThreadBasePriority,
		ThreadAffinityMask,
		ThreadImpersonationToken,
		ThreadDescriptorTableEntry,
		ThreadEnableAlignmentFaultFixup,
		ThreadEventPair_Reusable,
		ThreadQuerySetWin32StartAddress,
		ThreadZeroTlsCell,
		ThreadPerformanceCount,
		ThreadAmILastThread,
		ThreadIdealProcessor,
		ThreadPriorityBoost,
		ThreadSetTlsArrayAddress,
		ThreadIsIoPending,
		ThreadHideFromDebugger,
		ThreadBreakOnTermination,
		MaxThreadInfoClass
	}

	public struct UINTRESULT
	{
		public uint Value;
	}

	public struct USHORTRESULT
	{
		public ushort Value;
	}

	public struct ULONGRESULT
	{
		public ulong Value;
	}

	public struct IMAGE_FILE_HEADER
	{
		public ushort Machine;

		public ushort NumberOfSections;

		public uint TimeDateStamp;

		public uint PointerToSymbolTable;

		public uint NumberOfSymbols;

		public ushort SizeOfOptionalHeader;

		public ushort Characteristics;
	}

	public struct IMAGE_DATA_DIRECTORY
	{
		public uint VirtualAddress;

		public uint Size;
	}

	public struct IMAGE_DOS_HEADER
	{
		public ushort e_magic;

		public ushort e_cblp;

		public ushort e_cp;

		public ushort e_crlc;

		public ushort e_cparhdr;

		public ushort e_minalloc;

		public ushort e_maxalloc;

		public ushort e_ss;

		public ushort e_sp;

		public ushort e_csum;

		public ushort e_ip;

		public ushort e_cs;

		public ushort e_lfarlc;

		public ushort e_ovno;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public ushort[] e_res;

		public ushort e_oemid;

		public ushort e_oeminfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
		public ushort[] e_res2;

		public int e_lfanew;
	}

	public struct IMAGE_EXPORT_DIRECTORY
	{
		public uint Characteristics;

		public uint TimeDateStamp;

		public ushort MajorVersion;

		public ushort MinorVersion;

		public uint Name;

		public uint Base;

		public uint NumberOfFunctions;

		public uint NumberOfNames;

		public uint AddressOfFunctions;

		public uint AddressOfNames;

		public uint AddressOfNameOrdinals;
	}

	public struct PROCESS_BASIC_INFORMATION
	{
		public int ExitStatus;

		public IntPtr PebBaseAddress;

		public UIntPtr AffinityMask;

		public uint BasePriority;

		public UIntPtr UniqueProcessId;

		public UIntPtr InheritedFromUniqueProcessId;
	}

	public struct FILETIME
	{
		public uint dwLowDateTime;

		public uint dwHighDateTime;
	}

	public struct RM_UNIQUE_PROCESS
	{
		public uint dwProcessId;

		public FILETIME ProcessStartTime;
	}

	public enum RM_APP_TYPE
	{
		RmUnknownApp = 0,
		RmMainWindow = 1,
		RmOtherWindow = 2,
		RmService = 3,
		RmExplorer = 4,
		RmConsole = 5,
		RmCritical = 1000
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct RM_PROCESS_INFO
	{
		public RM_UNIQUE_PROCESS Process;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strAppName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strServiceShortName;

		public RM_APP_TYPE ApplicationType;

		public uint AppStatus;

		public uint TSSessionId;

		[MarshalAs(UnmanagedType.Bool)]
		public bool bRestartable;
	}

	public struct CLIENT_ID
	{
		public IntPtr UniqueProcess;

		public IntPtr UniqueThread;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class THREAD_BASIC_INFORMATION
	{
		public uint ExitStatus;

		public IntPtr TebBaseAddress;

		public CLIENT_ID ClientId;

		public UIntPtr AffinityMask;

		public int Priority;

		public int BasePriority;

		internal static THREAD_BASIC_INFORMATION OPxhwurAYWTvkblro1d;

		public THREAD_BASIC_INFORMATION()
		{
			jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
			jmVnMTrzNLOwYm1SYgv();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 != 0)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				break;
			}
		}

		internal static void jmVnMTrzNLOwYm1SYgv()
		{
			XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		}

		internal static bool SLDxCCrtds8SCio2oRy()
		{
			return OPxhwurAYWTvkblro1d == null;
		}

		internal static THREAD_BASIC_INFORMATION ruVYp1rn2h2R0oEy5Gc()
		{
			return OPxhwurAYWTvkblro1d;
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct STARTUPINFOW
	{
		public uint cb;

		public string lpReserved;

		public string lpDesktop;

		public string lpTitle;

		public uint dwX;

		public uint dwY;

		public uint dwXSize;

		public uint dwYSize;

		public uint dwXCountChars;

		public uint dwYCountChars;

		public uint dwFillAttribute;

		public uint dwFlags;

		public ushort wShowWindow;

		public ushort cbReserved2;

		public IntPtr lpReserved2;

		public IntPtr hStdInput;

		public IntPtr hStdOutput;

		public IntPtr hStdError;
	}

	public struct PROCESS_INFORMATION
	{
		public IntPtr hProcess;

		public IntPtr hThread;

		public uint dwProcessId;

		public uint dwThreadId;
	}

	public enum DESKTOP_ACCESS : uint
	{
		DESKTOP_NONE = 0u,
		DESKTOP_READOBJECTS = 1u,
		DESKTOP_CREATEWINDOW = 2u,
		DESKTOP_CREATEMENU = 4u,
		DESKTOP_HOOKCONTROL = 8u,
		DESKTOP_JOURNALRECORD = 16u,
		DESKTOP_JOURNALPLAYBACK = 32u,
		DESKTOP_ENUMERATE = 64u,
		DESKTOP_WRITEOBJECTS = 128u,
		DESKTOP_SWITCHDESKTOP = 256u,
		GENERIC_ALL = 511u
	}

	public const int CCH_RM_MAX_APP_NAME = 255;

	public const int CCH_RM_MAX_SVC_NAME = 63;
}
