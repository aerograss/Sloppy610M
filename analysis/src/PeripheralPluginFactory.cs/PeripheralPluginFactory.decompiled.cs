using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Dell.Client.DTHUtility;
using Dell.Client.Framework.Agent;
using Dell.Client.Framework.Common;
using Dell.Client.Framework.Interfaces;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyCompany("PeripheralPluginFactory")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyFileVersion("6.14.104.0")]
[assembly: AssemblyInformationalVersion("6.14.104.0+3c4174dd0ba2ca638f6b039d4344e8de8e9eafc5")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyTitle("PeripheralPluginFactory")]
[assembly: TargetPlatform("Windows10.0.19041.0")]
[assembly: SupportedOSPlatform("Windows10.0.17763.0")]
[assembly: AssemblyVersion("6.14.104.0")]
[module: RefSafetyRules(11)]
namespace PeripheralsPluginFactory;

public class AWPluginFactory
{
	private PluginFactory _pluginFactory;

	public static AWPluginFactory Instance { get; private set; }

	public static AWPluginFactory Create(IAgent agent)
	{
		if (Instance == null)
		{
			Instance = new AWPluginFactory(agent);
		}
		return Instance;
	}

	private AWPluginFactory(IAgent agent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		_pluginFactory = new PluginFactory((IAgentManager)new AgentManager
		{
			Agent = (Agent)(object)((agent is Agent) ? agent : null)
		});
	}

	public async Task<TPluginType> GetAsync<TPluginType>(PluginResolution pluginResolution) where TPluginType : IFrameworkPlugin
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return await _pluginFactory.GetAsync<TPluginType>(pluginResolution);
	}
}
