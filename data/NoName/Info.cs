using System;
using System.IO;
using System.Management;
using System.Text;

namespace NoName;

public static class Info
{
	private static Info q21x5iLm17RMZMh6NTG;

	public static void CollectInfo(string logDir)
	{
		StreamWriter streamWriter = new StreamWriter((string)MqDa4XLIsoo9cWwDdHp(logDir, "info.txt"), append: false, Encoding.UTF8);
		try
		{
			Ld9vSMLQv6IgiVlPUua(streamWriter);
		}
		finally
		{
			if (streamWriter != null)
			{
				WaIx8KLA0x17YlYya8x(streamWriter);
			}
		}
	}

	public static void CollectInfoToStream(StreamWriter writer)
	{
		writer.WriteLine("System Information:");
		kkxMuhLtyHq6raYGlJi(writer, "OS: " + tleOY6Yfu());
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_770875ab22ca47e1bd74b127ce8b1f0d != 0)
		{
			num = 0;
		}
		while (true)
		{
			switch (num)
			{
			case 1:
				writer.WriteLine("User Name: " + (string?)Pu0XKfLnxXZEq1tOyaT());
				kkxMuhLtyHq6raYGlJi(writer, k4GeyjLzIBqcwnY17gH("Current Directory: ", Environment.CurrentDirectory));
				return;
			}
			writer.WriteLine("Machine Name: " + Environment.MachineName);
			num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_938cb90b2e4f4c8b886168c43f551b4d == 0)
			{
				num = 1;
			}
		}
	}

	private static string tleOY6Yfu()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		string result = default(string);
		try
		{
			ManagementObjectSearcher val = new ManagementObjectSearcher("SELECT Caption, Version FROM Win32_OperatingSystem");
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7eea5fea1c65484982e26d7f6a0ceb69 != 0)
			{
				num = 0;
			}
			switch (num)
			{
			default:
				{
					try
					{
						ManagementObjectEnumerator enumerator = val.Get().GetEnumerator();
						try
						{
							string text = default(string);
							while (V6XkFTGZ2xoChGwTrpn(enumerator))
							{
								object obj = DPdw1PGNrIXwyXri9BV((object)(ManagementObject)DifNVdGJCipVGu1GESU(enumerator), "Caption");
								int num2;
								if (obj == null)
								{
									num2 = 3;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 != 0)
									{
										num2 = 0;
									}
									goto IL_0088;
								}
								object obj2 = obj.ToString();
								goto IL_0134;
								IL_0088:
								while (true)
								{
									switch (num2)
									{
									case 1:
										break;
									case 4:
										goto IL_00c5;
									default:
										if (text.StartsWith("Microsoft ", StringComparison.OrdinalIgnoreCase))
										{
											text = text.Substring(10);
										}
										result = text ?? "";
										num2 = 1;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ece50d7fbdd040d6a2ef88bc8e2c63c9 == 0)
										{
											num2 = 1;
										}
										continue;
									case 3:
										goto IL_0129;
									case 2:
										goto IL_015a;
									}
									break;
								}
								goto end_IL_0045;
								IL_015a:
								obj2 = "Unknown";
								goto IL_015f;
								IL_0129:
								obj2 = null;
								goto IL_0134;
								IL_015f:
								text = (string)obj2;
								num2 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 == 0)
								{
									num2 = 0;
								}
								goto IL_0088;
								IL_0134:
								if (obj2 == null)
								{
									num2 = 2;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d67157295db84c6c94f75787d834ce18 == 0)
									{
										num2 = 2;
									}
									goto IL_0088;
								}
								goto IL_015f;
								IL_00c5:;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								((IDisposable)enumerator).Dispose();
								int num3 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b35f1401443a4a88ad814dd0a9ee33c8 == 0)
								{
									num3 = 0;
								}
								switch (num3)
								{
								case 0:
									break;
								}
							}
						}
					}
					finally
					{
						if (val != null)
						{
							((IDisposable)val).Dispose();
							int num4 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9c609351723746c3acf0c81bb30a638d == 0)
							{
								num4 = 0;
							}
							switch (num4)
							{
							case 0:
								break;
							}
						}
					}
					goto end_IL_0016;
				}
				end_IL_0045:
				break;
			}
			goto IL_0012;
			end_IL_0016:;
		}
		catch (Exception ex)
		{
			result = (string)k4GeyjLzIBqcwnY17gH("Error retrieving OS version: ", YfXOTtGuAoxSNQO4INh(ex));
			int num5 = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_833ce51a6cb04c33bf143f6377223088 != 0)
			{
				num5 = 0;
			}
			switch (num5)
			{
			}
			goto IL_0012;
		}
		return "Unknown Windows Version";
		IL_0012:
		return result;
	}

	internal static object MqDa4XLIsoo9cWwDdHp(object P_0, object P_1)
	{
		return Path.Combine((string)P_0, (string)P_1);
	}

	internal static void Ld9vSMLQv6IgiVlPUua(object P_0)
	{
		CollectInfoToStream((StreamWriter)P_0);
	}

	internal static void WaIx8KLA0x17YlYya8x(object P_0)
	{
		((IDisposable)P_0).Dispose();
	}

	internal static bool K4b9IQLglpEbcZ2p1WJ()
	{
		return q21x5iLm17RMZMh6NTG == null;
	}

	internal static Info AP7SSPLTh5xqXX4Ckvu()
	{
		return q21x5iLm17RMZMh6NTG;
	}

	internal static void kkxMuhLtyHq6raYGlJi(object P_0, object P_1)
	{
		((TextWriter)P_0).WriteLine((string?)P_1);
	}

	internal static object Pu0XKfLnxXZEq1tOyaT()
	{
		return Environment.UserName;
	}

	internal static object k4GeyjLzIBqcwnY17gH(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static object DifNVdGJCipVGu1GESU(object P_0)
	{
		return ((ManagementObjectEnumerator)P_0).Current;
	}

	internal static object DPdw1PGNrIXwyXri9BV(object P_0, object P_1)
	{
		return ((ManagementBaseObject)P_0)[(string)P_1];
	}

	internal static bool V6XkFTGZ2xoChGwTrpn(object P_0)
	{
		return ((ManagementObjectEnumerator)P_0).MoveNext();
	}

	internal static object YfXOTtGuAoxSNQO4INh(object P_0)
	{
		return ((Exception)P_0).Message;
	}
}
