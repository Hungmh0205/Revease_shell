using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace QRyRjKZsbNmtXFfwZ1i;

internal class Dss7B5Z9avdO3QmTXjC
{
	private static Dss7B5Z9avdO3QmTXjC Dmmvn0UbJHwEvllGq3R;

	private static bool IJlZafTDOU(string P_0, string[] P_1)
	{
		for (int i = 0; i < P_1.Length; i++)
		{
			while (true)
			{
				IL_00c0:
				string text = P_1[i];
				int num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 == 0)
				{
					num = 0;
				}
				while (true)
				{
					switch (num)
					{
					case 3:
						return false;
					case 2:
						break;
					case 4:
						goto end_IL_00a8;
					default:
						if (P_0.ToLower().Contains((string)V4eI1lUvk6E5C6dKGeQ(text)))
						{
							num = 2;
							continue;
						}
						goto case 3;
					case 1:
						goto IL_00c0;
					}
					break;
				}
				break;
			}
			continue;
			end_IL_00a8:
			break;
		}
		return true;
	}

	public static string[] GQ1ZllX4He()
	{
		HashSet<string> hashSet = new HashSet<string>();
		string[] array = new string[2] { "SOFTWARE\\Clients\\StartMenuInternet", "SOFTWARE\\WOW6432Node\\Clients\\StartMenuInternet" };
		int num = 6;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bed5d4f0a03148a6a1267041c003d632 == 0)
		{
			num = 6;
		}
		int num4 = default(int);
		string[] array2 = default(string[]);
		int num2 = default(int);
		RegistryKey registryKey2 = default(RegistryKey);
		int num6 = default(int);
		RegistryKey[] array3 = default(RegistryKey[]);
		while (true)
		{
			switch (num)
			{
			case 2:
				num4++;
				goto IL_009d;
			default:
			{
				string name = array2[num2];
				try
				{
					RegistryKey registryKey = registryKey2.OpenSubKey(name);
					try
					{
						if (registryKey != null)
						{
							string[] array4 = (string[])RCprupU917R3pOnachL(registryKey);
							int num5 = 3;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ff5c481ae87346fba6b550c5b47b2d40 != 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								case 3:
									num6 = 0;
									goto case 1;
								case 1:
									if (num6 >= array4.Length)
									{
										goto end_IL_0143;
									}
									goto default;
								case 2:
									break;
								default:
								{
									string name2 = array4[num6];
									try
									{
										RegistryKey registryKey3 = registryKey.OpenSubKey(name2);
										int num7 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_95cdf70b94d54ad281e1bb9345539ee3 == 0)
										{
											num7 = 0;
										}
										switch (num7)
										{
										default:
											{
												try
												{
													if (registryKey3 == null)
													{
														goto IL_0307;
													}
													object obj = NwjPTpUsO44yCVmUJjt(registryKey3, "shell\\open\\command");
													goto IL_031e;
													IL_0307:
													obj = null;
													goto IL_031e;
													IL_031e:
													RegistryKey registryKey4 = (RegistryKey)obj;
													int num8 = 0;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9c609351723746c3acf0c81bb30a638d != 0)
													{
														num8 = 0;
													}
													switch (num8)
													{
													default:
														try
														{
															if (registryKey4 == null)
															{
																goto end_IL_018c;
															}
															string text = registryKey4.GetValue(null) as string;
															if (UW9YmJUaygJ1acbMN5x(text) || text.Contains("iexplore.exe"))
															{
																goto end_IL_018c;
															}
															int num9 = 0;
															if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8a169cd933d7455b80de4a451953602a != 0)
															{
																num9 = 0;
															}
															while (true)
															{
																switch (num9)
																{
																case 2:
																	hashSet.Add(text);
																	num9 = 1;
																	if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_81c45de01cdf4248b3316a1b18e0a4cd == 0)
																	{
																		num9 = 1;
																	}
																	continue;
																default:
																	text = (string)fkc0coUljZHpmKJHuwo(text, new char[1] { '"' });
																	num9 = 2;
																	continue;
																case 1:
																	break;
																}
																break;
															}
														}
														finally
														{
															if (registryKey4 != null)
															{
																HFOtwvUHVAlLkCKPHwm(registryKey4);
																int num10 = 0;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 != 0)
																{
																	num10 = 0;
																}
																switch (num10)
																{
																case 0:
																	break;
																}
															}
														}
														goto end_IL_019b;
													case 1:
														break;
													}
													goto IL_0307;
													end_IL_019b:;
												}
												finally
												{
													if (registryKey3 != null)
													{
														HFOtwvUHVAlLkCKPHwm(registryKey3);
													}
												}
												break;
											}
											end_IL_018c:
											break;
										}
									}
									catch
									{
									}
									break;
								}
								}
								num6++;
								num5 = 1;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_93767795ab8c4dca9bcf8000910a7fcd == 0)
								{
									num5 = 1;
								}
								continue;
								end_IL_0143:
								break;
							}
						}
					}
					finally
					{
						if (registryKey != null)
						{
							((IDisposable)registryKey).Dispose();
							int num11 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
							{
								num11 = 0;
							}
							switch (num11)
							{
							case 0:
								break;
							}
						}
					}
				}
				catch
				{
				}
				goto case 1;
			}
			case 7:
				if (num2 >= array2.Length)
				{
					num = 2;
					break;
				}
				goto default;
			case 6:
				array3 = new RegistryKey[2]
				{
					Registry.LocalMachine,
					Registry.CurrentUser
				};
				num4 = 0;
				goto IL_009d;
			case 3:
				registryKey2 = array3[num4];
				num = 4;
				break;
			case 5:
			{
				num2 = 0;
				int num3 = 7;
				num = num3;
				break;
			}
			case 1:
				num2++;
				goto case 7;
			case 4:
				{
					array2 = array;
					num = 5;
					break;
				}
				IL_009d:
				if (num4 >= array3.Length)
				{
					return hashSet.ToArray();
				}
				goto case 3;
			}
		}
	}

	public static string k3kZHNsvhc(string[] P_0, string[] P_1)
	{
		int num = 2;
		int num2 = num;
		string text = default(string);
		int num3 = default(int);
		string[] array = default(string[]);
		while (true)
		{
			switch (num2)
			{
			case 4:
				if (jdWpZeU6XfIKFgpVYHu(text, P_1))
				{
					return text;
				}
				num3++;
				break;
			case 1:
				return null;
			case 2:
				if (P_0.Length != 0)
				{
					array = P_0;
					num3 = 0;
					num2 = 3;
					continue;
				}
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb == 0)
				{
					num2 = 1;
				}
				continue;
			default:
				return null;
			case 3:
				break;
			}
			if (num3 < array.Length)
			{
				text = array[num3];
				num2 = 4;
				continue;
			}
			num2 = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_27a6a3fb0bf64e18ad26214cc5bd5cbf == 0)
			{
				num2 = 0;
			}
		}
	}

	public static string[] ur9Z6EsE5w(string P_0)
	{
		string text = P_0.ToLower();
		if (!text.Contains("chrome"))
		{
			if (!text.Contains("edge"))
			{
				if (text.Contains("brave"))
				{
					return new string[2] { "BraveSoftware", "brave" };
				}
				int num = 3;
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 2:
						break;
					case 1:
						if (!text.Contains("opera gx"))
						{
							num2 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a995d4a8af804d3bb6e94cbf8f5e7cc3 == 0)
							{
								num2 = 0;
							}
							continue;
						}
						goto case 4;
					case 3:
						if (!text.Contains("opera"))
						{
							num2 = 1;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 == 0)
							{
								num2 = 0;
							}
							continue;
						}
						goto case 4;
					case 4:
						return new string[1] { "opera" };
					default:
						return null;
					}
					break;
				}
			}
			return new string[2] { "microsoft", "edge" };
		}
		return new string[2] { "google", "chrome" };
	}

	public Dss7B5Z9avdO3QmTXjC()
	{
		sgtQbLU2It6xeCtFMjK();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1993f40a493941008e506d6c636c328a != 0)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	internal static object V4eI1lUvk6E5C6dKGeQ(object P_0)
	{
		return ((string)P_0).ToLower();
	}

	internal static bool tjiJpjUcIGPCNjvi3gg()
	{
		return Dmmvn0UbJHwEvllGq3R == null;
	}

	internal static Dss7B5Z9avdO3QmTXjC fskB6eU7ZUwuvPk85DZ()
	{
		return Dmmvn0UbJHwEvllGq3R;
	}

	internal static object RCprupU917R3pOnachL(object P_0)
	{
		return ((RegistryKey)P_0).GetSubKeyNames();
	}

	internal static object NwjPTpUsO44yCVmUJjt(object P_0, object P_1)
	{
		return ((RegistryKey)P_0).OpenSubKey((string)P_1);
	}

	internal static bool UW9YmJUaygJ1acbMN5x(object P_0)
	{
		return string.IsNullOrEmpty((string?)P_0);
	}

	internal static object fkc0coUljZHpmKJHuwo(object P_0, object P_1)
	{
		return ((string)P_0).Trim((char[]?)P_1);
	}

	internal static void HFOtwvUHVAlLkCKPHwm(object P_0)
	{
		((IDisposable)P_0).Dispose();
	}

	internal static bool jdWpZeU6XfIKFgpVYHu(object P_0, object P_1)
	{
		return IJlZafTDOU((string)P_0, (string[])P_1);
	}

	internal static void sgtQbLU2It6xeCtFMjK()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
	}
}
