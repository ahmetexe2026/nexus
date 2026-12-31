using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace Nexus;

internal static class NetUtil
{
	public static double Down;

	public static double Up;

	public static double TotalDown;

	public static double TotalUp;

	public static long LinkMbps = -1L;

	public static string Kind = "";

	public static string Adapter = "";

	public static string Ssid = "";

	public static string Radio = "";

	public static string Channel = "";

	public static int Signal = -1;

	public static double RxRate = -1.0;

	public static double PingMs = -1.0;

	public static double PingAvg = -1.0;

	public static double Jitter = -1.0;

	public static double LossPct = 0.0;

	public static readonly List<float> DownHist = new List<float>();

	private static long lastRx = -1L;

	private static long lastTx = -1L;

	private static string lastId = "";

	private static DateTime lastT = DateTime.MinValue;

	private static readonly List<double> pings = new List<double>();

	private static readonly object lk = new object();

	private static NetworkInterface picked;

	private static DateTime pickedAt = DateTime.MinValue;

	private static NetworkInterface Pick()
	{
		NetworkInterface result = null;
		long num = -1L;
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up)
				{
					continue;
				}
				NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
				if (networkInterfaceType == NetworkInterfaceType.Loopback || networkInterfaceType == NetworkInterfaceType.Tunnel)
				{
					continue;
				}
				string text = (networkInterface.Description + " " + networkInterface.Name).ToLowerInvariant();
				if (text.Contains("virtual") || text.Contains("vmware") || text.Contains("hyper-v") || text.Contains("vpn") || text.Contains("bluetooth") || text.Contains("loopback") || text.Contains("wan miniport"))
				{
					continue;
				}
				bool flag = false;
				try
				{
					foreach (GatewayIPAddressInformation gatewayAddress in networkInterface.GetIPProperties().GatewayAddresses)
					{
						if (gatewayAddress.Address != null && !gatewayAddress.Address.ToString().StartsWith("0."))
						{
							flag = true;
						}
					}
				}
				catch
				{
				}
				long num2 = (flag ? 1125899906842624L : 0);
				try
				{
					num2 += networkInterface.GetIPStatistics().BytesReceived & 0xFFFFFFFFFFL;
				}
				catch
				{
				}
				if (num2 > num)
				{
					num = num2;
					result = networkInterface;
				}
			}
		}
		catch
		{
		}
		return result;
	}

	public static void Sample()
	{
		NetworkInterface networkInterface = picked;
		bool flag = networkInterface == null || (DateTime.Now - pickedAt).TotalSeconds > 15.0;
		if (!flag)
		{
			try
			{
				flag = networkInterface.OperationalStatus != OperationalStatus.Up;
			}
			catch
			{
				flag = true;
			}
		}
		if (flag)
		{
			networkInterface = (picked = Pick());
			pickedAt = DateTime.Now;
		}
		DateTime now = DateTime.Now;
		lock (lk)
		{
			if (networkInterface == null)
			{
				Down = (Up = 0.0);
				Adapter = "";
				Kind = "Bağlantı yok";
				LinkMbps = -1L;
				lastRx = -1L;
				Push(0f);
				return;
			}
			long num = 0L;
			long num2 = 0L;
			try
			{
				IPInterfaceStatistics iPStatistics = networkInterface.GetIPStatistics();
				num = iPStatistics.BytesReceived;
				num2 = iPStatistics.BytesSent;
			}
			catch
			{
			}
			double totalSeconds = (now - lastT).TotalSeconds;
			if (lastRx >= 0 && networkInterface.Id == lastId && totalSeconds > 0.2 && num >= lastRx && num2 >= lastTx)
			{
				Down = (double)((num - lastRx) * 8) / totalSeconds;
				Up = (double)((num2 - lastTx) * 8) / totalSeconds;
				TotalDown += num - lastRx;
				TotalUp += num2 - lastTx;
			}
			lastRx = num;
			lastTx = num2;
			lastId = networkInterface.Id;
			lastT = now;
			Kind = ((networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) ? "Wi-Fi" : "Ethernet");
			Adapter = networkInterface.Description;
			try
			{
				LinkMbps = networkInterface.Speed / 1000000;
			}
			catch
			{
				LinkMbps = -1L;
			}
			Push((float)(Down / 1000000.0));
		}
	}

	private static void Push(float v)
	{
		lock (DownHist)
		{
			DownHist.Add(v);
			if (DownHist.Count > 60)
			{
				DownHist.RemoveAt(0);
			}
		}
	}

	public static void WifiInfo()
	{
		string text = U.Run("netsh.exe", "wlan show interfaces");
		string ssid = "";
		string radio = "";
		string channel = "";
		int signal = -1;
		double rxRate = -1.0;
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			string text3 = text2.Trim();
			int num = text3.IndexOf(':');
			if (num < 0)
			{
				continue;
			}
			string text4 = text3.Substring(0, num).Trim();
			string text5 = text3.Substring(num + 1).Trim();
			double result2;
			if (text4 == "SSID")
			{
				ssid = text5;
			}
			else if (text5.EndsWith("%"))
			{
				if (int.TryParse(text5.TrimEnd('%').Trim(), out var result))
				{
					signal = result;
				}
			}
			else if (text5.StartsWith("802.11"))
			{
				radio = text5;
			}
			else if (Regex.IsMatch(text4, "^(Channel|Kanal)$", RegexOptions.IgnoreCase))
			{
				channel = text5;
			}
			else if (Regex.IsMatch(text4, "(Receive|Alma).*Mbps", RegexOptions.IgnoreCase) && double.TryParse(text5.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out result2))
			{
				rxRate = result2;
			}
		}
		Ssid = ssid;
		Signal = signal;
		Radio = radio;
		Channel = channel;
		RxRate = rxRate;
	}

	private static double TcpRtt(string host, int port, int timeoutMs)
	{
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			Stopwatch stopwatch = Stopwatch.StartNew();
			IAsyncResult asyncResult = socket.BeginConnect(IPAddress.Parse(host), port, null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne(timeoutMs))
			{
				return -1.0;
			}
			socket.EndConnect(asyncResult);
			return Math.Max(1.0, Math.Round(stopwatch.Elapsed.TotalMilliseconds));
		}
		catch
		{
			return -1.0;
		}
	}

	public static void PingOnce()
	{
		double num = -1.0;
		try
		{
			using Ping ping = new Ping();
			PingReply pingReply = ping.Send("1.1.1.1", 1200);
			if (pingReply.Status == IPStatus.Success)
			{
				num = pingReply.RoundtripTime;
			}
		}
		catch
		{
		}
		if (num < 0.0)
		{
			num = TcpRtt("1.1.1.1", 443, 1200);
		}
		if (num < 0.0)
		{
			num = TcpRtt("8.8.8.8", 53, 1200);
		}
		lock (lk)
		{
			pings.Add(num);
			if (pings.Count > 30)
			{
				pings.RemoveAt(0);
			}
			int num2 = 0;
			int num3 = 0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = -1.0;
			int num7 = 0;
			foreach (double ping2 in pings)
			{
				double num8 = ping2;
				if (num8 < 0.0)
				{
					num2++;
					continue;
				}
				num3++;
				num4 += num8;
				if (num6 >= 0.0)
				{
					num5 += Math.Abs(num8 - num6);
					num7++;
				}
				num6 = num8;
			}
			PingMs = num;
			PingAvg = ((num3 > 0) ? (num4 / (double)num3) : (-1.0));
			Jitter = ((num7 > 0) ? (num5 / (double)num7) : (-1.0));
			LossPct = ((pings.Count > 0) ? (100.0 * (double)num2 / (double)pings.Count) : 0.0);
		}
	}

	public static string Rate(double bps)
	{
		if (bps < 0.0)
		{
			return "--";
		}
		if (bps < 1000000.0)
		{
			return (bps / 1000.0).ToString("0") + " kbps";
		}
		return (bps / 1000000.0).ToString((bps < 10000000.0) ? "0.0" : "0") + " Mbps";
	}

	public static string Bytes(double b)
	{
		if (b < 1048576.0)
		{
			return (b / 1024.0).ToString("0") + " KB";
		}
		if (b < 1073741824.0)
		{
			return (b / 1048576.0).ToString("0.0") + " MB";
		}
		return (b / 1073741824.0).ToString("0.00") + " GB";
	}
}
