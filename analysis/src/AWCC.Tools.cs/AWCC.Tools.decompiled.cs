using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AWCC.Resources.Localization;
using AWCC.Tools.Classes;
using AWCC.Tools.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using Newtonsoft.Json;
using Windows.Foundation;
using Windows.Networking.Connectivity;
using Windows.Storage;
using Windows.System.Threading;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyCompany("AWCC.Tools")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyFileVersion("6.14.104.0")]
[assembly: AssemblyInformationalVersion("6.14.104.0")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyTitle("AWCC.Tools")]
[assembly: TargetPlatform("Windows10.0.19041.0")]
[assembly: SupportedOSPlatform("Windows10.0.17763.0")]
[assembly: AssemblyVersion("6.14.104.0")]
[module: RefSafetyRules(11)]
namespace AWCC.Tools.Helpers
{
	public class DialogHelper
	{
		public static void SetContentDialogOverlay(UIElement subTree)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Invalid comparison between Unknown and I4
			ElementTheme val = (ElementTheme)((!(bool)((IDictionary<string, object>)ApplicationData.Current.LocalSettings.Values)["IsDarkThemeSelected"]) ? 1 : 2);
			Rectangle val2 = FindVisualChild<Rectangle>(VisualTreeHelper.GetParent((DependencyObject)(object)subTree));
			object fill;
			if ((int)val != 2)
			{
				object obj = Application.Current.Resources[(object)"brush_static_shade_color1_80"];
				fill = ((obj is Brush) ? obj : null);
			}
			else
			{
				object obj2 = Application.Current.Resources[(object)"brush_static_shade_color6_80"];
				fill = ((obj2 is Brush) ? obj2 : null);
			}
			((Shape)val2).Fill = (Brush)fill;
		}

		private static T FindVisualChild<T>(DependencyObject depObj) where T : DependencyObject
		{
			if (depObj != (DependencyObject)null)
			{
				for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
				{
					DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
					if (child != (DependencyObject)null && child is T)
					{
						return (T)(object)child;
					}
					T val = FindVisualChild<T>(child);
					if ((DependencyObject)(object)val != (DependencyObject)null)
					{
						return val;
					}
				}
			}
			return default;
		}
	}
	public class RelativeToAbsolutePath
	{
		public static string ConvertToAbsolutePathWithoutMSAPPXX(string relativePath)
		{
			return Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path)) + "\\" + relativePath;
		}
	}
	public static class SecureJsonHelper
	{
		private static readonly LogEventSourceWrapper logEventSourceWrapper = LogEventSourceWrapper.Instance;

		public static bool DeserializeAndVerifySecureJson(string secureJsonContent, X509Certificate2 publicCert, out string jsonData)
		{
			jsonData = string.Empty;
			try
			{
				SecureJson secureJson = JsonConvert.DeserializeObject<SecureJson>(secureJsonContent);
				if (validateSignature(secureJson.JsonData, secureJson.Signature, publicCert))
				{
					jsonData = Encoding.UTF8.GetString(secureJson.JsonData);
					return true;
				}
			}
			catch (Exception ex)
			{
				logEventSourceWrapper?.WriteError("SecureJsonHelper.DeserializeAndVerifySecureJson Error", ex.ToString());
			}
			return false;
		}

		public static bool DeserializeAndVerifySecureJson<T>(string secureJsonContent, X509Certificate2 publicCert, ref T jsonData)
		{
			try
			{
				SecureJson secureJson = JsonConvert.DeserializeObject<SecureJson>(secureJsonContent);
				if (validateSignature(secureJson.JsonData, secureJson.Signature, publicCert))
				{
					jsonData = JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(secureJson.JsonData));
					return true;
				}
			}
			catch (Exception ex)
			{
				logEventSourceWrapper?.WriteError("SecureJsonHelper.DeserializeAndVerifySecureJson<T> Error", ex.ToString());
			}
			return false;
		}

		private static bool validateSignature(byte[] data, byte[] signature, X509Certificate2 publicCert)
		{
			using RSA rSA = publicCert.GetRSAPublicKey();
			return rSA.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		}
	}
	public static class StorageFileHelper
	{
		public static async Task<DateTime> GetFileDateModified(StorageFile file)
		{
			try
			{
				string dateModifiedProperty = "System.DateModified";
				TaskAwaiter<IDictionary<string, object>> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<IDictionary<string, object>>(file.Properties.RetrievePropertiesAsync((IEnumerable<string>)new string[1] { dateModifiedProperty }));
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<IDictionary<string, object>> taskAwaiter2 = default;
					taskAwaiter = taskAwaiter2;
				}
				object obj = taskAwaiter.GetResult()[dateModifiedProperty];
				if (obj != null)
				{
					return Convert.ToDateTime(Regex.Replace(obj.ToString(), "[\\{\\}]", ""));
				}
			}
			catch (FileNotFoundException)
			{
			}
			return DateTime.MinValue;
		}
	}
	public static class WebHelper
	{
		public static bool CheckForInternetConnection()
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			Task.Run(() =>
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Invalid comparison between Unknown and I4
				ConnectionProfile internetConnectionProfile = NetworkInformation.GetInternetConnectionProfile();
				bool result = internetConnectionProfile != (ConnectionProfile)null && (int)internetConnectionProfile.GetNetworkConnectivityLevel() == 3;
				tcs.SetResult(result);
			});
			return tcs.Task.Result;
		}

		public static bool IsSecureUrl(string url)
		{
			return true;
		}
	}
}
namespace AWCC.Tools.Classes
{
	public class FileEventListener : EventListener
	{
		private object syncObj = new object();

		private List<string> logLines;

		private StorageFile logFile;

		private ThreadPoolTimer periodicTimer;

		public FileEventListener()
		{
			logLines = new List<string>();
		}

		public async Task InitializeAsync()
		{
			TaskAwaiter<StorageFolder> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<StorageFolder>(ApplicationData.Current.LocalFolder.CreateFolderAsync("Logs", (CreationCollisionOption)3));
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter<StorageFolder> taskAwaiter2 = default;
				taskAwaiter = taskAwaiter2;
			}
			TaskAwaiter<StorageFile> taskAwaiter3 = WindowsRuntimeSystemExtensions.GetAwaiter<StorageFile>(taskAwaiter.GetResult().CreateFileAsync("Log" + DateTime.Now.ToString("yyyyMMdd") + ".txt", (CreationCollisionOption)3));
			if (!taskAwaiter3.IsCompleted)
			{
				await taskAwaiter3;
				TaskAwaiter<StorageFile> taskAwaiter4 = default;
				taskAwaiter3 = taskAwaiter4;
			}
			StorageFile result = taskAwaiter3.GetResult();
			logFile = result;
			periodicTimer = ThreadPoolTimer.CreatePeriodicTimer((TimerElapsedHandler)((ThreadPoolTimer source) =>
			{
				lock (syncObj)
				{
					if (logLines.Count > 0)
					{
						try
						{
							WindowsRuntimeSystemExtensions.AsTask(FileIO.AppendLinesAsync((IStorageFile)(object)logFile, (IEnumerable<string>)logLines)).Wait();
							logLines = new List<string>();
							return;
						}
						catch
						{
							return;
						}
					}
				}
			}), TimeSpan.FromSeconds(1L));
		}

		public void Stop()
		{
			ThreadPoolTimer val = periodicTimer;
			if (val != null)
			{
				val.Cancel();
			}
		}

		protected override void OnEventWritten(EventWrittenEventArgs eventData)
		{
			lock (syncObj)
			{
				try
				{
					string text = string.Format(eventData.Message, eventData.Payload.ToArray());
					logLines.Add(DateTime.Now.ToString("yyyy/MM/dd-hh:mm:ss.ffff") + "\t" + text);
				}
				catch (Exception)
				{
				}
			}
		}
	}
	public class LimitedConcurrencyLevelTaskScheduler : TaskScheduler
	{
		[ThreadStatic]
		private static bool _currentThreadIsProcessingItems;

		private readonly LinkedList<Task> _tasks = new LinkedList<Task>();

		private readonly int _maxDegreeOfParallelism;

		private int _delegatesQueuedOrRunning;

		private WorkItemPriority _workItemPriority;

		private bool _fDisableInlining;

		public sealed override int MaximumConcurrencyLevel => _maxDegreeOfParallelism;

		public LimitedConcurrencyLevelTaskScheduler(int maxDegreeOfParallelism, WorkItemPriority priority, bool fDisableInlining = false)
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (maxDegreeOfParallelism < 1)
			{
				throw new ArgumentOutOfRangeException("maxDegreeOfParallelism");
			}
			_maxDegreeOfParallelism = maxDegreeOfParallelism;
			_workItemPriority = priority;
			_fDisableInlining = fDisableInlining;
		}

		protected sealed override void QueueTask(Task task)
		{
			lock (_tasks)
			{
				_tasks.AddLast(task);
				if (_delegatesQueuedOrRunning < _maxDegreeOfParallelism)
				{
					_delegatesQueuedOrRunning++;
					NotifyThreadPoolOfPendingWork();
				}
			}
		}

		private async void NotifyThreadPoolOfPendingWork()
		{
			TaskAwaiter taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter(ThreadPool.RunAsync((WorkItemHandler)((IAsyncAction workItem) =>
			{
				_currentThreadIsProcessingItems = true;
				try
				{
					while (true)
					{
						Task value;
						lock (_tasks)
						{
							if (_tasks.Count == 0)
							{
								_delegatesQueuedOrRunning--;
								break;
							}
							value = _tasks.First.Value;
							_tasks.RemoveFirst();
						}
						TryExecuteTask(value);
					}
				}
				finally
				{
					_currentThreadIsProcessingItems = false;
				}
			}), _workItemPriority));
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter taskAwaiter2 = default;
				taskAwaiter = taskAwaiter2;
			}
			taskAwaiter.GetResult();
		}

		protected sealed override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			if (_fDisableInlining)
			{
				return false;
			}
			if (!_currentThreadIsProcessingItems)
			{
				return false;
			}
			if (taskWasPreviouslyQueued)
			{
				TryDequeue(task);
			}
			return TryExecuteTask(task);
		}

		protected sealed override bool TryDequeue(Task task)
		{
			lock (_tasks)
			{
				return _tasks.Remove(task);
			}
		}

		protected sealed override IEnumerable<Task> GetScheduledTasks()
		{
			bool lockTaken = false;
			try
			{
				Monitor.TryEnter(_tasks, ref lockTaken);
				if (!lockTaken)
				{
					throw new NotSupportedException();
				}
				return _tasks.ToArray();
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(_tasks);
				}
			}
		}
	}
	public class LogEventSourceWrapper
	{
		public static LogEventSourceWrapper Instance = new LogEventSourceWrapper();

		public static FileEventListener FileEventListener;

		public static LogEventSource EventSource { get; private set; }

		public LogEventSourceWrapper()
		{
			EventSource = new LogEventSource();
		}

		public async Task StartEventListener()
		{
			StorageFolder localFolder = ApplicationData.Current.LocalFolder;
			TaskAwaiter<IStorageItem> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<IStorageItem>(localFolder.TryGetItemAsync("logs_enabled.txt"));
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter<IStorageItem> taskAwaiter2 = default;
				taskAwaiter = taskAwaiter2;
			}
			IStorageItem result = taskAwaiter.GetResult();
			if (result != null && result.IsOfType((StorageItemTypes)1))
			{
				TaskAwaiter<StorageFolder> taskAwaiter3 = WindowsRuntimeSystemExtensions.GetAwaiter<StorageFolder>(localFolder.CreateFolderAsync("Logs", (CreationCollisionOption)3));
				if (!taskAwaiter3.IsCompleted)
				{
					await taskAwaiter3;
					TaskAwaiter<StorageFolder> taskAwaiter4 = default;
					taskAwaiter3 = taskAwaiter4;
				}
				taskAwaiter3.GetResult();
				FileEventListener = new FileEventListener();
				await FileEventListener.InitializeAsync();
				FileEventListener.EnableEvents(EventSource, EventLevel.Verbose);
			}
		}

		public void StopEventListener()
		{
			FileEventListener?.Stop();
			FileEventListener?.DisableEvents(EventSource);
		}

		public void WriteLine(string msg)
		{
			EventSource.WriteLine(msg);
		}

		public void WriteError(string msg, string exceptionMsg)
		{
			EventSource.WriteError(msg, exceptionMsg);
		}

		public void WriteInfo(string msg)
		{
			EventSource.WriteInfo(msg);
		}
	}
	public class LogEventSource : EventSource
	{
		[Event(7, Level = EventLevel.Verbose, Message = "{0}")]
		public void WriteLine(string msg)
		{
			if (IsEnabled())
			{
				WriteEvent(7, msg);
			}
		}

		[Event(2, Level = EventLevel.Error, Message = "Error: {0} Details: {1}")]
		public void WriteError(string msg, string exceptionMsg)
		{
			if (IsEnabled())
			{
				WriteEvent(2, msg, exceptionMsg);
			}
		}

		[Event(4, Level = EventLevel.Informational, Message = "Info: {0}")]
		public void WriteInfo(string msg)
		{
			if (IsEnabled())
			{
				WriteEvent(4, msg);
			}
		}
	}
	public class ReleaseInfo
	{
		public string Version { get; set; }

		public string Url { get; set; }
	}
	public class SecureJson
	{
		public byte[] Signature { get; set; }

		public byte[] JsonData { get; set; }
	}
	public class ToastNotificationHelper
	{
		private static bool isRegistered;

		private AppNotificationManager notificationManager = AppNotificationManager.Default;

		public ToastNotificationHelper()
		{
			if (!isRegistered)
			{
				try
				{
					Uri uri = new Uri(RelativeToAbsolutePath.ConvertToAbsolutePathWithoutMSAPPXX("AWCC.Resources\\Assets\\AW Head.png"));
					string text = LocaleHelper.Instance.GetString("appDisplayName");
					notificationManager.Register(text, uri);
				}
				catch (Exception)
				{
				}
				isRegistered = true;
			}
		}

		public void ShowNoActionToast(string title, string content, double expirationTimeInSeconds = 10.0, bool longDuration = false)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				AppNotification val = new AppNotificationBuilder().AddText(title).AddText(content).SetDuration((AppNotificationDuration)1)
					.BuildNotification();
				if (val != (AppNotification)null)
				{
					val.Expiration = DateTime.Now.AddSeconds(expirationTimeInSeconds);
					val.ExpiresOnReboot = true;
					notificationManager.Show(val);
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
