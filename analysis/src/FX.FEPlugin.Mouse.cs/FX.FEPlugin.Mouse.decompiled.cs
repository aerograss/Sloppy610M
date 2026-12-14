using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using ABI.System.Collections;
using Dell.Client.Framework.Common;
using Dell.Client.Framework.Common.Annotations;
using Dell.Client.Framework.Interfaces;
using FX.DCF.Plugin.Base;
using FX.Mouse.AW320M_0x302A;
using FX.Mouse.AW620M_0x302D;
using FX.Mouse.AW720M_0x3029;
using FX.Mouse.FX_Mouse_XamlTypeInfo;
using FX.Mouse.GregorDongle_0x4ec0;
using FX.Mouse.ProMouseDongle_0x2120;
using FX.Mouse.Snow_0x4E9E;
using FX.Mouse.Tyrion_0x4E9F;
using LoggerUtility.Factories;
using Microsoft.UI.Xaml.Markup;
using WinRT.FX_FEPlugin_MouseGenericHelpers;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyCompany("FX.FEPlugin.Mouse")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyFileVersion("6.14.104.0")]
[assembly: AssemblyInformationalVersion("6.14.104.0+3c4174dd0ba2ca638f6b039d4344e8de8e9eafc5")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyTitle("FX.FEPlugin.Mouse")]
[assembly: TargetPlatform("Windows10.0.19041.0")]
[assembly: SupportedOSPlatform("Windows10.0.17763.0")]
[assembly: AssemblyVersion("6.14.104.0")]
[module: RefSafetyRules(11)]
internal class <Module>
{
	static <Module>()
	{
		GlobalVtableLookup.InitializeGlobalVtableLookup();
	}
}
namespace WinRT.FX_FEPlugin_MouseGenericHelpers
{
	internal static class GlobalVtableLookup
	{
		[ModuleInitializer]
		internal static void InitializeGlobalVtableLookup()
		{
			ComWrappersSupport.RegisterTypeComInterfaceEntriesLookup((Func<Type, ComWrappers.ComInterfaceEntry[]>)LookupVtableEntries);
			ComWrappersSupport.RegisterTypeRuntimeClassNameLookup((Func<Type, string>)LookupRuntimeClassName);
		}

		private static ComWrappers.ComInterfaceEntry[] LookupVtableEntries(Type type)
		{
			string text = type.ToString();
			if (text == "System.Collections.Generic.List`1[FX.DCF.Plugin.Base.IAFXModelPlugin]" || text == "System.Collections.ObjectModel.ReadOnlyCollection`1[FX.DCF.Plugin.Base.IAFXModelPlugin]")
			{
				return new ComWrappers.ComInterfaceEntry[2]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = IListMethods.IID,
						Vtable = IListMethods.AbiToProjectionVftablePtr
					},
					new ComWrappers.ComInterfaceEntry
					{
						IID = IEnumerableMethods.IID,
						Vtable = IEnumerableMethods.AbiToProjectionVftablePtr
					}
				};
			}
			return null;
		}

		private static string LookupRuntimeClassName(Type type)
		{
			string text = type.ToString();
			if (text == "System.Collections.Generic.List`1[FX.DCF.Plugin.Base.IAFXModelPlugin]" || text == "System.Collections.ObjectModel.ReadOnlyCollection`1[FX.DCF.Plugin.Base.IAFXModelPlugin]")
			{
				return "Microsoft.UI.Xaml.Interop.IBindableVector";
			}
			return null;
		}
	}
}
namespace FX.FEPlugin.Mouse
{
	[Plugin("{545C3B7E-FD2B-43E4-9BD6-F1E628BF5567}", "FXMousePlugin", Version = "1.0.0")]
	public class AgentPlugin : BaseAgentPlugin, IAFXModelPluginWrapper
	{
		private const string pluginId = "{545C3B7E-FD2B-43E4-9BD6-F1E628BF5567}";

		private const string pluginName = "FXMousePlugin";

		private const string pluginVersion = "1.0.0";

		private const string pluginDescription = "This Agent plugin derives from BaseAgentPlugin and communicates";

		private readonly IAgent agent;

		public IXamlMetadataProvider XamlMetadataProvider => (IXamlMetadataProvider)(object)new XamlMetaDataProvider();

		public IList<IAFXModelPlugin> Plugins
		{
			get
			{
				List<IAFXModelPlugin> result = new List<IAFXModelPlugin>
				{
					(IAFXModelPlugin)(object)new AW720M_0x3029_Plugin(),
					(IAFXModelPlugin)(object)new AW320M_0x302A_Plugin(),
					(IAFXModelPlugin)(object)new Tyrion_0x4e9f_plugin(),
					(IAFXModelPlugin)(object)new GregorDongle_0x4ec0_Plugin(),
					(IAFXModelPlugin)(object)new Snow_0x4E9E_Plugin(),
					(IAFXModelPlugin)(object)new AW620M_0x302D_Plugin(),
					(IAFXModelPlugin)(object)new ProMouseDongle_0x2120_Plugin()
				};
				LoggerFactory.Agent = agent;
				return result;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public AgentPlugin(IAgent pAgent)
			: base(pAgent, "FXMousePlugin")
		{
			agent = pAgent;
		}

		protected override void OnPluginStarting()
		{
		}

		protected override void OnPluginProcess()
		{
		}

		protected override void OnPluginStopping()
		{
		}

		public override AgentPluginInfo GetAgentPluginInfo()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			return new AgentPluginInfo
			{
				PluginGuid = Guid.Parse("{545C3B7E-FD2B-43E4-9BD6-F1E628BF5567}"),
				PluginName = "FXMousePlugin",
				PluginVersion = "1.0.0",
				PluginDescription = "This Agent plugin derives from BaseAgentPlugin and communicates"
			};
		}
	}
}
