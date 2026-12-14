#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using <CppImplementationDetails>;
using <CrtImplementationDetails>;
using Alienware_Peripherals_Common;

[assembly: ComVisible(false)]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyDescription("ACC Common Library")]
[assembly: CLSCompliant(true)]
[assembly: AssemblyFileVersion("6.10.0.0")]
[assembly: AssemblyTitle("Alienware_Peripherals_Common")]
[assembly: AssemblyCompany("Dell Technologies")]
[assembly: AssemblyProduct("Alienware Control Center")]
[assembly: AssemblyCopyright("Copyright (C) 2017 Dell Technologies.")]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyTrademark("")]
[assembly: SecurityRules(SecurityRuleSet.Level1)]
[assembly: AssemblyVersion("6.10.0.0")]
internal class <Module>
{
	internal static $ArrayType$$$BY0CC@$$CB_W ??_C@_1EE@IOFBEGPG@?$AAa?$AAd?$AAd?$AAR?$AAe?$AAm?$AAo?$AAv?$AAe?$AAN?$AAo?$AAt?$AAi?$AAf?$AAi?$AAc@/* Not supported: data(61 00 64 00 64 00 52 00 65 00 6D 00 6F 00 76 00 65 00 4E 00 6F 00 74 00 69 00 66 00 69 00 63 00 61 00 74 00 69 00 6F 00 6E 00 4D 00 65 00 73 00 73 00 61 00 67 00 65 00 43 00 6C 00 61 00 73 00 73 00 00 00) */;

	internal static __s_GUID _GUID_6994ad04_93ef_11d0_a3cc_00a0c9223196/* Not supported: data(04 AD 94 69 EF 93 D0 11 A3 CC 00 A0 C9 22 31 96) */;

	internal static _DEVPROPKEY DEVPKEY_Device_HardwareIds/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_KsAudio_PacketSize_Constraints2/* Not supported: data(81 F7 04 94 91 71 9B 40 8B 0B 80 BF 6E C2 29 AE 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_KsAudio_Controller_DeviceInterface_Path/* Not supported: data(D6 04 E0 13 66 B0 BD 43 91 3B A4 15 CD 13 DA 87 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_KsAudio_PacketSize_Constraints/* Not supported: data(D6 04 E0 13 66 B0 BD 43 91 3B A4 15 CD 13 DA 87 02 00 00 00) */;

	public unsafe static delegate*<string, ref char> __m2mep@?PtrToStringChars@@$$FYMPE$CB_WPE$ABVString@System@@@Z/* Not supported: data(01 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HWND__*, uint, ulong, long, long> __m2mep@?addRemoveNotificationWindowWndProc@?A0x751459a6@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(02 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep@?addRemoveNotificationWindowWndProc@?A0x751459a6@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(10 50 00 80 01 00 00 00) */;

	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@LMKIHKII@?$AAA?$AAW?$AA9?$AA6?$AA9?$AA_?$AAK?$AAh?$AAa?$AAd?$AAg?$AAa?$AAr?$AA_?$AAD?$AAF@/* Not supported: data(41 00 57 00 39 00 36 00 39 00 5F 00 4B 00 68 00 61 00 64 00 67 00 61 00 72 00 5F 00 44 00 46 00 55 00 00 00) */;

	internal static $ArrayType$$$BY0BD@$$CB_W ??_C@_1CG@EHENHLKO@?$AAA?$AAW?$AA5?$AA1?$AA0?$AAK?$AA_?$AAM?$AAa?$AAr?$AAt?$AAe?$AAl?$AAl?$AA_?$AAD@/* Not supported: data(41 00 57 00 35 00 31 00 30 00 4B 00 5F 00 4D 00 61 00 72 00 74 00 65 00 6C 00 6C 00 5F 00 44 00 46 00 55 00 00 00) */;

	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@OECFJBDA@?$AAA?$AAW?$AA3?$AA1?$AA0?$AAK?$AA_?$AAT?$AAu?$AAl?$AAl?$AAy?$AA_?$AAD?$AAF?$AAU@/* Not supported: data(41 00 57 00 33 00 31 00 30 00 4B 00 5F 00 54 00 75 00 6C 00 6C 00 79 00 5F 00 44 00 46 00 55 00 00 00) */;

	internal static $ArrayType$$$BY0BE@$$CB_W ??_C@_1CI@GEKBBLNG@?$AAA?$AAW?$AA4?$AA1?$AA0?$AAK?$AA_?$AAT?$AAu?$AAl?$AAl?$AAy?$AAR?$AAG?$AAB?$AA_@/* Not supported: data(41 00 57 00 34 00 31 00 30 00 4B 00 5F 00 54 00 75 00 6C 00 6C 00 79 00 52 00 47 00 42 00 5F 00 44 00 46 00 55 00 00 00) */;

	internal static $ArrayType$$$BY0BC@$$CB_W ??_C@_1CE@GEEFABNN@?$AAA?$AAW?$AA4?$AA2?$AA0?$AAK?$AA_?$AAK?$AAU?$AA2?$AA2?$AA0?$AA1?$AA_?$AAD?$AAF@/* Not supported: data(41 00 57 00 34 00 32 00 30 00 4B 00 5F 00 4B 00 55 00 32 00 32 00 30 00 31 00 5F 00 44 00 46 00 55 00 00 00) */;

	internal static $ArrayType$$$BY0BB@$$CB_W ??_C@_1CC@COPLKBAL@?$AAA?$AAW?$AA9?$AA2?$AA0?$AAK?$AA_?$AAB?$AAR?$AAO?$AAA?$AAD?$AAC?$AAA?$AAS?$AAT@/* Not supported: data(41 00 57 00 39 00 32 00 30 00 4B 00 5F 00 42 00 52 00 4F 00 41 00 44 00 43 00 41 00 53 00 54 00 00 00) */;

	internal static $ArrayType$$$BY0BI@$$CB_W ??_C@_1DA@NAIFPANL@?$AAA?$AAW?$AAP?$AAR?$AAO?$AAK?$AAE?$AAY?$AAB?$AAO?$AAA?$AAR?$AAD?$AA_?$AAB?$AAR@/* Not supported: data(41 00 57 00 50 00 52 00 4F 00 4B 00 45 00 59 00 42 00 4F 00 41 00 52 00 44 00 5F 00 42 00 52 00 4F 00 41 00 44 00 43 00 41 00 53 00 54 00 00 00) */;

	internal static $ArrayType$$$BY0BM@$$CB_W ??_C@_1DI@BIGHHGIO@?$AAk?$AAe?$AAy?$AAb?$AAo?$AAa?$AAr?$AAd?$AAU?$AAp?$AAd?$AAa?$AAt?$AAe?$AAr?$AAM@/* Not supported: data(6B 00 65 00 79 00 62 00 6F 00 61 00 72 00 64 00 55 00 70 00 64 00 61 00 74 00 65 00 72 00 4D 00 65 00 73 00 73 00 61 00 67 00 65 00 43 00 6C 00 61 00 73 00 73 00 00 00) */;

	public unsafe static delegate*<HWND__*, uint, ulong, long, long> __m2mep@?keyboardUpdaterWindowWndProc@?A0xb3884dfc@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(03 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep@?keyboardUpdaterWindowWndProc@?A0xb3884dfc@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(20 50 00 80 01 00 00 00) */;

	internal static $ArrayType$$$BY0BN@$$CB_W ??_C@_1DK@KBOMJHI@?$AAm?$AAo?$AAu?$AAs?$AAe?$AAW?$AAm?$AAS?$AAe?$AAt?$AAt?$AAi?$AAn?$AAg?$AAC?$AAh@/* Not supported: data(6D 00 6F 00 75 00 73 00 65 00 57 00 6D 00 53 00 65 00 74 00 74 00 69 00 6E 00 67 00 43 00 68 00 61 00 6E 00 67 00 65 00 4E 00 6F 00 74 00 69 00 66 00 69 00 65 00 72 00 00 00) */;

	public unsafe static delegate*<HWND__*, uint, ulong, long, long> __m2mep@?mouseWmSettingChangeWindowWndProc@?A0xf00ae088@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(04 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep@?mouseWmSettingChangeWindowWndProc@?A0xf00ae088@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(30 50 00 80 01 00 00 00) */;

	internal static $ArrayType$$$BY0BN@$$CB_W ??_C@_1DK@MNIJALKL@?$AAs?$AAn?$AAo?$AAw?$AAM?$AAo?$AAu?$AAs?$AAe?$AAU?$AAp?$AAd?$AAa?$AAt?$AAe?$AAr@/* Not supported: data(73 00 6E 00 6F 00 77 00 4D 00 6F 00 75 00 73 00 65 00 55 00 70 00 64 00 61 00 74 00 65 00 72 00 4D 00 65 00 73 00 73 00 61 00 67 00 65 00 43 00 6C 00 61 00 73 00 73 00 00 00) */;

	public unsafe static delegate*<HWND__*, uint, ulong, long, long> __m2mep@?mouseUpdaterWindowWndProc@?A0x06949dd5@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(05 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep@?mouseUpdaterWindowWndProc@?A0x06949dd5@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z/* Not supported: data(40 50 00 80 01 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_NoDisplayClass/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 08 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Manufacturer/* Not supported: data(B3 3B 6A 65 C0 EC FD 43 84 77 4A E0 40 4A 96 CD 00 20 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DependencyProviders/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 14 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverProvider/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_UINumber/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 12 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Category/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 5A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_BusReportedDeviceDesc/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_RequiresUninstallElevation/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 63 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_ModelNumber/* Not supported: data(B3 3B 6A 65 C0 EC FD 43 84 77 4A E0 40 4A 96 CD 03 20 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DrvPkg_VendorWebSite/* Not supported: data(51 BB 73 CF BF 3A A2 44 85 E0 9A 3D C7 A1 21 32 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_HasProblem/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 53 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_RequiresPairingElevation/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 58 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_DefaultService/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 0B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Service/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DrvPkg_DetailedDescription/* Not supported: data(51 BB 73 CF BF 3A A2 44 85 E0 9A 3D C7 A1 21 32 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_FirmwareRevision/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 13 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_FriendlyName/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsDeviceUniquelyIdentifiable/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 4F 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_MetadataChecksum/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 49 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsMetadataSearchInProgress/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 48 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_RemovalPolicyDefault/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 22 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_FirmwareDate/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 11 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ContainerId/* Not supported: data(06 D2 7E 8C 8A 3F 27 48 B3 AB AE 9E 1F AE FC 6C 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_IconPath/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 0C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Category_Desc_Singular/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 5B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_DHPRebalanceOptOut/* Not supported: data(F3 3E 4D D1 CF 66 A2 4B 9D 38 0D DB 37 AB 47 01 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_PhysicalDeviceLocation/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Legacy/* Not supported: data(00 71 49 80 73 8C B9 48 AA D9 CE 38 7E 19 C5 6E 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DebuggerSafe/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 0C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DrvPkg_Icon/* Not supported: data(51 BB 73 CF BF 3A A2 44 85 E0 9A 3D C7 A1 21 32 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_InstanceId/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 00 01 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_PDOName/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 10 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_DeviceDescription1/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 51 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DeviceDesc/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_SafeRemovalRequiredOverride/* Not supported: data(40 76 D9 AF A3 86 10 42 B6 7C 28 9C 41 AA BE 55 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_UINumberDescFormat/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 1F 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Class/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_LastRemovalDate/* Not supported: data(26 63 DA 83 A6 97 88 40 94 53 A1 92 3F 57 3B 29 67 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Numa_Node/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_AssociationArray/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 50 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_PowerData/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 20 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_SecuritySDS/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 1A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverInfSection/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverProblemDesc/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 0B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_FriendlyName/* Not supported: data(B3 3B 6A 65 C0 EC FD 43 84 77 4A E0 40 4A 96 CD 00 30 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DependencyDependents/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 15 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsShowInDisconnectedState/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 44 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_UnrestrictedAppCapabilities/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 08 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_FriendlyNameAttributes/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 03 00 00 00) */;

	internal static int __@@_PchSym_@00@UslnvUifmmviUPdlipUzixslmRkvirksvizohUzixslmRkvirksvizohUzixslmRkvirksvizohUucxlnnfmrxzgrlmkoftrmhUzorvmdzivPkvirksvizohPxlnnlmUcGEUivovzhvUhgwzucOlyq@4B2008FD98C1DD4/* Not supported: data(00 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_FirmwareVersion/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 12 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_CategoryGroup_Desc/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 5E 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ShowInUninstallUI/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 08 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ExtendedAddress/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 17 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_ClassCoInstallers/* Not supported: data(03 17 3D 71 E2 A2 F5 49 92 14 56 47 2E F3 DA 5C 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ConfigFlags/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 0C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_RemovalPolicyOverride/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 23 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_PrimaryCategory/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 61 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_ExperienceId/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 59 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_MetadataCabinet/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 57 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_PropPageProvider/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_LowerFilters/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 14 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_LocationPaths/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 25 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_PrivilegedPackageFamilyNames/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 6A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DrvPkg_DocumentationLink/* Not supported: data(51 BB 73 CF BF 3A A2 44 85 E0 9A 3D C7 A1 21 32 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Stack/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 0E 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_TransportRelations/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 0B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverPropPageProvider/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 0A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverVersion/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DrvPkg_Model/* Not supported: data(51 BB 73 CF BF 3A A2 44 85 E0 9A 3D C7 A1 21 32 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsEncrypted/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 35 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Manufacturer/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 0D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_SilentInstall/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_MetadataPath/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 47 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ClassGuid/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 0A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_SchematicName/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DevType/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 1B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DrvPkg_BrandingIcon/* Not supported: data(51 BB 73 CF BF 3A A2 44 85 E0 9A 3D C7 A1 21 32 07 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_HasProblem/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsDefaultDevice/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 56 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_SafeRemovalRequired/* Not supported: data(40 76 D9 AF A3 86 10 42 B6 7C 28 9C 41 AA BE 55 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_LaunchDeviceStageOnDeviceConnect/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 4C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_FriendlyName/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 0E 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_Name/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsPaired/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 38 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_ClassName/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ResourcePickerExceptions/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 0D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsSharedDevice/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 54 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DevNodeStatus/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_InstallDate/* Not supported: data(26 63 DA 83 A6 97 88 40 94 53 A1 92 3F 57 3B 29 64 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_BusRelations/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 07 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_DeviceFunctionSubRank/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 64 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_CompatibleIds/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverInfPath/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_UpperFilters/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 13 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsRebootRequired/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 6C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_NoUseClass/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 0A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Driver/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 0B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Address/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 33 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverDesc/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_ConfigFlags/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 69 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_AssignedToGuest/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 18 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsConnected/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 37 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_Security/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 19 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ModelId/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_BusNumber/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 17 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_EjectionRelations/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Characteristics/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 1D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverDate/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverCoInstallers/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 0B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_Exclusive/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 1C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_DevType/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 1B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DHP_Rebalance_Policy/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsNetworkDevice/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 55 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_MatchingDeviceId/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 08 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_FirstInstallDate/* Not supported: data(26 63 DA 83 A6 97 88 40 94 53 A1 92 3F 57 3B 29 65 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterfaceClass_DefaultInterface/* Not supported: data(99 3A C8 14 3F 0B B7 44 BE 4C A1 78 D3 99 05 64 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_SecuritySDS/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 1A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_EnumeratorName/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 18 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_BiosDeviceName/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 0A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_RemovalPolicy/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 21 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_PostInstallInProgress/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 0D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsAuthenticated/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 36 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_IsRebootRequired/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 10 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_PresenceNotForDevice/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ManufacturerAttributes/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_RemovalRelations/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Numa_Proximity_Domain/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 01 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_DeviceDescription2/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 52 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_NAME/* Not supported: data(30 F1 25 B7 EF 47 1A 10 A5 F1 02 60 8C 9E EB AC 0A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverLogoLevel/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 0F 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Icon/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 39 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_Characteristics/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 1D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Parent/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 08 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_NoInstallClass/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 07 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverInfSectionExt/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 07 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ResourcePickerTags/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 0C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_PowerRelations/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_BaseContainerId/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 26 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_ClassGuid/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_NoConnectSound/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 11 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Capabilities/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 11 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Exclusive/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 1C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_LaunchDeviceStageFromExplorer/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 4D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ProblemStatus/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 0C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_UnpairUninstall/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 62 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_ClassInstaller/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Siblings/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 0A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_SignalStrength/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_CategoryGroup_Icon/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 5F 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ReportedDeviceIdsHash/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 08 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_DiscoveryMethod/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 34 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_CustomPrivilegedPackageFamilyNames/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 6B 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ExtendedConfigurationIds/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 0F 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_ModelName/* Not supported: data(B3 3B 6A 65 C0 EC FD 43 84 77 4A E0 40 4A 96 CD 02 20 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_InstallState/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 24 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_LocationInfo/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 0F 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsNotInterestingForDisplay/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 4A 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Category_Desc_Plural/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 5C 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_AlwaysShowDeviceAsConnected/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 65 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_InstallInProgress/* Not supported: data(26 63 DA 83 A6 97 88 40 94 53 A1 92 3F 57 3B 29 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_InLocalMachineContainer/* Not supported: data(06 D2 7E 8C 8A 3F 27 48 B3 AB AE 9E 1F AE FC 6C 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_ReferenceString/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_SessionId/* Not supported: data(26 63 DA 83 A6 97 88 40 94 53 A1 92 3F 57 3B 29 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Last_Connected/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 43 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Reported/* Not supported: data(00 71 49 80 73 8C B9 48 AA D9 CE 38 7E 19 C5 6E 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_IsAssociateableByUserAction/* Not supported: data(A6 1E D8 80 73 74 0C 4B 82 16 EF C1 1A 2C 4C 8B 07 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_GenericDriverInstalled/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 12 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_DriverRank/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 0E 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterfaceClass_Name/* Not supported: data(99 3A C8 14 3F 0B B7 44 BE 4C A1 78 D3 99 05 64 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_LegacyBusType/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 16 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ProblemCode/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 03 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Last_Seen/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 42 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DevQuery_ObjectType/* Not supported: data(42 3F 67 13 D6 A3 F6 49 B4 DA AE 46 E0 C5 23 7C 02 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Security/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 19 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_Icon/* Not supported: data(FC BF 9A 25 A7 50 CE 47 AF 08 68 C9 A7 D7 33 66 04 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Children/* Not supported: data(C5 A6 40 43 FA 93 06 47 97 2C 7B 64 80 08 A5 A7 09 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_BaselineExperienceId/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 4E 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Address/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 1E 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_Restricted/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 06 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Category_Icon/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 5D 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_LastArrivalDate/* Not supported: data(26 63 DA 83 A6 97 88 40 94 53 A1 92 3F 57 3B 29 66 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_SoftRestartSupported/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 16 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_Version/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 41 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_UpperFilters/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 13 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_AdditionalSoftwareRequested/* Not supported: data(DD 65 B8 A8 3D 2E 94 40 AD 97 E5 93 A7 0C 75 D6 13 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_ConfigurationId/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 07 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_IsPresent/* Not supported: data(7E 94 0B 54 40 8B BC 45 A8 A2 6A 0B 89 4C BD A2 05 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_BusTypeGuid/* Not supported: data(4E 25 5C A4 1C DF FD 4E 80 20 67 D1 46 A8 50 E0 15 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceClass_LowerFilters/* Not supported: data(8B 91 21 43 9E F6 0D 47 A5 DE 4D 88 C7 5A D2 4B 14 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceContainer_IsLocalMachine/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 46 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_Device_Model/* Not supported: data(C8 4F C3 78 4A 10 CA 4A 9E A4 52 4D 52 99 6E 57 27 00 00 00) */;

	internal static _DEVPROPKEY DEVPKEY_DeviceInterface_Enabled/* Not supported: data(6E 51 6E 02 14 B8 4B 41 83 CD 85 6D 6F EF 48 22 03 00 00 00) */;

	[FixedAddressValueType]
	internal static int ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?Uninitialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(13 00 00 06 00 00 00 00) */;

	[FixedAddressValueType]
	internal static Progress ?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?InitializedNative$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(16 00 00 06 00 00 00 00) */;

	[FixedAddressValueType]
	internal static Progress ?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A;

	internal static bool ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA/* Not supported: data(00) */;

	internal static TriBool ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A/* Not supported: data() */;

	internal static bool ?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA/* Not supported: data(00) */;

	internal static int ?Count@AllDomains@<CrtImplementationDetails>@@2HA/* Not supported: data(00 00 00 00) */;

	[FixedAddressValueType]
	internal static int ?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA;

	internal static bool ?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA/* Not supported: data(00) */;

	[FixedAddressValueType]
	internal static bool ?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA;

	[FixedAddressValueType]
	internal static Progress ?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A;

	internal static bool ?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA/* Not supported: data(00) */;

	[FixedAddressValueType]
	internal static Progress ?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A;

	internal static TriBool ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A/* Not supported: data() */;

	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_z/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_z/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?InitializedPerProcess$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(17 00 00 06 00 00 00 00) */;

	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_a/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_ma_z/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?InitializedPerAppDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(18 00 00 06 00 00 00 00) */;

	internal static $ArrayType$$$BY00Q6MPEBXXZ __xi_vt_a/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?Initialized$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(12 00 00 06 00 00 00 00) */;

	internal static $ArrayType$$$BY00Q6MPEBXXZ __xc_mp_a/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?InitializedVtables$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(15 00 00 06 00 00 00 00) */;

	internal unsafe static delegate*<void> ?A0xeb4f7d22.?IsDefaultDomain$initializer$@CurrentDomain@<CrtImplementationDetails>@@$$Q2P6MXXZEA/* Not supported: data(14 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<System.Exception, System.Exception, void> __m2mep@?ThrowNestedModuleLoadException@<CrtImplementationDetails>@@$$FYMXPE$AAVException@System@@0@Z/* Not supported: data(06 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<string, void> __m2mep@?ThrowModuleLoadException@<CrtImplementationDetails>@@$$FYMXPE$AAVString@System@@@Z/* Not supported: data(07 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<string, System.Exception, void> __m2mep@?ThrowModuleLoadException@<CrtImplementationDetails>@@$$FYMXPE$AAVString@System@@PE$AAVException@3@@Z/* Not supported: data(08 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<EventHandler, void> __m2mep@?RegisterModuleUninitializer@<CrtImplementationDetails>@@$$FYMXPE$AAVEventHandler@System@@@Z/* Not supported: data(09 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate* unmanaged[Cdecl, Cdecl]<void*, int>, void*, void> __m2mep@?DoCallBackInDefaultDomain@<CrtImplementationDetails>@@$$FYAXP6AJPEAX@Z0@Z/* Not supported: data(0A 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?__scrt_is_safe_for_managed_code@@$$FYA_NXZ/* Not supported: data(0B 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void*, int> __m2mep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z/* Not supported: data(0C 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?HasPerProcess@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ/* Not supported: data(0D 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?HasNative@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ/* Not supported: data(0E 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?NeedsInitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ/* Not supported: data(0F 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?NeedsUninitialization@DefaultDomain@<CrtImplementationDetails>@@$$FSA_NXZ/* Not supported: data(10 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?Initialize@DefaultDomain@<CrtImplementationDetails>@@$$FSAXXZ/* Not supported: data(11 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?InitializeVtables@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(19 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?InitializeDefaultAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(1A 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?InitializeNative@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(1B 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?InitializePerProcess@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(1C 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?InitializePerAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(1D 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?InitializeUninitializer@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(1E 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?_Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FAEAAXXZ/* Not supported: data(1F 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?UninitializeAppDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ/* Not supported: data(20 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void*, int> __m2mep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z/* Not supported: data(21 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAXXZ/* Not supported: data(22 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<object, EventArgs, void> __m2mep@?DomainUnload@LanguageSupport@<CrtImplementationDetails>@@$$FCMXPE$AAVObject@System@@PE$AAVEventArgs@4@@Z/* Not supported: data(23 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, System.Exception, void> __m2mep@?Cleanup@LanguageSupport@<CrtImplementationDetails>@@$$FAEAMXPE$AAVException@System@@@Z/* Not supported: data(24 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, LanguageSupport*> __m2mep@??0LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ/* Not supported: data(25 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@??1LanguageSupport@<CrtImplementationDetails>@@$$FQEAA@XZ/* Not supported: data(26 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<LanguageSupport*, void> __m2mep@?Initialize@LanguageSupport@<CrtImplementationDetails>@@$$FQEAAXXZ/* Not supported: data(27 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?.cctor@@$$FYMXXZ/* Not supported: data(28 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<gcroot<System::String ^>*, string> __m2mep@??B?$gcroot@PE$AAVString@System@@@@$$FQEBMPE$AAVString@System@@XZ/* Not supported: data(29 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<gcroot<System::String ^>*, string, gcroot<System::String ^>*> __m2mep@??4?$gcroot@PE$AAVString@System@@@@$$FQEAMAEAU0@PE$AAVString@System@@@Z/* Not supported: data(2A 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<gcroot<System::String ^>*, void> __m2mep@??1?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ/* Not supported: data(2B 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<gcroot<System::String ^>*, gcroot<System::String ^>*> __m2mep@??0?$gcroot@PE$AAVString@System@@@@$$FQEAA@XZ/* Not supported: data(2C 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z/* Not supported: data(B0 50 00 80 01 00 00 00) */;

	public unsafe static int** __unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z/* Not supported: data(20 51 00 80 01 00 00 00) */;

	internal unsafe static delegate*<void>* ?A0xdf32f105.__onexitbegin_m/*Field data (rva=0x1d728) could not be found in any section!*/;

	[FixedAddressValueType]
	internal static int ?_ref_count@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0HA;

	[FixedAddressValueType]
	internal unsafe static void* ?_lock@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0PEAXEA;

	internal static ulong ?A0xdf32f105.__exit_list_size/*Field data (rva=0x1d720) could not be found in any section!*/;

	[FixedAddressValueType]
	internal unsafe static delegate*<void>* __onexitend_app_domain;

	internal unsafe static delegate*<void>* ?A0xdf32f105.__onexitend_m/*Field data (rva=0x1d730) could not be found in any section!*/;

	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	[FixedAddressValueType]
	internal unsafe static delegate*<void>* __onexitbegin_app_domain;

	public unsafe static delegate*<ValueType> __m2mep@?_handle@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FCMPE$AA__ZVGCHandle@InteropServices@Runtime@System@@XZ/* Not supported: data(2D 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<object, void> __m2mep@?_lock_Construct@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FCMXPE$AAVObject@System@@@Z/* Not supported: data(2E 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<object, void> __m2mep@?_lock_Set@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FCMXPE$AAVObject@System@@@Z/* Not supported: data(2F 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<object> __m2mep@?_lock_Get@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FCMPE$AAVObject@System@@XZ/* Not supported: data(30 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?_lock_Destruct@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FCAXXZ/* Not supported: data(31 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?IsInitialized@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FSA_NXZ/* Not supported: data(32 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?AddRef@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FSAXXZ/* Not supported: data(33 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?RemoveRef@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FSAXXZ/* Not supported: data(34 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?Enter@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FSAXXZ/* Not supported: data(35 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?Exit@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$FSAXXZ/* Not supported: data(36 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?__global_lock@?A0xdf32f105@@$$FYA_NXZ/* Not supported: data(37 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?__global_unlock@?A0xdf32f105@@$$FYA_NXZ/* Not supported: data(38 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bool> __m2mep@?__alloc_global_lock@?A0xdf32f105@@$$FYA_NXZ/* Not supported: data(39 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?__dealloc_global_lock@?A0xdf32f105@@$$FYAXXZ/* Not supported: data(3A 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void>, ulong*, delegate*<void>**, delegate*<void>**, int> __m2mep@?_atexit_helper@@$$J0YMHP6MXXZPEA_KPEAPEAP6MXXZ2@Z/* Not supported: data(3B 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?_exit_callback@@$$J0YMXXZ/* Not supported: data(3C 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<int> __m2mep@?_initatexit_m@@$$J0YMHXZ/* Not supported: data(3D 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<int>, delegate*<int>> __m2mep@?_onexit_m@@$$J0YMP6MHXZP6MHXZ@Z/* Not supported: data(3E 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void>, int> __m2mep@?_atexit_m@@$$J0YMHP6MXXZ@Z/* Not supported: data(3F 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<int> __m2mep@?_initatexit_app_domain@@$$J0YMHXZ/* Not supported: data(40 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void> __m2mep@?_app_exit_callback@@$$J0YMXXZ/* Not supported: data(41 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<int>, delegate*<int>> __m2mep@?_onexit_m_appdomain@@$$J0YMP6MHXZP6MHXZ@Z/* Not supported: data(42 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void>, int> __m2mep@?_atexit_m_appdomain@@$$J0YMHP6MXXZ@Z/* Not supported: data(43 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate* unmanaged[Cdecl, Cdecl]<int>*, delegate* unmanaged[Cdecl, Cdecl]<int>*, int> __m2mep@?_initterm_e@@$$FYMHPEAP6AHXZ0@Z/* Not supported: data(46 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate* unmanaged[Cdecl, Cdecl]<void>*, delegate* unmanaged[Cdecl, Cdecl]<void>*, void> __m2mep@?_initterm@@$$FYMXPEAP6AXXZ0@Z/* Not supported: data(47 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<ModuleHandle> __m2mep@?Handle@ThisModule@<CrtImplementationDetails>@@$$FCM?AVModuleHandle@System@@XZ/* Not supported: data(48 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void*>*, delegate*<void*>*, void> __m2mep@?_initterm_m@@$$FYMXPEBQ6MPEBXXZ0@Z/* Not supported: data(49 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void*>, delegate*<void*>> __m2mep@??$ResolveMethod@$$A6MPEBXXZ@ThisModule@<CrtImplementationDetails>@@$$FSMP6MPEBXXZP6MPEBXXZ@Z/* Not supported: data(4A 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void*, void>, void*, void> __m2mep@?___CxxCallUnwindDtor@@$$J0YMXP6MXPEAX@Z0@Z/* Not supported: data(4B 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void*, void>, void*, void> __m2mep@?___CxxCallUnwindDelDtor@@$$J0YMXP6MXPEAX@Z0@Z/* Not supported: data(4C 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<delegate*<void*, ulong, int, delegate*<void*, void>, void>, void*, ulong, int, delegate*<void*, void>, void> __m2mep@?___CxxCallUnwindVecDtor@@$$J0YMXP6MXPEAX_KHP6MX0@Z@Z01H2@Z/* Not supported: data(4D 00 00 06 00 00 00 00) */;

	internal static $ArrayType$$$BY0A@P6AHXZ __xi_z/* Not supported: data(00) */;

	internal static __scrt_native_startup_state __scrt_current_native_startup_state/* Not supported: data() */;

	internal unsafe static void* __scrt_native_startup_lock/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal static $ArrayType$$$BY0A@P6AXXZ __xc_a/* Not supported: data(00) */;

	internal static $ArrayType$$$BY0A@P6AHXZ __xi_a/* Not supported: data(00) */;

	internal static uint __scrt_native_dllmain_reason/* Not supported: data(FF FF FF FF) */;

	internal static $ArrayType$$$BY0A@P6AXXZ __xc_z/* Not supported: data(00) */;

	internal unsafe static ref char PtrToStringChars(string s)
	{
		ref byte reference = ref *(byte*)s;
		if (Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(byte*)RuntimeHelpers.OffsetToStringData) + (ref reference));
		}
		return ref Unsafe.As<byte, char>(ref reference);
	}

	internal unsafe static long Alienware_Peripherals_Common.?A0x751459a6.addRemoveNotificationWindowWndProc(HWND__* hwnd, uint uMsg, ulong wParam, long lParam)
	{
		//IL_0046: Expected I, but got I8
		long result = 1L;
		if (uMsg != 537)
		{
			result = DefWindowProcW(hwnd, uMsg, wParam, lParam);
		}
		else if (*(int*)(lParam + 4) == 5 && (wParam == 32768 || wParam == 32772))
		{
			int num = ((wParam == 32768) ? 1 : 0);
			string item = new string((char*)(lParam + 28));
			SynchronizationContext current = SynchronizationContext.Current;
			if (current != null)
			{
				Tuple<bool, string> state = new Tuple<bool, string>((byte)num != 0, item);
				current.Post(DeviceDiscovery.messageCallBack, state);
			}
		}
		return result;
	}

	internal unsafe static long Alienware_Peripherals_Common.?A0xb3884dfc.keyboardUpdaterWindowWndProc(HWND__* hwnd, uint uMsg, ulong wParam, long lParam)
	{
		long result = 1L;
		if (uMsg == KeyboardFirmwareUpdater._broadcastMessage)
		{
			SynchronizationContext current = SynchronizationContext.Current;
			if (current != null)
			{
				nint item = new IntPtr(lParam);
				nuint item2 = new UIntPtr(wParam);
				Tuple<nuint, nint> state = new Tuple<nuint, nint>(item2, item);
				current.Post(KeyboardFirmwareUpdater.messageCallBack, state);
			}
		}
		else
		{
			result = DefWindowProcW(hwnd, uMsg, wParam, lParam);
		}
		return result;
	}

	internal unsafe static long Alienware_Peripherals_Common.?A0xf00ae088.mouseWmSettingChangeWindowWndProc(HWND__* hwnd, uint uMsg, ulong wParam, long lParam)
	{
		long result = 1L;
		if (uMsg == 26)
		{
			switch (wParam)
			{
			case 4uL:
			case 32uL:
			case 33uL:
			case 105uL:
			case 109uL:
			{
				SynchronizationContext current = SynchronizationContext.Current;
				if (current != null)
				{
					nint item = new IntPtr(lParam);
					nuint item2 = new UIntPtr(wParam);
					Tuple<nuint, nint> state = new Tuple<nuint, nint>(item2, item);
					current.Post(MouseWmSettingChangeNotifier.messageCallBack, state);
				}
				break;
			}
			case 0uL:
			case 1uL:
				return DefWindowProcW(hwnd, 26u, wParam, lParam);
			}
		}
		else
		{
			result = DefWindowProcW(hwnd, uMsg, wParam, lParam);
		}
		return result;
	}

	internal unsafe static long Alienware_Peripherals_Common.?A0x06949dd5.mouseUpdaterWindowWndProc(HWND__* hwnd, uint uMsg, ulong wParam, long lParam)
	{
		long result = 1L;
		if (uMsg == SnowMouseFirmwareUpdater._broadcastMessage)
		{
			SynchronizationContext current = SynchronizationContext.Current;
			if (current != null)
			{
				nint item = new IntPtr(lParam);
				nuint item2 = new UIntPtr(wParam);
				Tuple<nuint, nint> state = new Tuple<nuint, nint>(item2, item);
				current.Post(SnowMouseFirmwareUpdater.messageCallBack, state);
			}
		}
		else
		{
			result = DefWindowProcW(hwnd, uMsg, wParam, lParam);
		}
		return result;
	}

	internal static void <CrtImplementationDetails>.ThrowNestedModuleLoadException(System.Exception innerException, System.Exception nestedException)
	{
		throw new ModuleLoadExceptionHandlerException("A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n", innerException, nestedException);
	}

	internal static void <CrtImplementationDetails>.ThrowModuleLoadException(string errorMessage)
	{
		throw new ModuleLoadException(errorMessage);
	}

	internal static void <CrtImplementationDetails>.ThrowModuleLoadException(string errorMessage, System.Exception innerException)
	{
		throw new ModuleLoadException(errorMessage, innerException);
	}

	internal static void <CrtImplementationDetails>.RegisterModuleUninitializer(EventHandler handler)
	{
		ModuleUninitializer._ModuleUninitializer.AddHandler(handler);
	}

	internal unsafe static void <CrtImplementationDetails>.DoCallBackInDefaultDomain(delegate* unmanaged[Cdecl, Cdecl]<void*, int> function, void* cookie)
	{
		function(cookie);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __scrt_is_safe_for_managed_code()
	{
		uint _scrt_native_dllmain_reason = __scrt_native_dllmain_reason;
		if (_scrt_native_dllmain_reason != 0 && _scrt_native_dllmain_reason != 1)
		{
			return true;
		}
		return false;
	}

	[SecuritySafeCritical]
	internal unsafe static int <CrtImplementationDetails>.DefaultDomain.DoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasPerProcess()
	{
		//IL_0023: Expected I, but got I8
		if (?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A == (TriBool)2)
		{
			void** ptr = (void**)Unsafe.AsPointer(ref __xc_mp_a);
			if (Unsafe.IsAddressLessThan(ref __xc_mp_a, ref __xc_mp_z))
			{
				do
				{
					if (*(long*)ptr == 0L)
					{
						ptr = (void**)((ulong)(nint)ptr + 8uL);
						continue;
					}
					?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A = (TriBool)(-1);
					return true;
				}
				while (ptr < Unsafe.AsPointer(ref __xc_mp_z));
			}
			?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A = (TriBool)0;
			return false;
		}
		return ?hasPerProcess@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A == (TriBool)(-1);
	}

	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool <CrtImplementationDetails>.DefaultDomain.HasNative()
	{
		//IL_0023: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		if (?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A == (TriBool)2)
		{
			void** ptr = (void**)Unsafe.AsPointer(ref __xi_a);
			if (Unsafe.IsAddressLessThan(ref __xi_a, ref __xi_z))
			{
				do
				{
					if (*(long*)ptr == 0L)
					{
						ptr = (void**)((ulong)(nint)ptr + 8uL);
						continue;
					}
					?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A = (TriBool)(-1);
					return true;
				}
				while (ptr < Unsafe.AsPointer(ref __xi_z));
			}
			void** ptr2 = (void**)Unsafe.AsPointer(ref __xc_a);
			if (Unsafe.IsAddressLessThan(ref __xc_a, ref __xc_z))
			{
				do
				{
					if (*(long*)ptr2 == 0L)
					{
						ptr2 = (void**)((ulong)(nint)ptr2 + 8uL);
						continue;
					}
					?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A = (TriBool)(-1);
					return true;
				}
				while (ptr2 < Unsafe.AsPointer(ref __xc_z));
			}
			?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A = (TriBool)0;
			return false;
		}
		return ?hasNative@DefaultDomain@<CrtImplementationDetails>@@0W4TriBool@2@A == (TriBool)(-1);
	}

	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsInitialization()
	{
		int num = (((<CrtImplementationDetails>.DefaultDomain.HasPerProcess() && !?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA) || (<CrtImplementationDetails>.DefaultDomain.HasNative() && !?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA && __scrt_current_native_startup_state == 0)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool <CrtImplementationDetails>.DefaultDomain.NeedsUninitialization()
	{
		return ?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA;
	}

	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.DefaultDomain.Initialize()
	{
		//IL_000c: Expected I, but got I8
		<CrtImplementationDetails>.DoCallBackInDefaultDomain((delegate* unmanaged[Cdecl, Cdecl]<void*, int>)__unep@?DoNothing@DefaultDomain@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
	}

	internal static void ?A0xeb4f7d22.??__E?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	internal static void ?A0xeb4f7d22.??__E?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA@@YMXXZ()
	{
		?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 0;
	}

	internal static void ?A0xeb4f7d22.??__E?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA@@YMXXZ()
	{
		?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = false;
	}

	internal static void ?A0xeb4f7d22.??__E?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A@@YMXXZ()
	{
		?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)0;
	}

	internal static void ?A0xeb4f7d22.??__E?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A@@YMXXZ()
	{
		?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)0;
	}

	internal static void ?A0xeb4f7d22.??__E?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A@@YMXXZ()
	{
		?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)0;
	}

	internal static void ?A0xeb4f7d22.??__E?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A@@YMXXZ()
	{
		?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)0;
	}

	[SecuritySafeCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeVtables(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load during vtable initialization.\n");
		?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)1;
		_initterm_m((delegate*<void*>*)Unsafe.AsPointer(ref __xi_vt_a), (delegate*<void*>*)Unsafe.AsPointer(ref __xi_vt_z));
		?InitializedVtables@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)2;
	}

	[SecuritySafeCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<CrtImplementationDetails>.DefaultDomain.Initialize();
	}

	[SecuritySafeCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeNative(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load during native initialization.\n");
		__security_init_cookie();
		?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		if (!__scrt_is_safe_for_managed_code())
		{
			abort();
		}
		if (__scrt_current_native_startup_state == (__scrt_native_startup_state)1)
		{
			abort();
		}
		if (__scrt_current_native_startup_state == 0)
		{
			?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)1;
			__scrt_current_native_startup_state = (__scrt_native_startup_state)1;
			if (_initterm_e((delegate* unmanaged[Cdecl, Cdecl]<int>*)Unsafe.AsPointer(ref __xi_a), (delegate* unmanaged[Cdecl, Cdecl]<int>*)Unsafe.AsPointer(ref __xi_z)) != 0)
			{
				<CrtImplementationDetails>.ThrowModuleLoadException(gcroot<System::String ^>..PE$AAVString@System@@((gcroot<System::String ^>*)P_0));
			}
			_initterm((delegate* unmanaged[Cdecl, Cdecl]<void>*)Unsafe.AsPointer(ref __xc_a), (delegate* unmanaged[Cdecl, Cdecl]<void>*)Unsafe.AsPointer(ref __xc_z));
			__scrt_current_native_startup_state = (__scrt_native_startup_state)2;
			?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
			?InitializedNative@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)2;
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerProcess(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load during process initialization.\n");
		?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)1;
		_initatexit_m();
		_initterm_m((delegate*<void*>*)Unsafe.AsPointer(ref __xc_mp_a), (delegate*<void*>*)Unsafe.AsPointer(ref __xc_mp_z));
		?InitializedPerProcess@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)2;
		?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load during appdomain initialization.\n");
		?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)1;
		_initatexit_app_domain();
		_initterm_m((delegate*<void*>*)Unsafe.AsPointer(ref __xc_ma_a), (delegate*<void*>*)Unsafe.AsPointer(ref __xc_ma_z));
		?InitializedPerAppDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2W4Progress@2@A = (Progress)2;
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load during registration for the unload events.\n");
		<CrtImplementationDetails>.RegisterModuleUninitializer([ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)] [SecurityCritical] [PrePrepareMethod] (object A_0, EventArgs A_1) =>
		{
			if (?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA != 0 && Interlocked.Exchange(ref ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA, 1) == 0)
			{
				bool flag = Interlocked.Decrement(ref ?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0;
				<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
				if (flag)
				{
					<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
				}
			}
		});
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport._Initialize(LanguageSupport* P_0)
	{
		//IL_0041: Expected I8, but got I
		//IL_0042: Expected I, but got I8
		?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA = AppDomain.CurrentDomain.IsDefaultAppDomain();
		if (?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
		{
			?Entered@DefaultDomain@<CrtImplementationDetails>@@2_NA = true;
		}
		void* ptr = _getFiberPtrId();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					void* ptr2 = (void*)Interlocked.CompareExchange(ref Unsafe.As<void*, long>(ref __scrt_native_startup_lock), (nint)ptr, 0L);
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					Sleep(1000u);
				}
			}
			<CrtImplementationDetails>.LanguageSupport.InitializeVtables(P_0);
			if (?IsDefaultDomain@CurrentDomain@<CrtImplementationDetails>@@$$Q2_NA)
			{
				<CrtImplementationDetails>.LanguageSupport.InitializeNative(P_0);
				<CrtImplementationDetails>.LanguageSupport.InitializePerProcess(P_0);
			}
			else
			{
				num3 = (<CrtImplementationDetails>.DefaultDomain.NeedsInitialization() ? 1 : num3);
			}
		}
		finally
		{
			if (num == 0)
			{
				Interlocked.Exchange(ref Unsafe.As<void*, long>(ref __scrt_native_startup_lock), 0L);
			}
		}
		if (num3 != 0)
		{
			<CrtImplementationDetails>.LanguageSupport.InitializeDefaultAppDomain(P_0);
		}
		<CrtImplementationDetails>.LanguageSupport.InitializePerAppDomain(P_0);
		?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA = 1;
		<CrtImplementationDetails>.LanguageSupport.InitializeUninitializer(P_0);
	}

	[SecurityCritical]
	internal static void <CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain()
	{
		_app_exit_callback();
	}

	[SecurityCritical]
	internal unsafe static int <CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(void* cookie)
	{
		_exit_callback();
		?InitializedPerProcess@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		if (?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA)
		{
			_cexit();
			__scrt_current_native_startup_state = (__scrt_native_startup_state)0;
			?InitializedNativeFromCCTOR@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		}
		?InitializedNative@DefaultDomain@<CrtImplementationDetails>@@2_NA = false;
		return 0;
	}

	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain()
	{
		//IL_0029: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		if (<CrtImplementationDetails>.DefaultDomain.NeedsUninitialization())
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				<CrtImplementationDetails>.LanguageSupport._UninitializeDefaultDomain(null);
			}
			else
			{
				<CrtImplementationDetails>.DoCallBackInDefaultDomain((delegate* unmanaged[Cdecl, Cdecl]<void*, int>)__unep@?_UninitializeDefaultDomain@LanguageSupport@<CrtImplementationDetails>@@$$FCAJPEAX@Z, null);
			}
		}
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[PrePrepareMethod]
	internal static void <CrtImplementationDetails>.LanguageSupport.DomainUnload(object A_0, EventArgs A_1)
	{
		if (?Initialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA != 0 && Interlocked.Exchange(ref ?Uninitialized@CurrentDomain@<CrtImplementationDetails>@@$$Q2HA, 1) == 0)
		{
			bool flag = Interlocked.Decrement(ref ?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0;
			<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
			if (flag)
			{
				<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
	}

	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Cleanup(LanguageSupport* P_0, System.Exception innerException)
	{
		try
		{
			bool flag = Interlocked.Decrement(ref ?Count@AllDomains@<CrtImplementationDetails>@@2HA) == 0;
			<CrtImplementationDetails>.LanguageSupport.UninitializeAppDomain();
			if (flag)
			{
				<CrtImplementationDetails>.LanguageSupport.UninitializeDefaultDomain();
			}
		}
		catch (System.Exception nestedException)
		{
			<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, nestedException);
		}
		catch
		{
			<CrtImplementationDetails>.ThrowNestedModuleLoadException(innerException, null);
		}
	}

	[SecurityCritical]
	internal unsafe static LanguageSupport* <CrtImplementationDetails>.LanguageSupport.{ctor}(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.{ctor}((gcroot<System::String ^>*)P_0);
		return P_0;
	}

	[SecurityCritical]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.{dtor}(LanguageSupport* P_0)
	{
		gcroot<System::String ^>.{dtor}((gcroot<System::String ^>*)P_0);
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void <CrtImplementationDetails>.LanguageSupport.Initialize(LanguageSupport* P_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			gcroot<System::String ^>.=((gcroot<System::String ^>*)P_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref ?Count@AllDomains@<CrtImplementationDetails>@@2HA);
				flag = true;
			}
			<CrtImplementationDetails>.LanguageSupport._Initialize(P_0);
		}
		catch (System.Exception innerException)
		{
			if (flag)
			{
				<CrtImplementationDetails>.LanguageSupport.Cleanup(P_0, innerException);
			}
			<CrtImplementationDetails>.ThrowModuleLoadException(gcroot<System::String ^>..PE$AAVString@System@@((gcroot<System::String ^>*)P_0), innerException);
		}
		catch
		{
			if (flag)
			{
				<CrtImplementationDetails>.LanguageSupport.Cleanup(P_0, null);
			}
			<CrtImplementationDetails>.ThrowModuleLoadException(gcroot<System::String ^>..PE$AAVString@System@@((gcroot<System::String ^>*)P_0), null);
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	unsafe static <Module>()
	{
		Unsafe.SkipInit(out LanguageSupport languageSupport);
		<CrtImplementationDetails>.LanguageSupport.{ctor}(&languageSupport);
		try
		{
			<CrtImplementationDetails>.LanguageSupport.Initialize(&languageSupport);
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<LanguageSupport*, void>)(&<CrtImplementationDetails>.LanguageSupport.{dtor}), &languageSupport);
			throw;
		}
		<CrtImplementationDetails>.LanguageSupport.{dtor}(&languageSupport);
	}

	[SecuritySafeCritical]
	internal unsafe static string gcroot<System::String ^>..PE$AAVString@System@@(gcroot<System::String ^>* P_0)
	{
		//IL_0009: Expected I, but got I8
		nint num = new IntPtr((void*)(*(ulong*)P_0));
		return (string)((GCHandle)num).Target;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static gcroot<System::String ^>* gcroot<System::String ^>.=(gcroot<System::String ^>* P_0, string t)
	{
		//IL_0009: Expected I, but got I8
		nint num = new IntPtr((void*)(*(ulong*)P_0));
		GCHandle gCHandle = (GCHandle)num;
		gCHandle.Target = t;
		return P_0;
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void gcroot<System::String ^>.{dtor}(gcroot<System::String ^>* P_0)
	{
		//IL_0009: Expected I, but got I8
		nint num = new IntPtr((void*)(*(ulong*)P_0));
		((GCHandle)num).Free();
		*(long*)P_0 = 0L;
	}

	[DebuggerStepThrough]
	[SecuritySafeCritical]
	internal unsafe static gcroot<System::String ^>* gcroot<System::String ^>.{ctor}(gcroot<System::String ^>* P_0)
	{
		//IL_0015: Expected I8, but got I
		*(long*)P_0 = (nint)((IntPtr)(nint)GCHandle.Alloc(null)).ToPointer();
		return P_0;
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static ValueType _CPPCLI_IMPL_DETAILS.AtExitLock._handle()
	{
		if (?_lock@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0PEAXEA != null)
		{
			nint value = new IntPtr(?_lock@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0PEAXEA);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _CPPCLI_IMPL_DETAILS.AtExitLock._lock_Construct(object value)
	{
		//IL_0007: Expected I, but got I8
		?_lock@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0PEAXEA = null;
		_CPPCLI_IMPL_DETAILS.AtExitLock._lock_Set(value);
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _CPPCLI_IMPL_DETAILS.AtExitLock._lock_Set(object value)
	{
		ValueType valueType = _CPPCLI_IMPL_DETAILS.AtExitLock._handle();
		if (valueType == null)
		{
			?_lock@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0PEAXEA = ((IntPtr)GCHandle.ToIntPtr((GCHandle)(object)GCHandle.Alloc(value))).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = value;
		}
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal static object _CPPCLI_IMPL_DETAILS.AtExitLock._lock_Get()
	{
		ValueType valueType = _CPPCLI_IMPL_DETAILS.AtExitLock._handle();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void _CPPCLI_IMPL_DETAILS.AtExitLock._lock_Destruct()
	{
		//IL_001b: Expected I, but got I8
		ValueType valueType = _CPPCLI_IMPL_DETAILS.AtExitLock._handle();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			?_lock@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0PEAXEA = null;
		}
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _CPPCLI_IMPL_DETAILS.AtExitLock.IsInitialized()
	{
		return _CPPCLI_IMPL_DETAILS.AtExitLock._lock_Get() != null;
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void _CPPCLI_IMPL_DETAILS.AtExitLock.AddRef()
	{
		if (!_CPPCLI_IMPL_DETAILS.AtExitLock.IsInitialized())
		{
			_CPPCLI_IMPL_DETAILS.AtExitLock._lock_Construct(new object());
			?_ref_count@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0HA = 0;
		}
		?_ref_count@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0HA++;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _CPPCLI_IMPL_DETAILS.AtExitLock.RemoveRef()
	{
		?_ref_count@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0HA += -1;
		if (?_ref_count@AtExitLock@_CPPCLI_IMPL_DETAILS@@$$Q0HA == 0)
		{
			_CPPCLI_IMPL_DETAILS.AtExitLock._lock_Destruct();
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _CPPCLI_IMPL_DETAILS.AtExitLock.Enter()
	{
		Monitor.Enter(_CPPCLI_IMPL_DETAILS.AtExitLock._lock_Get());
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void _CPPCLI_IMPL_DETAILS.AtExitLock.Exit()
	{
		Monitor.Exit(_CPPCLI_IMPL_DETAILS.AtExitLock._lock_Get());
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool ?A0xdf32f105.__global_lock()
	{
		bool result = false;
		if (_CPPCLI_IMPL_DETAILS.AtExitLock.IsInitialized())
		{
			_CPPCLI_IMPL_DETAILS.AtExitLock.Enter();
			result = true;
		}
		return result;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool ?A0xdf32f105.__global_unlock()
	{
		bool result = false;
		if (_CPPCLI_IMPL_DETAILS.AtExitLock.IsInitialized())
		{
			_CPPCLI_IMPL_DETAILS.AtExitLock.Exit();
			result = true;
		}
		return result;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool ?A0xdf32f105.__alloc_global_lock()
	{
		_CPPCLI_IMPL_DETAILS.AtExitLock.AddRef();
		return _CPPCLI_IMPL_DETAILS.AtExitLock.IsInitialized();
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void ?A0xdf32f105.__dealloc_global_lock()
	{
		_CPPCLI_IMPL_DETAILS.AtExitLock.RemoveRef();
	}

	[SecurityCritical]
	internal unsafe static int _atexit_helper(delegate*<void> func, ulong* __pexit_list_size, delegate*<void>** __ponexitend_e, delegate*<void>** __ponexitbegin_e)
	{
		//IL_0004: Expected I, but got I8
		//IL_00e7: Expected I8, but got I
		//IL_00ec: Expected I, but got I8
		//IL_00f7: Expected I8, but got I
		//IL_00ff: Expected I8, but got I
		//IL_001b: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		//IL_0029: Expected I8, but got I
		//IL_007b: Expected I, but got I8
		delegate*<void> obj = null;
		if (func == (delegate*<void>)null)
		{
			return -1;
		}
		if (?A0xdf32f105.__global_lock())
		{
			try
			{
				delegate*<void>* ptr = (delegate*<void>*)DecodePointer((void*)(*(ulong*)__ponexitbegin_e));
				delegate*<void>* ptr2 = (delegate*<void>*)DecodePointer((void*)(*(ulong*)__ponexitend_e));
				long num = (nint)((byte*)ptr2 - (nuint)ptr);
				if (*__pexit_list_size - 1 < (ulong)(num >>> 3))
				{
					try
					{
						ulong num2 = *__pexit_list_size * 8;
						ulong num3 = ((num2 < 4096) ? num2 : 4096);
						nint cb = new IntPtr((int)(num2 + num3));
						nint pv = new IntPtr(ptr);
						nint num4 = Marshal.ReAllocHGlobal(pv, cb);
						ptr2 = (delegate*<void>*)((nint)((IntPtr)num4).ToPointer() + num);
						ptr = (delegate*<void>*)((IntPtr)num4).ToPointer();
						ulong num5 = *__pexit_list_size;
						ulong num6 = ((512 < num5) ? 512 : num5);
						*__pexit_list_size = num5 + num6;
					}
					catch (OutOfMemoryException)
					{
						nint cb2 = new IntPtr((int)(*__pexit_list_size * 8 + 12));
						nint pv2 = new IntPtr(ptr);
						nint num7 = Marshal.ReAllocHGlobal(pv2, cb2);
						ptr2 = (delegate*<void>*)((byte*)((IntPtr)num7).ToPointer() - (nuint)ptr + (nuint)ptr2);
						ptr = (delegate*<void>*)((IntPtr)num7).ToPointer();
						*__pexit_list_size += 4uL;
					}
				}
				*(long*)ptr2 = (nint)func;
				ptr2 = (delegate*<void>*)((ulong)(nint)ptr2 + 8uL);
				obj = func;
				*(long*)__ponexitbegin_e = (nint)EncodePointer(ptr);
				*(long*)__ponexitend_e = (nint)EncodePointer(ptr2);
			}
			catch (OutOfMemoryException)
			{
			}
			finally
			{
				?A0xdf32f105.__global_unlock();
			}
			if (obj != (delegate*<void>)null)
			{
				return 0;
			}
		}
		return -1;
	}

	[SecurityCritical]
	internal unsafe static void _exit_callback()
	{
		//IL_003d: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		//IL_005c: Expected I8, but got I
		if (?A0xdf32f105.__exit_list_size == 0L)
		{
			return;
		}
		delegate*<void>* ptr = (delegate*<void>*)DecodePointer(?A0xdf32f105.__onexitbegin_m);
		delegate*<void>* ptr2 = (delegate*<void>*)DecodePointer(?A0xdf32f105.__onexitend_m);
		if ((nint)ptr != -1L && ptr != null && ptr2 != null)
		{
			delegate*<void>* ptr3 = ptr;
			delegate*<void>* ptr4 = ptr2;
			while (true)
			{
				ptr2 = (delegate*<void>*)((ulong)(nint)ptr2 - 8uL);
				if (ptr2 < ptr)
				{
					break;
				}
				if (*(long*)ptr2 != (nint)EncodePointer(null))
				{
					void* ptr5 = DecodePointer((void*)(*(ulong*)ptr2));
					*(long*)ptr2 = (nint)EncodePointer(null);
					((delegate*<void>)ptr5)();
					delegate*<void>* ptr6 = (delegate*<void>*)DecodePointer(?A0xdf32f105.__onexitbegin_m);
					delegate*<void>* ptr7 = (delegate*<void>*)DecodePointer(?A0xdf32f105.__onexitend_m);
					if (ptr3 != ptr6 || ptr4 != ptr7)
					{
						ptr3 = ptr6;
						ptr = ptr6;
						ptr4 = ptr7;
						ptr2 = ptr7;
					}
				}
			}
			nint hglobal = new IntPtr(ptr);
			Marshal.FreeHGlobal(hglobal);
		}
		?A0xdf32f105.__dealloc_global_lock();
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int _initatexit_m()
	{
		int result = 0;
		if (?A0xdf32f105.__alloc_global_lock())
		{
			?A0xdf32f105.__onexitbegin_m = (delegate*<void>*)EncodePointer(((IntPtr)Marshal.AllocHGlobal(256)).ToPointer());
			?A0xdf32f105.__onexitend_m = ?A0xdf32f105.__onexitbegin_m;
			?A0xdf32f105.__exit_list_size = 32uL;
			result = 1;
		}
		return result;
	}

	internal unsafe static delegate*<int> _onexit_m(delegate*<int> _Function)
	{
		//IL_000f: Expected I, but got I8
		//IL_000c->IL000e: Incompatible stack types: I vs I8
		return (delegate*<int>)((_atexit_m((delegate*<void>)_Function) == -1) ? 0 : ((nint)_Function));
	}

	[SecurityCritical]
	internal unsafe static int _atexit_m(delegate*<void> func)
	{
		return _atexit_helper((delegate*<void>)EncodePointer(func), (ulong*)Unsafe.AsPointer(ref ?A0xdf32f105.__exit_list_size), (delegate*<void>**)Unsafe.AsPointer(ref ?A0xdf32f105.__onexitend_m), (delegate*<void>**)Unsafe.AsPointer(ref ?A0xdf32f105.__onexitbegin_m));
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int _initatexit_app_domain()
	{
		if (?A0xdf32f105.__alloc_global_lock())
		{
			__onexitbegin_app_domain = (delegate*<void>*)EncodePointer(((IntPtr)Marshal.AllocHGlobal(256)).ToPointer());
			__onexitend_app_domain = __onexitbegin_app_domain;
			__exit_list_size_app_domain = 32uL;
		}
		return 1;
	}

	[SecurityCritical]
	internal unsafe static void _app_exit_callback()
	{
		//IL_0036: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0056: Expected I, but got I8
		//IL_0065: Expected I, but got I8
		//IL_006d: Expected I, but got I8
		//IL_006e: Expected I8, but got I
		if (__exit_list_size_app_domain == 0L)
		{
			return;
		}
		delegate*<void>* ptr = (delegate*<void>*)DecodePointer(__onexitbegin_app_domain);
		delegate*<void>* ptr2 = (delegate*<void>*)DecodePointer(__onexitend_app_domain);
		try
		{
			if ((nint)ptr == -1L || ptr == null || ptr2 == null)
			{
				return;
			}
			delegate*<void> obj = null;
			delegate*<void>* ptr3 = ptr;
			delegate*<void>* ptr4 = ptr2;
			while (true)
			{
				delegate*<void>* ptr5 = null;
				delegate*<void>* ptr6 = null;
				do
				{
					ptr2 = (delegate*<void>*)((ulong)(nint)ptr2 - 8uL);
				}
				while (ptr2 >= ptr && *(long*)ptr2 == (nint)EncodePointer(null));
				if (ptr2 >= ptr)
				{
					void* ptr7 = DecodePointer((void*)(*(ulong*)ptr2));
					*(long*)ptr2 = (nint)EncodePointer(null);
					((delegate*<void>)ptr7)();
					delegate*<void>* ptr8 = (delegate*<void>*)DecodePointer(__onexitbegin_app_domain);
					delegate*<void>* ptr9 = (delegate*<void>*)DecodePointer(__onexitend_app_domain);
					if (ptr3 != ptr8 || ptr4 != ptr9)
					{
						ptr3 = ptr8;
						ptr = ptr8;
						ptr4 = ptr9;
						ptr2 = ptr9;
					}
					continue;
				}
				break;
			}
		}
		finally
		{
			nint hglobal = new IntPtr(ptr);
			Marshal.FreeHGlobal(hglobal);
			?A0xdf32f105.__dealloc_global_lock();
		}
	}

	[SecurityCritical]
	internal unsafe static delegate*<int> _onexit_m_appdomain(delegate*<int> _Function)
	{
		//IL_000f: Expected I, but got I8
		//IL_000c->IL000e: Incompatible stack types: I vs I8
		return (delegate*<int>)((_atexit_m_appdomain((delegate*<void>)_Function) == -1) ? 0 : ((nint)_Function));
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int _atexit_m_appdomain(delegate*<void> func)
	{
		return _atexit_helper((delegate*<void>)EncodePointer(func), (ulong*)Unsafe.AsPointer(ref __exit_list_size_app_domain), (delegate*<void>**)Unsafe.AsPointer(ref __onexitend_app_domain), (delegate*<void>**)Unsafe.AsPointer(ref __onexitbegin_app_domain));
	}

	[DllImport("KERNEL32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	public unsafe static extern void* DecodePointer(void* _Ptr);

	[DllImport("KERNEL32.dll")]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	public unsafe static extern void* EncodePointer(void* _Ptr);

	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int _initterm_e(delegate* unmanaged[Cdecl, Cdecl]<int>* pfbegin, delegate* unmanaged[Cdecl, Cdecl]<int>* pfend)
	{
		//IL_001c: Expected I, but got I8
		//IL_0015: Expected I, but got I8
		int num = 0;
		if (pfbegin < pfend)
		{
			while (num == 0)
			{
				ulong num2 = *(ulong*)pfbegin;
				if (num2 != 0L)
				{
					num = ((delegate* unmanaged[Cdecl, Cdecl]<int>)num2)();
				}
				pfbegin = (delegate* unmanaged[Cdecl, Cdecl]<int>*)((ulong)(nint)pfbegin + 8uL);
				if (pfbegin >= pfend)
				{
					break;
				}
			}
		}
		return num;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _initterm(delegate* unmanaged[Cdecl, Cdecl]<void>* pfbegin, delegate* unmanaged[Cdecl, Cdecl]<void>* pfend)
	{
		//IL_0016: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		if (pfbegin >= pfend)
		{
			return;
		}
		do
		{
			ulong num = *(ulong*)pfbegin;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<void>)num)();
			}
			pfbegin = (delegate* unmanaged[Cdecl, Cdecl]<void>*)((ulong)(nint)pfbegin + 8uL);
		}
		while (pfbegin < pfend);
	}

	[DebuggerStepThrough]
	internal static ModuleHandle <CrtImplementationDetails>.ThisModule.Handle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	[SecurityCritical]
	[DebuggerStepThrough]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void _initterm_m(delegate*<void*>* pfbegin, delegate*<void*>* pfend)
	{
		//IL_001c: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		if (pfbegin >= pfend)
		{
			return;
		}
		do
		{
			ulong num = *(ulong*)pfbegin;
			if (num != 0L)
			{
				<CrtImplementationDetails>.ThisModule.ResolveMethod<void const * __clrcall(void)>((delegate*<void*>)num)();
			}
			pfbegin = (delegate*<void*>*)((ulong)(nint)pfbegin + 8uL);
		}
		while (pfbegin < pfend);
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static delegate*<void*> <CrtImplementationDetails>.ThisModule.ResolveMethod<void const * __clrcall(void)>(delegate*<void*> methodToken)
	{
		return (delegate*<void*>)((IntPtr)<CrtImplementationDetails>.ThisModule.Handle().ResolveMethodHandle((int)methodToken).GetFunctionPointer()).ToPointer();
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	[SecurityCritical]
	internal unsafe static void ___CxxCallUnwindDtor(delegate*<void*, void> pDtor, void* pThis)
	{
		try
		{
			pDtor(pThis);
		}
		catch when (__FrameUnwindFilter((_EXCEPTION_POINTERS*)Marshal.GetExceptionPointers()) != 0)
		{
		}
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	[SecurityCritical]
	internal unsafe static void ___CxxCallUnwindDelDtor(delegate*<void*, void> pDtor, void* pThis)
	{
		try
		{
			pDtor(pThis);
		}
		catch when (__FrameUnwindFilter((_EXCEPTION_POINTERS*)Marshal.GetExceptionPointers()) != 0)
		{
		}
	}

	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal unsafe static void ___CxxCallUnwindVecDtor(delegate*<void*, ulong, int, delegate*<void*, void>, void> pVecDtor, void* ptr, ulong size, int count, delegate*<void*, void> pDtor)
	{
		try
		{
			pVecDtor(ptr, size, count, pDtor);
		}
		catch when (__FrameUnwindFilter((_EXCEPTION_POINTERS*)Marshal.GetExceptionPointers()) != 0)
		{
		}
	}

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern long DefWindowProcW(HWND__* P_0, uint P_1, ulong P_2, long P_3);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* RegisterDeviceNotificationW(void* P_0, void* P_1, uint P_2);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int UnregisterClassW(char* P_0, HINSTANCE__* P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern HWND__* CreateWindowExW(uint P_0, char* P_1, char* P_2, uint P_3, int P_4, int P_5, int P_6, int P_7, HWND__* P_8, HMENU__* P_9, HINSTANCE__* P_10, void* P_11);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern ushort RegisterClassExW(tagWNDCLASSEXW* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern HINSTANCE__* GetModuleHandleW(char* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern uint CM_Get_DevNode_PropertyW(uint P_0, _DEVPROPKEY* P_1, uint* P_2, byte* P_3, uint* P_4, uint P_5);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int SetupDiEnumDeviceInfo(void* P_0, uint P_1, _SP_DEVINFO_DATA* P_2);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int SetupDiDestroyDeviceInfoList(void* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void free(void* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int SetupDiGetDeviceInterfaceDetailW(void* P_0, _SP_DEVICE_INTERFACE_DATA* P_1, _SP_DEVICE_INTERFACE_DETAIL_DATA_W* P_2, uint P_3, uint* P_4, _SP_DEVINFO_DATA* P_5);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int SetupDiEnumDeviceInterfaces(void* P_0, _SP_DEVINFO_DATA* P_1, _GUID* P_2, uint P_3, _SP_DEVICE_INTERFACE_DATA* P_4);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* malloc(ulong P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* SetupDiGetClassDevsW(_GUID* P_0, char* P_1, HWND__* P_2, uint P_3);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void HidD_GetHidGuid(_GUID* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int CloseHandle(void* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern byte HidD_FreePreparsedData(_HIDP_PREPARSED_DATA* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern byte HidD_GetAttributes(void* P_0, _HIDD_ATTRIBUTES* P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int HidP_GetCaps(_HIDP_PREPARSED_DATA* P_0, _HIDP_CAPS* P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern byte HidD_GetPreparsedData(void* P_0, _HIDP_PREPARSED_DATA** P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* CreateFileW(char* P_0, uint P_1, uint P_2, _SECURITY_ATTRIBUTES* P_3, uint P_4, uint P_5, void* P_6);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern byte HidD_GetFeature(void* P_0, void* P_1, uint P_2);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern byte HidD_SetFeature(void* P_0, void* P_1, uint P_2);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int CancelIoEx(void* P_0, _OVERLAPPED* P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int GetOverlappedResult(void* P_0, _OVERLAPPED* P_1, uint* P_2, int P_3);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern uint WaitForMultipleObjects(uint P_0, void** P_1, int P_2, uint P_3);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern uint GetLastError();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* CreateEventW(_SECURITY_ATTRIBUTES* P_0, int P_1, int P_2, char* P_3);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int ReadFile(void* P_0, void* P_1, uint P_2, uint* P_3, _OVERLAPPED* P_4);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int WriteFile(void* P_0, void* P_1, uint P_2, uint* P_3, _OVERLAPPED* P_4);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void Sleep(uint P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern uint RegisterWindowMessageW(char* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* _getFiberPtrId();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void _cexit();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void abort();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void __security_init_cookie();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS* P_0);
}
namespace vc.cppcli.attributes.?A0xbeca459b
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal class CppInlineNamespaceAttribute : Attribute
	{
		public CppInlineNamespaceAttribute(string A_0)
		{
		}
	}
}
namespace vc.cppcli.modopts
{
	internal class IsChar16_t
	{
	}
	internal class IsChar32_t
	{
	}
	internal class ThisPointer
	{
	}
}
[NativeCppClass]
internal enum _EXCEPTION_DISPOSITION
{

}
[NativeCppClass]
internal enum _SID_NAME_USE
{

}
[NativeCppClass]
internal enum _ACL_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _AUDIT_EVENT_TYPE
{

}
[NativeCppClass]
internal enum _ACCESS_REASON_TYPE
{

}
[NativeCppClass]
internal enum _SECURITY_IMPERSONATION_LEVEL
{

}
[NativeCppClass]
internal enum _TOKEN_TYPE
{

}
[NativeCppClass]
internal enum _TOKEN_ELEVATION_TYPE
{

}
[NativeCppClass]
internal enum _TOKEN_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _MANDATORY_LEVEL
{

}
[NativeCppClass]
internal enum _SE_IMAGE_SIGNATURE_TYPE
{

}
[NativeCppClass]
internal enum _SE_LEARNING_MODE_DATA_TYPE
{

}
[NativeCppClass]
internal enum _HARDWARE_COUNTER_TYPE
{

}
[NativeCppClass]
internal enum _PROCESS_MITIGATION_POLICY
{

}
[NativeCppClass]
internal enum _JOBOBJECT_RATE_CONTROL_TOLERANCE
{

}
[NativeCppClass]
internal enum _JOBOBJECT_RATE_CONTROL_TOLERANCE_INTERVAL
{

}
[NativeCppClass]
internal enum JOB_OBJECT_NET_RATE_CONTROL_FLAGS
{

}
[NativeCppClass]
internal enum JOB_OBJECT_IO_RATE_CONTROL_FLAGS
{

}
[NativeCppClass]
internal enum JOBOBJECT_IO_ATTRIBUTION_CONTROL_FLAGS
{

}
[NativeCppClass]
internal enum _JOBOBJECTINFOCLASS
{

}
[NativeCppClass]
internal enum _SERVERSILO_STATE
{

}
[NativeCppClass]
internal enum _FIRMWARE_TYPE
{

}
[NativeCppClass]
internal enum _LOGICAL_PROCESSOR_RELATIONSHIP
{

}
[NativeCppClass]
internal enum _PROCESSOR_CACHE_TYPE
{

}
[NativeCppClass]
internal enum _CPU_SET_INFORMATION_TYPE
{

}
[NativeCppClass]
internal enum MEM_EXTENDED_PARAMETER_TYPE
{

}
[NativeCppClass]
internal enum MEM_SECTION_EXTENDED_PARAMETER_TYPE
{

}
[NativeCppClass]
internal enum _SharedVirtualDiskSupportType
{

}
[NativeCppClass]
internal enum _SharedVirtualDiskHandleState
{

}
[NativeCppClass]
internal enum _SYSTEM_POWER_STATE
{

}
[NativeCppClass]
internal enum _DEVICE_POWER_STATE
{

}
[NativeCppClass]
internal enum _MONITOR_DISPLAY_STATE
{

}
[NativeCppClass]
internal enum _USER_ACTIVITY_PRESENCE
{

}
[NativeCppClass]
internal enum _POWER_REQUEST_TYPE
{

}
[NativeCppClass]
internal enum _POWER_MONITOR_REQUEST_TYPE
{

}
[NativeCppClass]
internal enum _POWER_PLATFORM_ROLE
{

}
[NativeCppClass]
internal enum _HIBERFILE_BUCKET_SIZE
{

}
[NativeCppClass]
internal enum IMAGE_AUX_SYMBOL_TYPE
{

}
[NativeCppClass]
internal enum ARM64_FNPDATA_FLAGS
{

}
[NativeCppClass]
internal enum ARM64_FNPDATA_CR
{

}
[NativeCppClass]
internal enum IMPORT_OBJECT_TYPE
{

}
[NativeCppClass]
internal enum IMPORT_OBJECT_NAME_TYPE
{

}
[NativeCppClass]
internal enum ReplacesCorHdrNumericDefines
{

}
[NativeCppClass]
internal enum _RTL_UMS_THREAD_INFO_CLASS
{

}
[NativeCppClass]
internal enum _RTL_UMS_SCHEDULER_REASON
{

}
[NativeCppClass]
internal enum _OS_DEPLOYEMENT_STATE_VALUES
{

}
[NativeCppClass]
internal enum _IMAGE_POLICY_ENTRY_TYPE
{

}
[NativeCppClass]
internal enum _IMAGE_POLICY_ID
{

}
[NativeCppClass]
internal enum _HEAP_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _ACTIVATION_CONTEXT_INFO_CLASS
{

}
[NativeCppClass]
internal enum _CM_SERVICE_NODE_TYPE
{

}
[NativeCppClass]
internal enum _CM_SERVICE_LOAD_TYPE
{

}
[NativeCppClass]
internal enum _CM_ERROR_CONTROL_TYPE
{

}
[NativeCppClass]
internal enum _TAPE_DRIVE_PROBLEM_TYPE
{

}
[NativeCppClass]
internal enum _TRANSACTION_OUTCOME
{

}
[NativeCppClass]
internal enum _TRANSACTION_STATE
{

}
[NativeCppClass]
internal enum _TRANSACTION_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _TRANSACTIONMANAGER_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _RESOURCEMANAGER_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _ENLISTMENT_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _KTMOBJECT_TYPE
{

}
[NativeCppClass]
internal enum _TP_CALLBACK_PRIORITY
{

}
[NativeCppClass]
internal enum DPI_AWARENESS
{

}
[NativeCppClass]
internal enum DPI_HOSTING_BEHAVIOR
{

}
[NativeCppClass]
internal enum _FINDEX_INFO_LEVELS
{

}
[NativeCppClass]
internal enum _FINDEX_SEARCH_OPS
{

}
[NativeCppClass]
internal enum _READ_DIRECTORY_NOTIFY_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _GET_FILEEX_INFO_LEVELS
{

}
[NativeCppClass]
internal enum _FILE_INFO_BY_HANDLE_CLASS
{

}
[NativeCppClass]
internal enum _STREAM_INFO_LEVELS
{

}
[NativeCppClass]
internal enum _THREAD_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _PROCESS_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _PROCESS_MEMORY_EXHAUSTION_TYPE
{

}
[NativeCppClass]
internal enum _COMPUTER_NAME_FORMAT
{

}
[NativeCppClass]
internal enum _MEMORY_RESOURCE_NOTIFICATION_TYPE
{

}
[NativeCppClass]
internal enum OFFER_PRIORITY
{

}
[NativeCppClass]
internal enum WIN32_MEMORY_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum _DEP_SYSTEM_POLICY_TYPE
{

}
[NativeCppClass]
internal enum _PROC_THREAD_ATTRIBUTE_NUM
{

}
[NativeCppClass]
internal enum _COPYFILE2_MESSAGE_TYPE
{

}
[NativeCppClass]
internal enum _COPYFILE2_MESSAGE_ACTION
{

}
[NativeCppClass]
internal enum _COPYFILE2_COPY_PHASE
{

}
[NativeCppClass]
internal enum _PRIORITY_HINT
{

}
[NativeCppClass]
internal enum _FILE_ID_TYPE
{

}
[NativeCppClass]
internal enum DISPLAYCONFIG_TOPOLOGY_ID
{

}
[NativeCppClass]
internal enum _DISPLAYCONFIG_COLOR_ENCODING
{

}
[NativeCppClass]
internal enum DIALOG_CONTROL_DPI_CHANGE_BEHAVIORS
{

}
[NativeCppClass]
internal enum DIALOG_DPI_CHANGE_BEHAVIORS
{

}
[NativeCppClass]
internal enum tagPOINTER_INPUT_TYPE
{

}
[NativeCppClass]
internal enum tagPOINTER_BUTTON_CHANGE_TYPE
{

}
[NativeCppClass]
internal enum tagFEEDBACK_TYPE
{

}
[NativeCppClass]
internal enum tagHANDEDNESS
{

}
[NativeCppClass]
internal enum tagPOINTER_DEVICE_TYPE
{

}
[NativeCppClass]
internal enum tagPOINTER_DEVICE_CURSOR_TYPE
{

}
[NativeCppClass]
internal enum tagINPUT_MESSAGE_DEVICE_TYPE
{

}
[NativeCppClass]
internal enum tagINPUT_MESSAGE_ORIGIN_ID
{

}
[NativeCppClass]
internal enum tagAR_STATE
{

}
[NativeCppClass]
internal enum ORIENTATION_PREFERENCE
{

}
[NativeCppClass]
internal enum SYSNLS_FUNCTION
{

}
[NativeCppClass]
internal enum SYSGEOTYPE
{

}
[NativeCppClass]
internal enum SYSGEOCLASS
{

}
[NativeCppClass]
internal enum _NORM_FORM
{

}
[NativeCppClass]
internal enum _RPC_HTTP_REDIRECTOR_STAGE
{

}
[NativeCppClass]
internal enum RPC_ADDRESS_CHANGE_TYPE
{

}
[NativeCppClass]
internal enum _LRPC_SYSTEM_HANDLE_MARSHAL_DIRECTION
{

}
[NativeCppClass]
internal enum RpcProxyPerfCounters
{

}
[NativeCppClass]
internal enum _RPC_NOTIFICATION_TYPES
{

}
[NativeCppClass]
internal enum _RPC_ASYNC_EVENT
{

}
[NativeCppClass]
internal enum tagExtendedErrorParamTypes
{

}
[NativeCppClass]
internal enum tagRpcLocalAddressFormat
{

}
[NativeCppClass]
internal enum tagRpcCallType
{

}
[NativeCppClass]
internal enum tagRpcCallClientLocality
{

}
[NativeCppClass]
internal enum _RPC_NOTIFICATIONS
{

}
[NativeCppClass]
internal enum ASSOCCLASS
{

}
[NativeCppClass]
internal enum SHSTOCKICONID
{

}
[StructLayout(LayoutKind.Auto)]
[NativeCppClass]
internal struct CertKeyType : Enum
{
	public uint value__;
}
[NativeCppClass]
internal enum _USER_MARSHAL_CB_TYPE
{

}
[NativeCppClass]
internal enum _IDL_CS_CONVERT
{

}
[NativeCppClass]
internal enum _system_handle_t
{

}
[NativeCppClass]
internal enum tagMEMCTX
{

}
[NativeCppClass]
internal enum tagCLSCTX
{

}
[NativeCppClass]
internal enum tagMSHLFLAGS
{

}
[NativeCppClass]
internal enum tagMSHCTX
{

}
[NativeCppClass]
internal enum tagDVASPECT
{

}
[NativeCppClass]
internal enum tagSTGC
{

}
[NativeCppClass]
internal enum tagSTGMOVE
{

}
[NativeCppClass]
internal enum tagSTATFLAG
{

}
[NativeCppClass]
internal enum VARENUM
{

}
[NativeCppClass]
internal enum tagTYSPEC
{

}
[NativeCppClass]
internal enum _STORAGE_MEDIA_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_BUS_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_QUERY_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_SET_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_PROPERTY_ID
{

}
[NativeCppClass]
internal enum _STORAGE_PORT_CODE_SET
{

}
[NativeCppClass]
internal enum _STORAGE_IDENTIFIER_CODE_SET
{

}
[NativeCppClass]
internal enum _STORAGE_IDENTIFIER_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_ID_NAA_FORMAT
{

}
[NativeCppClass]
internal enum _STORAGE_ASSOCIATION_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_RPMB_FRAME_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_CRYPTO_ALGORITHM_ID
{

}
[NativeCppClass]
internal enum _STORAGE_CRYPTO_KEY_SIZE
{

}
[NativeCppClass]
internal enum _STORAGE_TIER_MEDIA_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_TIER_CLASS
{

}
[NativeCppClass]
internal enum _STORAGE_PROTOCOL_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_PROTOCOL_NVME_DATA_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_PROTOCOL_ATA_DATA_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_PROTOCOL_UFS_DATA_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_DEVICE_FORM_FACTOR
{

}
[NativeCppClass]
internal enum _STORAGE_COMPONENT_HEALTH_STATUS
{

}
[NativeCppClass]
internal enum _STORAGE_DISK_HEALTH_STATUS
{

}
[NativeCppClass]
internal enum _STORAGE_DISK_OPERATIONAL_STATUS
{

}
[NativeCppClass]
internal enum _STORAGE_OPERATIONAL_STATUS_REASON
{

}
[NativeCppClass]
internal enum _STORAGE_ZONED_DEVICE_TYPES
{

}
[NativeCppClass]
internal enum _STORAGE_ZONE_TYPES
{

}
[NativeCppClass]
internal enum _STORAGE_ZONES_ATTRIBUTES
{

}
[NativeCppClass]
internal enum _STORAGE_ZONE_CONDITION
{

}
[NativeCppClass]
internal enum _STORAGE_DIAGNOSTIC_LEVEL
{

}
[NativeCppClass]
internal enum _STORAGE_DIAGNOSTIC_TARGET_TYPE
{

}
[NativeCppClass]
internal enum _DEVICE_INTERNAL_STATUS_DATA_REQUEST_TYPE
{

}
[NativeCppClass]
internal enum _DEVICE_INTERNAL_STATUS_DATA_SET
{

}
[NativeCppClass]
internal enum _WRITE_CACHE_TYPE
{

}
[NativeCppClass]
internal enum _WRITE_CACHE_ENABLE
{

}
[NativeCppClass]
internal enum _WRITE_CACHE_CHANGE
{

}
[NativeCppClass]
internal enum _WRITE_THROUGH
{

}
[NativeCppClass]
internal enum _DEVICEDUMP_COLLECTION_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_POWERUP_REASON_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_DEVICE_POWER_CAP_UNITS
{

}
[NativeCppClass]
internal enum _STORAGE_RPMB_COMMAND_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_COUNTER_TYPE
{

}
[NativeCppClass]
internal enum _STORAGE_ATTRIBUTE_MGMT_ACTION
{

}
[NativeCppClass]
internal enum _SCM_REGION_FLAG
{

}
[NativeCppClass]
internal enum _SCM_PD_QUERY_TYPE
{

}
[NativeCppClass]
internal enum _SCM_PD_PROPERTY_ID
{

}
[NativeCppClass]
internal enum _SCM_PD_HEALTH_STATUS
{

}
[NativeCppClass]
internal enum _SCM_PD_OPERATIONAL_STATUS
{

}
[NativeCppClass]
internal enum _SCM_PD_OPERATIONAL_STATUS_REASON
{

}
[NativeCppClass]
internal enum _SCM_PD_MEDIA_REINITIALIZATION_STATUS
{

}
[NativeCppClass]
internal enum _MEDIA_TYPE
{

}
[NativeCppClass]
internal enum _PARTITION_STYLE
{

}
[NativeCppClass]
internal enum _DETECTION_TYPE
{

}
[NativeCppClass]
internal enum _BIN_TYPES
{

}
[NativeCppClass]
internal enum _ELEMENT_TYPE
{

}
[NativeCppClass]
internal enum _CHANGER_DEVICE_PROBLEM_TYPE
{

}
[NativeCppClass]
internal enum _SHRINK_VOLUME_REQUEST_TYPES
{

}
[NativeCppClass]
internal enum _CSV_CONTROL_OP
{

}
[NativeCppClass]
internal enum _CSVFS_DISK_CONNECTIVITY
{

}
[NativeCppClass]
internal enum _STORAGE_RESERVE_ID
{

}
[NativeCppClass]
internal enum _QUERY_FILE_LAYOUT_FILTER_TYPE
{

}
[NativeCppClass]
internal enum _FILE_STORAGE_TIER_MEDIA_TYPE
{

}
[NativeCppClass]
internal enum _FILE_STORAGE_TIER_CLASS
{

}
[NativeCppClass]
internal enum _REFS_SMR_VOLUME_GC_STATE
{

}
[NativeCppClass]
internal enum _REFS_SMR_VOLUME_GC_ACTION
{

}
[NativeCppClass]
internal enum _REFS_SMR_VOLUME_GC_METHOD
{

}
[NativeCppClass]
internal enum _VIRTUAL_STORAGE_BEHAVIOR_CODE
{

}
[NativeCppClass]
internal enum _PRINTER_OPTION_FLAGS
{

}
[NativeCppClass]
internal enum tagREGCLS
{

}
[NativeCppClass]
internal enum tagCOINITBASE
{

}
[NativeCppClass]
internal enum tagACTIVATIONTYPE
{

}
[NativeCppClass]
internal enum tagEXTCONN
{

}
[NativeCppClass]
internal enum tagSTGTY
{

}
[NativeCppClass]
internal enum tagSTREAM_SEEK
{

}
[NativeCppClass]
internal enum tagLOCKTYPE
{

}
[NativeCppClass]
internal enum tagEOLE_AUTHENTICATION_CAPABILITIES
{

}
[NativeCppClass]
internal enum tagRPCOPT_PROPERTIES
{

}
[NativeCppClass]
internal enum tagRPCOPT_SERVER_LOCALITY_VALUES
{

}
[NativeCppClass]
internal enum tagGLOBALOPT_PROPERTIES
{

}
[NativeCppClass]
internal enum tagGLOBALOPT_EH_VALUES
{

}
[NativeCppClass]
internal enum tagGLOBALOPT_RPCTP_VALUES
{

}
[NativeCppClass]
internal enum tagGLOBALOPT_RO_FLAGS
{

}
[NativeCppClass]
internal enum tagGLOBALOPT_UNMARSHALING_POLICY_VALUES
{

}
[NativeCppClass]
internal enum tagDCOM_CALL_STATE
{

}
[NativeCppClass]
internal enum _APTTYPEQUALIFIER
{

}
[NativeCppClass]
internal enum _APTTYPE
{

}
[NativeCppClass]
internal enum _THDTYPE
{

}
[NativeCppClass]
internal enum CO_MARSHALING_CONTEXT_ATTRIBUTES
{

}
[NativeCppClass]
internal enum tagSTDMSHLFLAGS
{

}
[NativeCppClass]
internal enum tagCOWAIT_FLAGS
{

}
[NativeCppClass]
internal enum CWMO_FLAGS
{

}
[NativeCppClass]
internal enum AgileReferenceOptions
{

}
[NativeCppClass]
internal enum tagBIND_FLAGS
{

}
[NativeCppClass]
internal enum tagMKSYS
{

}
[NativeCppClass]
internal enum tagMKREDUCE
{

}
[NativeCppClass]
internal enum tagADVF
{

}
[NativeCppClass]
internal enum tagTYMED
{

}
[NativeCppClass]
internal enum tagDATADIR
{

}
[NativeCppClass]
internal enum tagCALLTYPE
{

}
[NativeCppClass]
internal enum tagSERVERCALL
{

}
[NativeCppClass]
internal enum tagPENDINGTYPE
{

}
[NativeCppClass]
internal enum tagPENDINGMSG
{

}
[NativeCppClass]
internal enum tagApplicationType
{

}
[NativeCppClass]
internal enum tagShutdownType
{

}
[NativeCppClass]
internal enum tagSF_TYPE
{

}
[NativeCppClass]
internal enum tagTYPEKIND
{

}
[NativeCppClass]
internal enum tagCALLCONV
{

}
[NativeCppClass]
internal enum tagFUNCKIND
{

}
[NativeCppClass]
internal enum tagINVOKEKIND
{

}
[NativeCppClass]
internal enum tagVARKIND
{

}
[NativeCppClass]
internal enum tagTYPEFLAGS
{

}
[NativeCppClass]
internal enum tagFUNCFLAGS
{

}
[NativeCppClass]
internal enum tagVARFLAGS
{

}
[NativeCppClass]
internal enum tagDESCKIND
{

}
[NativeCppClass]
internal enum tagSYSKIND
{

}
[NativeCppClass]
internal enum tagLIBFLAGS
{

}
[NativeCppClass]
internal enum tagCHANGEKIND
{

}
[NativeCppClass]
internal enum tagCOINIT
{

}
[NativeCppClass]
internal enum tagCOMSD
{

}
[NativeCppClass]
internal enum tagDISCARDCACHE
{

}
[NativeCppClass]
internal enum tagOLEGETMONIKER
{

}
[NativeCppClass]
internal enum tagOLEWHICHMK
{

}
[NativeCppClass]
internal enum tagUSERCLASSTYPE
{

}
[NativeCppClass]
internal enum tagOLEMISC
{

}
[NativeCppClass]
internal enum tagOLECLOSE
{

}
[NativeCppClass]
internal enum tagOLERENDER
{

}
[NativeCppClass]
internal enum tagOLEUPDATE
{

}
[NativeCppClass]
internal enum tagOLELINKBIND
{

}
[NativeCppClass]
internal enum tagBINDSPEED
{

}
[NativeCppClass]
internal enum tagOLECONTF
{

}
[NativeCppClass]
internal enum tagOLEVERBATTRIB
{

}
[NativeCppClass]
internal enum tagDOMNodeType
{

}
[NativeCppClass]
internal enum tagXMLEMEM_TYPE
{

}
[NativeCppClass]
internal enum IEObjectType
{

}
[NativeCppClass]
internal enum __MIDL_IMonikerProp_0001
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallback_0001
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallback_0002
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallback_0003
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallback_0004
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallback_0005
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallback_0006
{

}
[NativeCppClass]
internal enum tagBINDSTATUS
{

}
[NativeCppClass]
internal enum __MIDL_IBindStatusCallbackEx_0001
{

}
[NativeCppClass]
internal enum __MIDL_IAuthenticateEx_0001
{

}
[NativeCppClass]
internal enum __MIDL_ICodeInstall_0001
{

}
[NativeCppClass]
internal enum __MIDL_IUri_0001
{

}
[NativeCppClass]
internal enum __MIDL_IUri_0002
{

}
[NativeCppClass]
internal enum tagBINDSTRING
{

}
[NativeCppClass]
internal enum _tagPI_FLAGS
{

}
[NativeCppClass]
internal enum _tagOIBDG_FLAGS
{

}
[NativeCppClass]
internal enum _tagPARSEACTION
{

}
[NativeCppClass]
internal enum _tagPSUACTION
{

}
[NativeCppClass]
internal enum _tagQUERYOPTION
{

}
[NativeCppClass]
internal enum _tagINTERNETFEATURELIST
{

}
[NativeCppClass]
internal enum __MIDL_IInternetSecurityManager_0001
{

}
[NativeCppClass]
internal enum __MIDL_IInternetSecurityManager_0002
{

}
[NativeCppClass]
internal enum __MIDL_IInternetSecurityManager_0003
{

}
[NativeCppClass]
internal enum tagURLZONE
{

}
[NativeCppClass]
internal enum tagURLTEMPLATE
{

}
[NativeCppClass]
internal enum __MIDL_IInternetZoneManager_0001
{

}
[NativeCppClass]
internal enum __MIDL_IInternetZoneManager_0002
{

}
[NativeCppClass]
internal enum _URLZONEREG
{

}
[NativeCppClass]
internal enum __MIDL_IGetBindHandle_0001
{

}
[NativeCppClass]
internal enum PIDMSI_STATUS_VALUE
{

}
[NativeCppClass]
internal enum tagREGKIND
{

}
[NativeCppClass]
internal enum _SC_ACTION_TYPE
{

}
[NativeCppClass]
internal enum _SC_STATUS_TYPE
{

}
[NativeCppClass]
internal enum _SC_ENUM_TYPE
{

}
[NativeCppClass]
internal enum _SC_EVENT_TYPE
{

}
[NativeCppClass]
internal enum SERVICE_REGISTRY_STATE_TYPE
{

}
[NativeCppClass]
internal enum SERVICE_DIRECTORY_TYPE
{

}
[NativeCppClass]
internal enum _HIDP_REPORT_TYPE
{

}
[NativeCppClass]
internal enum _HIDP_KEYBOARD_DIRECTION
{

}
[NativeCppClass]
internal enum _TVITEMPART
{

}
[NativeCppClass]
internal enum EC_ENDOFLINE
{

}
[NativeCppClass]
internal enum EC_SEARCHWEB_ENTRYPOINT
{

}
[NativeCppClass]
internal enum _TASKDIALOG_FLAGS
{

}
[NativeCppClass]
internal enum _TASKDIALOG_MESSAGES
{

}
[NativeCppClass]
internal enum _TASKDIALOG_NOTIFICATIONS
{

}
[NativeCppClass]
internal enum _TASKDIALOG_ELEMENTS
{

}
[NativeCppClass]
internal enum _TASKDIALOG_ICON_ELEMENTS
{

}
[NativeCppClass]
internal enum _TASKDIALOG_COMMON_BUTTON_FLAGS
{

}
[NativeCppClass]
internal enum _LI_METRIC
{

}
[NativeCppClass]
internal enum _DEVPROPSTORE
{

}
[NativeCppClass]
internal enum _PNP_VETO_TYPE
{

}
[NativeCppClass]
internal enum _CM_NOTIFY_FILTER_TYPE
{

}
[NativeCppClass]
internal enum _CM_NOTIFY_ACTION
{

}
namespace Alienware_Peripherals_Common
{
	public delegate void DeviceInsertedHandler(string interfaceName);
	public delegate void DeviceRemovedHandler(string interfaceName);
	public static class DeviceDiscovery
	{
		private static bool _isInitialized = false;

		private static object _thisLock = new object();

		private unsafe static HWND__* _hwnd;

		private unsafe static void* _registerDeviceHandle;

		private unsafe static void* _registerAudioDeviceHandle;

		private static DeviceInsertedHandler <backing_store>DeviceInserted;

		private static DeviceRemovedHandler <backing_store>DeviceRemoved;

		[SpecialName]
		public static event DeviceRemovedHandler DeviceRemoved
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>DeviceRemoved = (DeviceRemovedHandler)Delegate.Combine(<backing_store>DeviceRemoved, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>DeviceRemoved = (DeviceRemovedHandler)Delegate.Remove(<backing_store>DeviceRemoved, value);
			}
		}

		[SpecialName]
		public static event DeviceInsertedHandler DeviceInserted
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>DeviceInserted = (DeviceInsertedHandler)Delegate.Combine(<backing_store>DeviceInserted, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>DeviceInserted = (DeviceInsertedHandler)Delegate.Remove(<backing_store>DeviceInserted, value);
			}
		}

		private unsafe static HWND__* createDeviceAddRemoveNotificationWindow()
		{
			//IL_0003: Expected I, but got I8
			//IL_0011: Expected I4, but got I8
			//IL_0020: Expected I8, but got I
			//IL_002c: Expected I, but got I8
			//IL_002d: Expected I8, but got I
			//IL_0060: Expected I, but got I8
			//IL_0060: Expected I, but got I8
			//IL_0060: Expected I, but got I8
			//IL_0060: Expected I, but got I8
			//IL_0060: Expected I, but got I8
			//IL_0071: Expected I, but got I8
			HWND__* ptr = null;
			$ArrayType$$$BY0CC@_W obj = ($ArrayType$$$BY0CC@_W)<Module>.??_C@_1EE@IOFBEGPG@?$AAa?$AAd?$AAd?$AAR?$AAe?$AAm?$AAo?$AAv?$AAe?$AAN?$AAo?$AAt?$AAi?$AAf?$AAi?$AAc@;
			Unsafe.SkipInit(out tagWNDCLASSEXW tagWNDCLASSEXW2);
			// IL initblk instruction
			Unsafe.InitBlock(ref tagWNDCLASSEXW2, 0, 80);
			*(int*)(&tagWNDCLASSEXW2) = 80;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 8)) = (nint)<Module>.__unep@?addRemoveNotificationWindowWndProc@?A0x751459a6@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)) = (nint)<Module>.GetModuleHandleW(null);
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 64)) = (nint)(&obj);
			if (<Module>.RegisterClassExW(&tagWNDCLASSEXW2) != 0)
			{
				ptr = <Module>.CreateWindowExW(0u, (char*)(&obj), null, 0u, 0, 0, 0, 0, (HWND__*)18446744073709551613uL, null, (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)), null);
				if (ptr == null)
				{
					<Module>.UnregisterClassW((char*)(&obj), (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)));
				}
			}
			return ptr;
		}

		private unsafe static void registerDeviceNotification()
		{
			//IL_0012: Expected I4, but got I8
			//IL_0048: Expected I4, but got I8
			Unsafe.SkipInit(out _GUID gUID);
			<Module>.HidD_GetHidGuid(&gUID);
			Unsafe.SkipInit(out _DEV_BROADCAST_DEVICEINTERFACE_W dEV_BROADCAST_DEVICEINTERFACE_W);
			// IL initblk instruction
			Unsafe.InitBlockUnaligned(ref dEV_BROADCAST_DEVICEINTERFACE_W, 0, 32);
			*(int*)(&dEV_BROADCAST_DEVICEINTERFACE_W) = 32;
			Unsafe.As<_DEV_BROADCAST_DEVICEINTERFACE_W, int>(ref Unsafe.AddByteOffset(ref dEV_BROADCAST_DEVICEINTERFACE_W, 4)) = 5;
			// IL cpblk instruction
			Unsafe.CopyBlockUnaligned(ref Unsafe.AddByteOffset(ref dEV_BROADCAST_DEVICEINTERFACE_W, 12), ref gUID, 16);
			_registerDeviceHandle = <Module>.RegisterDeviceNotificationW(_hwnd, &dEV_BROADCAST_DEVICEINTERFACE_W, 0u);
			// IL initblk instruction
			Unsafe.InitBlockUnaligned(ref dEV_BROADCAST_DEVICEINTERFACE_W, 0, 32);
			*(int*)(&dEV_BROADCAST_DEVICEINTERFACE_W) = 32;
			Unsafe.As<_DEV_BROADCAST_DEVICEINTERFACE_W, int>(ref Unsafe.AddByteOffset(ref dEV_BROADCAST_DEVICEINTERFACE_W, 4)) = 5;
			// IL cpblk instruction
			Unsafe.CopyBlockUnaligned(ref Unsafe.AddByteOffset(ref dEV_BROADCAST_DEVICEINTERFACE_W, 12), ref <Module>._GUID_6994ad04_93ef_11d0_a3cc_00a0c9223196, 16);
			_registerAudioDeviceHandle = <Module>.RegisterDeviceNotificationW(_hwnd, &dEV_BROADCAST_DEVICEINTERFACE_W, 0u);
		}

		private static string[] multiSzToStringList(char[] blob)
		{
			if ((nint)blob.LongLength > 0)
			{
				char[] array = blob;
				if (array[(nint)array.LongLength + -1] != '\0')
				{
					try
					{
						char[] array2 = new char[(nint)blob.LongLength + 1];
						for (int i = 0; i < (nint)blob.LongLength; i++)
						{
							ref char reference = ref array2[i];
							reference = blob[i];
						}
						array2[(nint)array2.LongLength + -1] = '\0';
						blob = array2;
					}
					catch (OverflowException)
					{
						return null;
					}
					char[] array3 = blob;
					array3[(nint)array3.LongLength + -1] = '\0';
				}
			}
			IList<string> list = new List<string>();
			int num = 0;
			int num2 = blob.Length;
			if (0 < num2)
			{
				do
				{
					int num3 = num;
					if (num < num2)
					{
						while (blob[num3] != '\0')
						{
							num3++;
							if (num3 < num2)
							{
								continue;
							}
							goto IL_009e;
						}
						if (num3 < num2)
						{
							if (num3 - num > 0)
							{
								list.Add(new string(blob, num, num3 - num));
							}
							goto IL_00af;
						}
					}
					goto IL_009e;
					IL_009e:
					list.Add(new string(blob, num, num2 - num));
					goto IL_00af;
					IL_00af:
					num = num3 + 1;
				}
				while (num < num2);
			}
			string[] array4 = new string[list.Count];
			list.CopyTo(array4, 0);
			return array4;
		}

		internal static void messageCallBack(object state)
		{
			Tuple<bool, string> tuple = state as Tuple<bool, string>;
			if (tuple.Item1)
			{
				string item = tuple.Item2;
				<backing_store>DeviceInserted?.Invoke(item);
			}
			else
			{
				string item2 = tuple.Item2;
				<backing_store>DeviceRemoved?.Invoke(item2);
			}
		}

		[SpecialName]
		protected static void raise_DeviceInserted(string value0)
		{
			<backing_store>DeviceInserted?.Invoke(value0);
		}

		[SpecialName]
		protected static void raise_DeviceRemoved(string value0)
		{
			<backing_store>DeviceRemoved?.Invoke(value0);
		}

		public unsafe static void Initialize()
		{
			try
			{
				Monitor.Enter(_thisLock);
				if (!_isInitialized)
				{
					_hwnd = createDeviceAddRemoveNotificationWindow();
					if (_hwnd != null)
					{
						registerDeviceNotification();
						_isInitialized = true;
					}
				}
			}
			finally
			{
				Monitor.Exit(_thisLock);
			}
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool GetDeviceInformation(string interfaceName, out ushort vid, out ushort pid, out ushort inReportSize, out ushort outReportSize, out ushort usage, out ushort usagePage)
		{
			//IL_003b: Expected I, but got I8
			//IL_003b: Expected I, but got I8
			//IL_004b: Expected I, but got I8
			bool result = false;
			vid = 0;
			pid = 0;
			inReportSize = 0;
			outReportSize = 0;
			usage = 0;
			usagePage = 0;
			ref byte reference = ref *(byte*)interfaceName;
			if (Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(byte*)RuntimeHelpers.OffsetToStringData) + (ref reference));
			}
			fixed (char* ptr = &Unsafe.As<byte, char>(ref reference))
			{
				void* ptr2 = <Module>.CreateFileW(ptr, 3221225472u, 3u, null, 3u, 0u, null);
				if ((nint)ptr2 != -1L)
				{
					_HIDP_PREPARSED_DATA* ptr3 = null;
					if (<Module>.HidD_GetPreparsedData(ptr2, &ptr3) != 0)
					{
						Unsafe.SkipInit(out _HIDP_CAPS hIDP_CAPS);
						if (<Module>.HidP_GetCaps(ptr3, &hIDP_CAPS) == 1114112)
						{
							usage = *(ushort*)(&hIDP_CAPS);
							usagePage = Unsafe.As<_HIDP_CAPS, ushort>(ref Unsafe.AddByteOffset(ref hIDP_CAPS, 2));
							inReportSize = Unsafe.As<_HIDP_CAPS, ushort>(ref Unsafe.AddByteOffset(ref hIDP_CAPS, 4));
							outReportSize = Unsafe.As<_HIDP_CAPS, ushort>(ref Unsafe.AddByteOffset(ref hIDP_CAPS, 6));
							Unsafe.SkipInit(out _HIDD_ATTRIBUTES hIDD_ATTRIBUTES);
							if (<Module>.HidD_GetAttributes(ptr2, &hIDD_ATTRIBUTES) != 0)
							{
								vid = Unsafe.As<_HIDD_ATTRIBUTES, ushort>(ref Unsafe.AddByteOffset(ref hIDD_ATTRIBUTES, 4));
								pid = Unsafe.As<_HIDD_ATTRIBUTES, ushort>(ref Unsafe.AddByteOffset(ref hIDD_ATTRIBUTES, 6));
								result = true;
							}
						}
						<Module>.HidD_FreePreparsedData(ptr3);
					}
					<Module>.CloseHandle(ptr2);
				}
				return result;
			}
		}

		public unsafe static void ForceDiscover()
		{
			//IL_0014: Expected I, but got I8
			//IL_0014: Expected I, but got I8
			//IL_002c: Expected I4, but got I8
			//IL_0046: Expected I4, but got I8
			//IL_0058: Expected I, but got I8
			//IL_006f: Expected I, but got I8
			//IL_009e: Expected I, but got I8
			//IL_007a: Expected I, but got I8
			Unsafe.SkipInit(out _GUID gUID);
			<Module>.HidD_GetHidGuid(&gUID);
			void* ptr = <Module>.SetupDiGetClassDevsW(&gUID, null, null, 18u);
			if ((nint)ptr == -1L)
			{
				return;
			}
			Unsafe.SkipInit(out _SP_DEVICE_INTERFACE_DATA sP_DEVICE_INTERFACE_DATA);
			// IL initblk instruction
			Unsafe.InitBlock(ref sP_DEVICE_INTERFACE_DATA, 0, 32);
			*(int*)(&sP_DEVICE_INTERFACE_DATA) = 32;
			_SP_DEVICE_INTERFACE_DETAIL_DATA_W* ptr2 = (_SP_DEVICE_INTERFACE_DETAIL_DATA_W*)<Module>.malloc(4104uL);
			// IL initblk instruction
			Unsafe.InitBlockUnaligned(ptr2, 0, 8);
			*(int*)ptr2 = 8;
			uint num = 0u;
			if (<Module>.SetupDiEnumDeviceInterfaces(ptr, null, &gUID, 0u, &sP_DEVICE_INTERFACE_DATA) != 0)
			{
				do
				{
					uint num2 = 0u;
					if (<Module>.SetupDiGetDeviceInterfaceDetailW(ptr, &sP_DEVICE_INTERFACE_DATA, ptr2, 4104u, &num2, null) != 0)
					{
						string interfaceName = new string((char*)((ulong)(nint)ptr2 + 4uL));
						<backing_store>DeviceInserted?.Invoke(interfaceName);
					}
					num++;
				}
				while (<Module>.SetupDiEnumDeviceInterfaces(ptr, null, &gUID, num, &sP_DEVICE_INTERFACE_DATA) != 0);
			}
			<Module>.free(ptr2);
			<Module>.SetupDiDestroyDeviceInfoList(ptr);
		}

		public unsafe static string[] GetHadwareIdsFromInterfaceName(string interfaceName)
		{
			//IL_0017: Expected I, but got I8
			//IL_0017: Expected I, but got I8
			//IL_002f: Expected I4, but got I8
			//IL_0049: Expected I4, but got I8
			//IL_005b: Expected I, but got I8
			//IL_0075: Expected I, but got I8
			//IL_009a: Expected I, but got I8
			//IL_0081: Expected I, but got I8
			//IL_00a6: Expected I4, but got I8
			//IL_00d0: Expected I, but got I8
			//The blocks IL_010b, IL_0118 are reachable both inside and outside the pinned region starting at IL_00e8. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			string[] result = null;
			Unsafe.SkipInit(out _GUID gUID);
			<Module>.HidD_GetHidGuid(&gUID);
			void* ptr = <Module>.SetupDiGetClassDevsW(&gUID, null, null, 18u);
			if ((nint)ptr != -1L)
			{
				Unsafe.SkipInit(out _SP_DEVICE_INTERFACE_DATA sP_DEVICE_INTERFACE_DATA);
				// IL initblk instruction
				Unsafe.InitBlock(ref sP_DEVICE_INTERFACE_DATA, 0, 32);
				*(int*)(&sP_DEVICE_INTERFACE_DATA) = 32;
				_SP_DEVICE_INTERFACE_DETAIL_DATA_W* ptr2 = (_SP_DEVICE_INTERFACE_DETAIL_DATA_W*)<Module>.malloc(4104uL);
				// IL initblk instruction
				Unsafe.InitBlockUnaligned(ptr2, 0, 8);
				*(int*)ptr2 = 8;
				uint num = 0u;
				if (<Module>.SetupDiEnumDeviceInterfaces(ptr, null, &gUID, 0u, &sP_DEVICE_INTERFACE_DATA) != 0)
				{
					Unsafe.SkipInit(out _SP_DEVINFO_DATA sP_DEVINFO_DATA);
					Unsafe.SkipInit(out uint num4);
					do
					{
						uint num2 = 0u;
						if (<Module>.SetupDiGetDeviceInterfaceDetailW(ptr, &sP_DEVICE_INTERFACE_DATA, ptr2, 4104u, &num2, null) == 0 || string.Compare(interfaceName, new string((char*)((ulong)(nint)ptr2 + 4uL)), StringComparison.OrdinalIgnoreCase) != 0)
						{
							num++;
							continue;
						}
						// IL initblk instruction
						Unsafe.InitBlock(ref sP_DEVINFO_DATA, 0, 32);
						*(int*)(&sP_DEVINFO_DATA) = 32;
						if (<Module>.SetupDiEnumDeviceInfo(ptr, num, &sP_DEVINFO_DATA) == 0)
						{
							break;
						}
						uint num3 = 0u;
						<Module>.CM_Get_DevNode_PropertyW(Unsafe.As<_SP_DEVINFO_DATA, uint>(ref Unsafe.AddByteOffset(ref sP_DEVINFO_DATA, 20)), (_DEVPROPKEY*)Unsafe.AsPointer(ref <Module>.DEVPKEY_Device_HardwareIds), &num4, null, &num3, 0u);
						if (num3 == 0)
						{
							break;
						}
						char[] array = new char[num3];
						if (array == null)
						{
							break;
						}
						fixed (char* ptr3 = &array[0])
						{
							if (<Module>.CM_Get_DevNode_PropertyW(Unsafe.As<_SP_DEVINFO_DATA, uint>(ref Unsafe.AddByteOffset(ref sP_DEVINFO_DATA, 20)), (_DEVPROPKEY*)Unsafe.AsPointer(ref <Module>.DEVPKEY_Device_HardwareIds), &num4, (byte*)ptr3, &num3, 0u) == 0)
							{
								result = multiSzToStringList(array);
							}
							<Module>.free(ptr2);
							<Module>.SetupDiDestroyDeviceInfoList(ptr);
							return result;
						}
					}
					while (<Module>.SetupDiEnumDeviceInterfaces(ptr, null, &gUID, num, &sP_DEVICE_INTERFACE_DATA) != 0);
				}
				<Module>.free(ptr2);
				<Module>.SetupDiDestroyDeviceInfoList(ptr);
			}
			return result;
		}
	}
}
[StructLayout(LayoutKind.Sequential, Size = 4)]
[NativeCppClass]
internal struct HWND__
{
	private int <alignment member>;
}
[NativeCppClass]
internal enum _TunerDecoderLockType
{

}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 68)]
	[UnsafeValueType]
	[NativeCppClass]
	internal struct $ArrayType$$$BY0CC@$$CB_W
	{
	}
}
[StructLayout(LayoutKind.Sequential, Size = 32)]
[UnsafeValueType]
[NativeCppClass]
internal struct _DEV_BROADCAST_DEVICEINTERFACE_W
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 12)]
[UnsafeValueType]
[NativeCppClass]
internal struct _DEV_BROADCAST_HDR
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
[UnsafeValueType]
internal struct __s_GUID
{
	private int <alignment member>;
}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 68)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0CC@_W
	{
	}
}
[StructLayout(LayoutKind.Sequential, Size = 80)]
[NativeCppClass]
internal struct tagWNDCLASSEXW
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 4)]
[NativeCppClass]
internal struct HINSTANCE__
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 4)]
[NativeCppClass]
internal struct HMENU__
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 32)]
[NativeCppClass]
[UnsafeValueType]
internal struct _SP_DEVINFO_DATA
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 20)]
[UnsafeValueType]
[NativeCppClass]
internal struct _DEVPROPKEY
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 32)]
[UnsafeValueType]
[NativeCppClass]
internal struct _SP_DEVICE_INTERFACE_DATA
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 8)]
[NativeCppClass]
[UnsafeValueType]
internal struct _SP_DEVICE_INTERFACE_DETAIL_DATA_W
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
[UnsafeValueType]
internal struct _GUID
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 12)]
[NativeCppClass]
[UnsafeValueType]
internal struct _HIDD_ATTRIBUTES
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 64)]
[UnsafeValueType]
[NativeCppClass]
internal struct _HIDP_CAPS
{
	private short <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 1)]
[NativeCppClass]
internal struct _HIDP_PREPARSED_DATA
{
}
[StructLayout(LayoutKind.Sequential, Size = 24)]
[NativeCppClass]
internal struct _SECURITY_ATTRIBUTES
{
	private long <alignment member>;
}
namespace Alienware_Peripherals_Common
{
	public class HidHelper : IDisposable
	{
		private unsafe void* _deviceHandle;

		private unsafe void* _deviceHandleOverLapped;

		private string _interfaceName;

		public unsafe HidHelper(string interfaceName)
		{
			//IL_0030: Expected I, but got I8
			//IL_0030: Expected I, but got I8
			//IL_004c: Expected I, but got I8
			//IL_004c: Expected I, but got I8
			_interfaceName = interfaceName;
			ref byte reference = ref *(byte*)interfaceName;
			if (Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(byte*)RuntimeHelpers.OffsetToStringData) + (ref reference));
			}
			fixed (char* ptr = &Unsafe.As<byte, char>(ref reference))
			{
				_deviceHandle = <Module>.CreateFileW(ptr, 3221225472u, 3u, null, 3u, 0u, null);
				_deviceHandleOverLapped = <Module>.CreateFileW(ptr, 3221225472u, 3u, null, 3u, 1073741824u, null);
				GC.KeepAlive(this);
			}
		}

		private unsafe void ~HidHelper()
		{
			//IL_002c: Expected I, but got I8
			//IL_0058: Expected I, but got I8
			if ((nint)_deviceHandle != -1L)
			{
				<Module>.CloseHandle(_deviceHandle);
				_deviceHandle = (void*)ulong.MaxValue;
			}
			if ((nint)_deviceHandleOverLapped != -1L)
			{
				<Module>.CloseHandle(_deviceHandleOverLapped);
				_deviceHandleOverLapped = (void*)ulong.MaxValue;
			}
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool WriteData(byte[] data)
		{
			//IL_0030: Expected I, but got I8
			//The blocks IL_003f are reachable both inside and outside the pinned region starting at IL_001b. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			if (data != null && (nint)_deviceHandle != -1L)
			{
				fixed (byte* ptr = &data[0])
				{
					int num = data.Length;
					Unsafe.SkipInit(out uint num2);
					if (<Module>.WriteFile(_deviceHandle, ptr, (uint)num, &num2, null) != 0 && (nint)(int)num2 == (nint)data.LongLength)
					{
						GC.KeepAlive(this);
						return true;
					}
					return false;
				}
			}
			return false;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool ReadData(int size, out byte[] data)
		{
			//IL_003b: Expected I, but got I8
			//The blocks IL_0049 are reachable both inside and outside the pinned region starting at IL_0025. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			data = null;
			if ((nint)_deviceHandle != -1L)
			{
				fixed (byte* ptr = &(data = new byte[size])[0])
				{
					int num = data.Length;
					Unsafe.SkipInit(out uint num2);
					if (<Module>.ReadFile(_deviceHandle, ptr, (uint)num, &num2, null) != 0 && num2 == (uint)size)
					{
						GC.KeepAlive(this);
						return true;
					}
					return false;
				}
			}
			return false;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool ReadDataOverLapped(int timeoutMS, int size, out byte[] data)
		{
			//IL_0034: Expected I4, but got I8
			//IL_003f: Expected I, but got I8
			//IL_003f: Expected I, but got I8
			//IL_0044: Expected I8, but got I
			//IL_004b: Expected I8, but got I
			//The blocks IL_0112 are reachable both inside and outside the pinned region starting at IL_002a. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			bool result = false;
			data = null;
			if ((nint)_deviceHandleOverLapped != -1L)
			{
				fixed (byte* ptr = &(data = new byte[size])[0])
				{
					Unsafe.SkipInit(out _OVERLAPPED oVERLAPPED);
					// IL initblk instruction
					Unsafe.InitBlock(ref oVERLAPPED, 0, 32);
					void* ptr2 = <Module>.CreateEventW(null, 1, 0, null);
					Unsafe.SkipInit(out $ArrayType$$$BY00PEAX obj);
					*(long*)(&obj) = (nint)ptr2;
					Unsafe.As<_OVERLAPPED, long>(ref Unsafe.AddByteOffset(ref oVERLAPPED, 24)) = (nint)ptr2;
					Debug.WriteLine("Before ReadFile: buffer size = " + data.Length);
					int num = data.Length;
					Unsafe.SkipInit(out uint num2);
					result = <Module>.ReadFile(_deviceHandleOverLapped, ptr, (uint)num, &num2, &oVERLAPPED) != 0;
					Debug.WriteLine("After ReadFile: bytes read = " + num2);
					if (!result && <Module>.GetLastError() == 997)
					{
						if (<Module>.WaitForMultipleObjects(1u, (void**)(&obj), 0, (uint)timeoutMS) == 0)
						{
							if (<Module>.GetOverlappedResult(_deviceHandleOverLapped, &oVERLAPPED, &num2, 0) != 0)
							{
								result = true;
							}
						}
						else
						{
							Debug.WriteLine("Read time out");
							if ((<Module>.CancelIoEx(_deviceHandleOverLapped, &oVERLAPPED) == 0 || <Module>.GetLastError() != 1168) && <Module>.GetOverlappedResult(_deviceHandleOverLapped, &oVERLAPPED, &num2, 1) != 0)
							{
								Debug.WriteLine("Read time out corrected");
								result = true;
							}
						}
					}
					<Module>.CloseHandle(ptr2);
					GC.KeepAlive(this);
					return result;
				}
			}
			GC.KeepAlive(this);
			return result;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool SetFeature(byte[] data)
		{
			//The blocks IL_0036 are reachable both inside and outside the pinned region starting at IL_001b. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			if (data != null && (nint)_deviceHandle != -1L)
			{
				fixed (byte* ptr = &data[0])
				{
					int num = data.Length;
					if (<Module>.HidD_SetFeature(_deviceHandle, ptr, (uint)num) != 0)
					{
						GC.KeepAlive(this);
						return true;
					}
					return false;
				}
			}
			return false;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe bool GetFeature(int size, out byte[] data)
		{
			//The blocks IL_0041 are reachable both inside and outside the pinned region starting at IL_0025. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			data = null;
			if ((nint)_deviceHandle != -1L)
			{
				fixed (byte* ptr = &(data = new byte[size])[0])
				{
					int num = data.Length;
					if (<Module>.HidD_GetFeature(_deviceHandle, ptr, (uint)num) != 0)
					{
						GC.KeepAlive(this);
						return true;
					}
					return false;
				}
			}
			return false;
		}

		protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
		{
			if (A_0)
			{
				~HidHelper();
			}
			else
			{
				base.Finalize();
			}
		}

		public virtual sealed void Dispose()
		{
			Dispose(A_0: true);
			GC.SuppressFinalize(this);
			GC.KeepAlive(this);
		}
	}
}
[StructLayout(LayoutKind.Sequential, Size = 32)]
[NativeCppClass]
internal struct _OVERLAPPED
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	[NativeCppClass]
	internal struct $UnnamedClass$0xbeca459b$175$
	{
		[StructLayout(LayoutKind.Sequential, Size = 8)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xbeca459b$176$
		{
			private int <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	private long <alignment member>;
}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	[NativeCppClass]
	internal struct $ArrayType$$$BY00PEAX
	{
	}
}
namespace Alienware_Peripherals_Common
{
	public interface IDeviceRegisterInfo
	{
		object MeteData { get; }

		int SupportedKeyboardLayout { get; }

		int SupportedInterfaces { get; }

		int DeviceType { get; }

		string VID { get; }

		string PID { get; }

		string Model { get; }

		string Description { get; }

		Guid Id { get; }
	}
	public delegate void KeyboardFirmwareUpdaterStatusEventHandler(KeyboardFirmwareUpdaterStatus status, string interfaceName);
	public delegate void KeyboardFirmwareUpdaterProgressEventHandler(int progress, string interfaceName);
	public static class KeyboardFirmwareUpdater
	{
		private unsafe static HWND__* _hwnd;

		private static bool _isInitialized = false;

		private static object _thisLock = new object();

		internal static uint _broadcastMessage;

		internal static KeyboardType _keyboardType;

		internal static string _interfaceName;

		private static KeyboardFirmwareUpdaterStatusEventHandler <backing_store>KeyboardFirmwareUpdaterStatusEvent;

		private static KeyboardFirmwareUpdaterProgressEventHandler <backing_store>KeyboardFirmwareUpdaterProgressEvent;

		[SpecialName]
		public static event KeyboardFirmwareUpdaterProgressEventHandler KeyboardFirmwareUpdaterProgressEvent
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>KeyboardFirmwareUpdaterProgressEvent = (KeyboardFirmwareUpdaterProgressEventHandler)Delegate.Combine(<backing_store>KeyboardFirmwareUpdaterProgressEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>KeyboardFirmwareUpdaterProgressEvent = (KeyboardFirmwareUpdaterProgressEventHandler)Delegate.Remove(<backing_store>KeyboardFirmwareUpdaterProgressEvent, value);
			}
		}

		[SpecialName]
		public static event KeyboardFirmwareUpdaterStatusEventHandler KeyboardFirmwareUpdaterStatusEvent
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>KeyboardFirmwareUpdaterStatusEvent = (KeyboardFirmwareUpdaterStatusEventHandler)Delegate.Combine(<backing_store>KeyboardFirmwareUpdaterStatusEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>KeyboardFirmwareUpdaterStatusEvent = (KeyboardFirmwareUpdaterStatusEventHandler)Delegate.Remove(<backing_store>KeyboardFirmwareUpdaterStatusEvent, value);
			}
		}

		internal static void messageCallBack(object state)
		{
			Tuple<nuint, nint> tuple = state as Tuple<nuint, nint>;
			nuint num = new UIntPtr(1u);
			if (tuple.Item1 == num)
			{
				nint item = tuple.Item2;
				string interfaceName = _interfaceName;
				KeyboardFirmwareUpdaterStatus status = (KeyboardFirmwareUpdaterStatus)((IntPtr)item).ToInt32();
				<backing_store>KeyboardFirmwareUpdaterStatusEvent?.Invoke(status, interfaceName);
				return;
			}
			nuint num2 = new UIntPtr(2u);
			if (tuple.Item1 == num2)
			{
				nint item2 = tuple.Item2;
				string interfaceName2 = _interfaceName;
				int progress = ((IntPtr)item2).ToInt32();
				<backing_store>KeyboardFirmwareUpdaterProgressEvent?.Invoke(progress, interfaceName2);
				return;
			}
			nuint num3 = new UIntPtr(3u);
			if (tuple.Item1 == num3 && ((IntPtr)tuple.Item2).ToInt32() > 11)
			{
				nint item3 = tuple.Item2;
				string interfaceName3 = _interfaceName;
				KeyboardFirmwareUpdaterStatus status2 = (KeyboardFirmwareUpdaterStatus)((IntPtr)item3).ToInt32();
				<backing_store>KeyboardFirmwareUpdaterStatusEvent?.Invoke(status2, interfaceName3);
			}
		}

		[SpecialName]
		protected static void raise_KeyboardFirmwareUpdaterStatusEvent(KeyboardFirmwareUpdaterStatus value0, string value1)
		{
			<backing_store>KeyboardFirmwareUpdaterStatusEvent?.Invoke(value0, value1);
		}

		[SpecialName]
		protected static void raise_KeyboardFirmwareUpdaterProgressEvent(int value0, string value1)
		{
			<backing_store>KeyboardFirmwareUpdaterProgressEvent?.Invoke(value0, value1);
		}

		public unsafe static void Initialize()
		{
			try
			{
				Monitor.Enter(_thisLock);
				if (!_isInitialized)
				{
					_broadcastMessage = 0u;
					_hwnd = createUpdaterMessageWindow();
					if (_hwnd != null)
					{
						_isInitialized = true;
					}
				}
			}
			finally
			{
				Monitor.Exit(_thisLock);
			}
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool StartUpdater(string updaterExeFullPath, string updaterWorkingDirPath, KeyboardType keyboardType, string interfaceName)
		{
			//IL_006e->IL0073: Incompatible stack types: I vs Ref
			try
			{
				Monitor.Enter(_thisLock);
				if (_isInitialized)
				{
					_keyboardType = keyboardType;
					_interfaceName = interfaceName;
					Unsafe.SkipInit(out char* ptr);
					if (keyboardType != KeyboardType.Khadgar)
					{
						if (keyboardType == KeyboardType.Martell)
						{
							ptr = (char*)Unsafe.AsPointer(ref <Module>.??_C@_1CG@EHENHLKO@?$AAA?$AAW?$AA5?$AA1?$AA0?$AAK?$AA_?$AAM?$AAa?$AAr?$AAt?$AAe?$AAl?$AAl?$AA_?$AAD@);
						}
						else if (keyboardType == KeyboardType.Tully)
						{
							ptr = (char*)Unsafe.AsPointer(ref <Module>.??_C@_1CC@OECFJBDA@?$AAA?$AAW?$AA3?$AA1?$AA0?$AAK?$AA_?$AAT?$AAu?$AAl?$AAl?$AAy?$AA_?$AAD?$AAF?$AAU@);
						}
						else if (keyboardType == KeyboardType.TullyRGB)
						{
							ptr = (char*)Unsafe.AsPointer(ref <Module>.??_C@_1CI@GEKBBLNG@?$AAA?$AAW?$AA4?$AA1?$AA0?$AAK?$AA_?$AAT?$AAu?$AAl?$AAl?$AAy?$AAR?$AAG?$AAB?$AA_@);
						}
						else if (keyboardType == KeyboardType.AW420K)
						{
							ptr = (char*)Unsafe.AsPointer(ref <Module>.??_C@_1CE@GEEFABNN@?$AAA?$AAW?$AA4?$AA2?$AA0?$AAK?$AA_?$AAK?$AAU?$AA2?$AA2?$AA0?$AA1?$AA_?$AAD?$AAF@);
						}
						else
						{
							ptr = (char*)((keyboardType != KeyboardType.AW920KDongle) ? Unsafe.AsPointer(ref keyboardType == KeyboardType.ProKBDongle ? ref Unsafe.As<$ArrayType$$$BY0BI@$$CB_W, byte>(ref <Module>.??_C@_1DA@NAIFPANL@?$AAA?$AAW?$AAP?$AAR?$AAO?$AAK?$AAE?$AAY?$AAB?$AAO?$AAA?$AAR?$AAD?$AA_?$AAB?$AAR@) : ref *(byte*)ptr) : Unsafe.AsPointer(ref <Module>.??_C@_1CC@COPLKBAL@?$AAA?$AAW?$AA9?$AA2?$AA0?$AAK?$AA_?$AAB?$AAR?$AAO?$AAA?$AAD?$AAC?$AAA?$AAS?$AAT@));
						}
					}
					else
					{
						ptr = (char*)Unsafe.AsPointer(ref <Module>.??_C@_1CE@LMKIHKII@?$AAA?$AAW?$AA9?$AA6?$AA9?$AA_?$AAK?$AAh?$AAa?$AAd?$AAg?$AAa?$AAr?$AA_?$AAD?$AAF@);
					}
					_broadcastMessage = <Module>.RegisterWindowMessageW(ptr);
					if (_broadcastMessage != 0)
					{
						for (int i = 0; i < 2; i++)
						{
							ProcessStartInfo processStartInfo = new ProcessStartInfo(updaterExeFullPath, "-silent");
							processStartInfo.WorkingDirectory = updaterWorkingDirPath;
							processStartInfo.CreateNoWindow = true;
							processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
							bool result;
							try
							{
								Process process = Process.Start(processStartInfo);
								if (process.WaitForExit(900000))
								{
									<Module>.Sleep(3000u);
									return true;
								}
								try
								{
									process.Kill();
								}
								catch (System.Exception)
								{
								}
							}
							catch (System.Exception)
							{
								raise_KeyboardFirmwareUpdaterStatusEvent(KeyboardFirmwareUpdaterStatus.ProcessCreateFailed, _interfaceName);
								result = true;
								goto IL_00fa;
							}
							continue;
							IL_00fa:
							return result;
						}
					}
				}
			}
			finally
			{
				Monitor.Exit(_thisLock);
			}
			return false;
		}

		private unsafe static HWND__* createUpdaterMessageWindow()
		{
			//IL_0003: Expected I, but got I8
			//IL_0011: Expected I4, but got I8
			//IL_0020: Expected I8, but got I
			//IL_002c: Expected I, but got I8
			//IL_002d: Expected I8, but got I
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_006e: Expected I, but got I8
			HWND__* ptr = null;
			$ArrayType$$$BY0BM@_W obj = ($ArrayType$$$BY0BM@_W)<Module>.??_C@_1DI@BIGHHGIO@?$AAk?$AAe?$AAy?$AAb?$AAo?$AAa?$AAr?$AAd?$AAU?$AAp?$AAd?$AAa?$AAt?$AAe?$AAr?$AAM@;
			Unsafe.SkipInit(out tagWNDCLASSEXW tagWNDCLASSEXW2);
			// IL initblk instruction
			Unsafe.InitBlock(ref tagWNDCLASSEXW2, 0, 80);
			*(int*)(&tagWNDCLASSEXW2) = 80;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 8)) = (nint)<Module>.__unep@?keyboardUpdaterWindowWndProc@?A0xb3884dfc@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)) = (nint)<Module>.GetModuleHandleW(null);
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 64)) = (nint)(&obj);
			if (<Module>.RegisterClassExW(&tagWNDCLASSEXW2) != 0)
			{
				ptr = <Module>.CreateWindowExW(0u, (char*)(&obj), null, 13565952u, 0, 0, 0, 0, null, null, (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)), null);
				if (ptr == null)
				{
					<Module>.UnregisterClassW((char*)(&obj), (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)));
				}
			}
			return ptr;
		}
	}
	public enum KeyboardFirmwareUpdaterStatus
	{
		Start = 1,
		Success,
		Failure,
		ProcessCreateFailed,
		StartFailed,
		UpdaterNotFound
	}
	public enum KeyboardType
	{
		Khadgar,
		Martell,
		Tully,
		TullyRGB,
		AW420K,
		AW920KDongle,
		ProKBDongle
	}
}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 36)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BC@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 38)]
	[UnsafeValueType]
	[NativeCppClass]
	internal struct $ArrayType$$$BY0BD@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 34)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BB@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 40)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BE@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 48)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BI@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 56)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BM@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 56)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BM@_W
	{
	}
}
namespace Alienware_Peripherals_Common
{
	public delegate void MouseWmSettingChangeUpdateEventHandler(string interfaceName);
	public static class MouseWmSettingChangeNotifier
	{
		private unsafe static HWND__* _hwnd;

		private static bool _isInitialized = false;

		private static object _thisLock = new object();

		internal static string _interfaceName;

		private static MouseWmSettingChangeUpdateEventHandler <backing_store>MouseWmSettingChangeUpdateEvent;

		[SpecialName]
		public static event MouseWmSettingChangeUpdateEventHandler MouseWmSettingChangeUpdateEvent
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>MouseWmSettingChangeUpdateEvent = (MouseWmSettingChangeUpdateEventHandler)Delegate.Combine(<backing_store>MouseWmSettingChangeUpdateEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>MouseWmSettingChangeUpdateEvent = (MouseWmSettingChangeUpdateEventHandler)Delegate.Remove(<backing_store>MouseWmSettingChangeUpdateEvent, value);
			}
		}

		internal static void messageCallBack(object state)
		{
			string interfaceName = _interfaceName;
			<backing_store>MouseWmSettingChangeUpdateEvent?.Invoke(interfaceName);
		}

		[SpecialName]
		protected static void raise_MouseWmSettingChangeUpdateEvent(string value0)
		{
			<backing_store>MouseWmSettingChangeUpdateEvent?.Invoke(value0);
		}

		public unsafe static void Initialize()
		{
			try
			{
				Monitor.Enter(_thisLock);
				if (!_isInitialized)
				{
					_hwnd = createChangeNotifierMessageWindow();
					if (_hwnd != null)
					{
						_isInitialized = true;
					}
				}
			}
			finally
			{
				Monitor.Exit(_thisLock);
			}
		}

		public static void SetInterfaceName(string interfaceName)
		{
			_interfaceName = interfaceName;
		}

		private unsafe static HWND__* createChangeNotifierMessageWindow()
		{
			//IL_0003: Expected I, but got I8
			//IL_0011: Expected I4, but got I8
			//IL_0020: Expected I8, but got I
			//IL_002c: Expected I, but got I8
			//IL_002d: Expected I8, but got I
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_006e: Expected I, but got I8
			HWND__* ptr = null;
			$ArrayType$$$BY0BN@_W obj = ($ArrayType$$$BY0BN@_W)<Module>.??_C@_1DK@KBOMJHI@?$AAm?$AAo?$AAu?$AAs?$AAe?$AAW?$AAm?$AAS?$AAe?$AAt?$AAt?$AAi?$AAn?$AAg?$AAC?$AAh@;
			Unsafe.SkipInit(out tagWNDCLASSEXW tagWNDCLASSEXW2);
			// IL initblk instruction
			Unsafe.InitBlock(ref tagWNDCLASSEXW2, 0, 80);
			*(int*)(&tagWNDCLASSEXW2) = 80;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 8)) = (nint)<Module>.__unep@?mouseWmSettingChangeWindowWndProc@?A0xf00ae088@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)) = (nint)<Module>.GetModuleHandleW(null);
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 64)) = (nint)(&obj);
			if (<Module>.RegisterClassExW(&tagWNDCLASSEXW2) != 0)
			{
				ptr = <Module>.CreateWindowExW(0u, (char*)(&obj), null, 13565952u, 0, 0, 0, 0, null, null, (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)), null);
				if (ptr == null)
				{
					<Module>.UnregisterClassW((char*)(&obj), (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)));
				}
			}
			return ptr;
		}
	}
}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 58)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BN@$$CB_W
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 58)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $ArrayType$$$BY0BN@_W
	{
	}
}
namespace Alienware_Peripherals_Common
{
	public delegate void SnowMouseFirmwareUpdaterStatusEventHandler(SnowMouseFirmwareUpdaterStatus status, string interfaceName);
	public delegate void SnowMouseFirmwareUpdaterProgressEventHandler(int progress, string interfaceName);
	public static class SnowMouseFirmwareUpdater
	{
		private unsafe static HWND__* _hwnd;

		private static bool _isInitialized = false;

		private static object _thisLock = new object();

		internal static uint _broadcastMessage;

		internal static string _broadcastMessageName;

		internal static string _interfaceName;

		private static SnowMouseFirmwareUpdaterStatusEventHandler <backing_store>SnowMouseFirmwareUpdaterStatusEvent;

		private static SnowMouseFirmwareUpdaterProgressEventHandler <backing_store>SnowMouseFirmwareUpdaterProgressEvent;

		[SpecialName]
		public static event SnowMouseFirmwareUpdaterProgressEventHandler SnowMouseFirmwareUpdaterProgressEvent
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>SnowMouseFirmwareUpdaterProgressEvent = (SnowMouseFirmwareUpdaterProgressEventHandler)Delegate.Combine(<backing_store>SnowMouseFirmwareUpdaterProgressEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>SnowMouseFirmwareUpdaterProgressEvent = (SnowMouseFirmwareUpdaterProgressEventHandler)Delegate.Remove(<backing_store>SnowMouseFirmwareUpdaterProgressEvent, value);
			}
		}

		[SpecialName]
		public static event SnowMouseFirmwareUpdaterStatusEventHandler SnowMouseFirmwareUpdaterStatusEvent
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				<backing_store>SnowMouseFirmwareUpdaterStatusEvent = (SnowMouseFirmwareUpdaterStatusEventHandler)Delegate.Combine(<backing_store>SnowMouseFirmwareUpdaterStatusEvent, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				<backing_store>SnowMouseFirmwareUpdaterStatusEvent = (SnowMouseFirmwareUpdaterStatusEventHandler)Delegate.Remove(<backing_store>SnowMouseFirmwareUpdaterStatusEvent, value);
			}
		}

		internal static void messageCallBack(object state)
		{
			nint item = (state as Tuple<nuint, nint>).Item2;
			string interfaceName = _interfaceName;
			int progress = ((IntPtr)item).ToInt32();
			<backing_store>SnowMouseFirmwareUpdaterProgressEvent?.Invoke(progress, interfaceName);
		}

		[SpecialName]
		protected static void raise_SnowMouseFirmwareUpdaterStatusEvent(SnowMouseFirmwareUpdaterStatus value0, string value1)
		{
			<backing_store>SnowMouseFirmwareUpdaterStatusEvent?.Invoke(value0, value1);
		}

		[SpecialName]
		protected static void raise_SnowMouseFirmwareUpdaterProgressEvent(int value0, string value1)
		{
			<backing_store>SnowMouseFirmwareUpdaterProgressEvent?.Invoke(value0, value1);
		}

		public unsafe static void Initialize()
		{
			try
			{
				Monitor.Enter(_thisLock);
				if (!_isInitialized)
				{
					_broadcastMessage = 0u;
					_hwnd = createUpdaterMessageWindow();
					if (_hwnd != null)
					{
						_isInitialized = true;
					}
				}
			}
			finally
			{
				Monitor.Exit(_thisLock);
			}
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool StartUpdater(string updaterExeFullPath, string updaterWorkingDirPath, string broadcastMessageName, string interfaceName)
		{
			try
			{
				Monitor.Enter(_thisLock);
				if (_isInitialized)
				{
					_broadcastMessageName = broadcastMessageName;
					_interfaceName = interfaceName;
					fixed (char* ptr = &<Module>.PtrToStringChars(_broadcastMessageName))
					{
						_broadcastMessage = <Module>.RegisterWindowMessageW(ptr);
						if (_broadcastMessage != 0)
						{
							for (int i = 0; i < 2; i++)
							{
								ProcessStartInfo processStartInfo = new ProcessStartInfo(updaterExeFullPath, "-s");
								processStartInfo.WorkingDirectory = updaterWorkingDirPath;
								processStartInfo.CreateNoWindow = true;
								processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
								bool result;
								try
								{
									Process process = Process.Start(processStartInfo);
									raise_SnowMouseFirmwareUpdaterStatusEvent(SnowMouseFirmwareUpdaterStatus.Start, _interfaceName);
									int num;
									if (process.WaitForExit(900000))
									{
										num = process.ExitCode;
										if (num == 1)
										{
											string value = "PID_A516";
											if (!_interfaceName.Contains(value))
											{
												string value2 = "PID_A515";
												if (!_interfaceName.Contains(value2))
												{
													string value3 = "pid_a516";
													if (!_interfaceName.Contains(value3))
													{
														string value4 = "pid_a515";
														if (!_interfaceName.Contains(value4))
														{
															goto IL_00ec;
														}
													}
												}
											}
											num = 0;
										}
										goto IL_00ec;
									}
									try
									{
										process.Kill();
									}
									catch (System.Exception)
									{
									}
									continue;
									IL_00ec:
									raise_SnowMouseFirmwareUpdaterStatusEvent((SnowMouseFirmwareUpdaterStatus)num, _interfaceName);
									return true;
								}
								catch (System.Exception)
								{
									raise_SnowMouseFirmwareUpdaterStatusEvent(SnowMouseFirmwareUpdaterStatus.ProcessCreateFailed, _interfaceName);
									result = true;
									goto IL_0124;
								}
								continue;
								IL_0124:
								return result;
							}
						}
					}
				}
			}
			finally
			{
				Monitor.Exit(_thisLock);
			}
			return false;
		}

		private unsafe static HWND__* createUpdaterMessageWindow()
		{
			//IL_0003: Expected I, but got I8
			//IL_0011: Expected I4, but got I8
			//IL_0020: Expected I8, but got I
			//IL_002c: Expected I, but got I8
			//IL_002d: Expected I8, but got I
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_005d: Expected I, but got I8
			//IL_006e: Expected I, but got I8
			HWND__* ptr = null;
			$ArrayType$$$BY0BN@_W obj = ($ArrayType$$$BY0BN@_W)<Module>.??_C@_1DK@MNIJALKL@?$AAs?$AAn?$AAo?$AAw?$AAM?$AAo?$AAu?$AAs?$AAe?$AAU?$AAp?$AAd?$AAa?$AAt?$AAe?$AAr@;
			Unsafe.SkipInit(out tagWNDCLASSEXW tagWNDCLASSEXW2);
			// IL initblk instruction
			Unsafe.InitBlock(ref tagWNDCLASSEXW2, 0, 80);
			*(int*)(&tagWNDCLASSEXW2) = 80;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 8)) = (nint)<Module>.__unep@?mouseUpdaterWindowWndProc@?A0x06949dd5@Alienware_Peripherals_Common@@$$FYA_JPEAUHWND__@@I_K_J@Z;
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)) = (nint)<Module>.GetModuleHandleW(null);
			Unsafe.As<tagWNDCLASSEXW, long>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 64)) = (nint)(&obj);
			if (<Module>.RegisterClassExW(&tagWNDCLASSEXW2) != 0)
			{
				ptr = <Module>.CreateWindowExW(0u, (char*)(&obj), null, 13565952u, 0, 0, 0, 0, null, null, (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)), null);
				if (ptr == null)
				{
					<Module>.UnregisterClassW((char*)(&obj), (HINSTANCE__*)Unsafe.As<tagWNDCLASSEXW, ulong>(ref Unsafe.AddByteOffset(ref tagWNDCLASSEXW2, 24)));
				}
			}
			return ptr;
		}
	}
	public enum SnowMouseFirmwareUpdaterStatus
	{
		Success = 0,
		Start = 1,
		ProcessCreateFailed = 4,
		StartFailed = 5,
		UpdaterNotFound = 6,
		InvalidModel = 7,
		DongleRemovedPairingFailed = 8,
		HeadsetRemovedPairingFailed = 9,
		HeadsetNotFoundPairingFailed = 10,
		PairingFailed = 11
	}
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
internal struct __crt_locale_data_public
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
internal struct __crt_locale_pointers
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 72)]
[NativeCppClass]
internal struct _TP_CALLBACK_ENVIRON_V3
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	[CLSCompliant(false)]
	[NativeCppClass]
	public struct <unnamed-type-u>
	{
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		[NativeCppClass]
		[CLSCompliant(false)]
		public struct <unnamed-type-s>
		{
			private int <alignment member>;
		}

		[FieldOffset(0)]
		private int <alignment member>;
	}

	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 28)]
[UnsafeValueType]
[NativeCppClass]
internal struct _DEVICE_MANAGE_DATA_SET_ATTRIBUTES
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[UnsafeValueType]
[NativeCppClass]
internal struct _DEVICE_DATA_SET_RANGE
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 28)]
[UnsafeValueType]
[NativeCppClass]
internal struct _DEVICE_DSM_DEFINITION
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 32)]
[NativeCppClass]
[UnsafeValueType]
internal struct _DEVPROPCOMPKEY
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 48)]
[NativeCppClass]
internal struct tagMSG
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
internal struct _CUSTOM_SYSTEM_EVENT_TRIGGER_CONFIG
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 8)]
[NativeCppClass]
internal struct _ldiv_t
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 60)]
[UnsafeValueType]
[NativeCppClass]
internal struct tagTEXTMETRICW
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 24)]
[NativeCppClass]
internal struct tagPROPVARIANT
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	[UnsafeValueType]
	[NativeCppClass]
	internal struct $UnnamedClass$0xbeca459b$546$
	{
		[StructLayout(LayoutKind.Sequential, Size = 24)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xbeca459b$547$
		{
			[StructLayout(LayoutKind.Explicit, Size = 16)]
			[NativeCppClass]
			internal struct $UnnamedClass$0xbeca459b$548$
			{
				[FieldOffset(0)]
				private long <alignment member>;
			}

			private long <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $UnnamedClass$0xeb4f7d22$372$
	{
		[StructLayout(LayoutKind.Sequential, Size = 24)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xeb4f7d22$373$
		{
			[StructLayout(LayoutKind.Explicit, Size = 16)]
			[NativeCppClass]
			internal struct $UnnamedClass$0xeb4f7d22$374$
			{
				[FieldOffset(0)]
				private long <alignment member>;
			}

			private long <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $UnnamedClass$0x91c65320$371$
	{
		[StructLayout(LayoutKind.Sequential, Size = 24)]
		[NativeCppClass]
		internal struct $UnnamedClass$0x91c65320$372$
		{
			[StructLayout(LayoutKind.Explicit, Size = 16)]
			[NativeCppClass]
			internal struct $UnnamedClass$0x91c65320$373$
			{
				[FieldOffset(0)]
				private long <alignment member>;
			}

			private long <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	private long <alignment member>;
}
namespace ?A0xbeca459b
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct __clr_placement_new_t
	{
	}
}
[StructLayout(LayoutKind.Sequential, Size = 4)]
[NativeCppClass]
internal struct HDC__
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
[UnsafeValueType]
internal struct tagRECT
{
	private int <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
[UnsafeValueType]
internal struct _lldiv_t
{
	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 24)]
[NativeCppClass]
internal struct tagVARIANT
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	[NativeCppClass]
	[UnsafeValueType]
	internal struct $UnnamedClass$0xbeca459b$538$
	{
		[StructLayout(LayoutKind.Sequential, Size = 24)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xbeca459b$539$
		{
			[StructLayout(LayoutKind.Explicit, Size = 16)]
			[NativeCppClass]
			internal struct $UnnamedClass$0xbeca459b$540$
			{
				[StructLayout(LayoutKind.Sequential, Size = 16)]
				[NativeCppClass]
				internal struct $UnnamedClass$0xbeca459b$541$
				{
					private long <alignment member>;
				}

				[FieldOffset(0)]
				private long <alignment member>;
			}

			private long <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	[UnsafeValueType]
	[NativeCppClass]
	internal struct $UnnamedClass$0xeb4f7d22$364$
	{
		[StructLayout(LayoutKind.Sequential, Size = 24)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xeb4f7d22$365$
		{
			[StructLayout(LayoutKind.Explicit, Size = 16)]
			[NativeCppClass]
			internal struct $UnnamedClass$0xeb4f7d22$366$
			{
				[StructLayout(LayoutKind.Sequential, Size = 16)]
				[NativeCppClass]
				internal struct $UnnamedClass$0xeb4f7d22$367$
				{
					private long <alignment member>;
				}

				[FieldOffset(0)]
				private long <alignment member>;
			}

			private long <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	[UnsafeValueType]
	[NativeCppClass]
	internal struct $UnnamedClass$0x91c65320$363$
	{
		[StructLayout(LayoutKind.Sequential, Size = 24)]
		[NativeCppClass]
		internal struct $UnnamedClass$0x91c65320$364$
		{
			[StructLayout(LayoutKind.Explicit, Size = 16)]
			[NativeCppClass]
			internal struct $UnnamedClass$0x91c65320$365$
			{
				[StructLayout(LayoutKind.Sequential, Size = 16)]
				[NativeCppClass]
				internal struct $UnnamedClass$0x91c65320$366$
				{
					private long <alignment member>;
				}

				[FieldOffset(0)]
				private long <alignment member>;
			}

			private long <alignment member>;
		}

		[FieldOffset(0)]
		private long <alignment member>;
	}

	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 36)]
[NativeCppClass]
[UnsafeValueType]
internal struct _DEVICE_MANAGE_DATA_SET_ATTRIBUTES_OUTPUT
{
	private int <alignment member>;
}
namespace vc.cppcli.attributes.?A0xbe9c90d9
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal class CppInlineNamespaceAttribute : Attribute
	{
		public CppInlineNamespaceAttribute(string A_0)
		{
		}
	}
}
namespace ?A0xbe9c90d9
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct __clr_placement_new_t
	{
	}
}
namespace vc.cppcli.attributes.?A0xeb4f7d22
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal class CppInlineNamespaceAttribute : Attribute
	{
		public CppInlineNamespaceAttribute(string A_0)
		{
		}
	}
}
namespace vc.cppcli.modopts
{
	internal class IsChar8_t
	{
	}
}
namespace <CrtImplementationDetails>
{
	[Serializable]
	internal class Exception : System.Exception
	{
		protected Exception(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		public Exception(string message, System.Exception innerException)
			: base(message, innerException)
		{
		}

		public Exception(string message)
			: base(message)
		{
		}
	}
	[Serializable]
	internal class ModuleLoadException : System.Exception
	{
		public const string Nested = "A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n";

		protected ModuleLoadException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		public ModuleLoadException(string message, System.Exception innerException)
			: base(message, innerException)
		{
		}

		public ModuleLoadException(string message)
			: base(message)
		{
		}
	}
	[Serializable]
	internal class ModuleLoadExceptionHandlerException : ModuleLoadException
	{
		private const string formatString = "\n{0}: {1}\n--- Start of primary exception ---\n{2}\n--- End of primary exception ---\n\n--- Start of nested exception ---\n{3}\n--- End of nested exception ---\n";

		private System.Exception <backing_store>NestedException;

		public System.Exception NestedException
		{
			get
			{
				return <backing_store>NestedException;
			}
			set
			{
				<backing_store>NestedException = value;
			}
		}

		protected ModuleLoadExceptionHandlerException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			Type typeFromHandle = typeof(System.Exception);
			string name = "NestedException";
			NestedException = (System.Exception)info.GetValue(name, typeFromHandle);
			GC.KeepAlive(this);
		}

		public ModuleLoadExceptionHandlerException(string message, System.Exception innerException, System.Exception nestedException)
			: base(message, innerException)
		{
			NestedException = nestedException;
		}

		public override string ToString()
		{
			string text = ((InnerException == null) ? string.Empty : InnerException.ToString());
			string text2 = ((NestedException == null) ? string.Empty : NestedException.ToString());
			object[] array = new object[4];
			Type type = GetType();
			array[0] = type;
			string text3 = ((Message == null) ? string.Empty : Message);
			array[1] = text3;
			string text4 = ((text == null) ? string.Empty : text);
			array[2] = text4;
			string text5 = ((text2 == null) ? string.Empty : text2);
			array[3] = text5;
			string result = string.Format("\n{0}: {1}\n--- Start of primary exception ---\n{2}\n--- End of primary exception ---\n\n--- Start of nested exception ---\n{3}\n--- End of nested exception ---\n", array);
			GC.KeepAlive(this);
			return result;
		}

		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			Type typeFromHandle = typeof(System.Exception);
			System.Exception nestedException = NestedException;
			info.AddValue("NestedException", nestedException, typeFromHandle);
			GC.KeepAlive(this);
		}
	}
	internal class ModuleUninitializer : Stack
	{
		private static object @lock;

		internal static ModuleUninitializer _ModuleUninitializer;

		[SecuritySafeCritical]
		internal void AddHandler(EventHandler handler)
		{
			bool lockTaken = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				Monitor.Enter(@lock, ref lockTaken);
				RuntimeHelpers.PrepareDelegate(handler);
				Push(handler);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(@lock);
				}
			}
		}

		[SecurityCritical]
		static ModuleUninitializer()
		{
			@lock = new object();
			_ModuleUninitializer = new ModuleUninitializer();
		}

		[SecuritySafeCritical]
		private ModuleUninitializer()
		{
			EventHandler value = SingletonDomainUnload;
			AppDomain.CurrentDomain.DomainUnload += value;
			AppDomain.CurrentDomain.ProcessExit += value;
		}

		[PrePrepareMethod]
		[SecurityCritical]
		private void SingletonDomainUnload(object source, EventArgs arguments)
		{
			bool lockTaken = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				Monitor.Enter(@lock, ref lockTaken);
				IEnumerator enumerator = GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						((EventHandler)enumerator.Current)(source, arguments);
					}
				}
				finally
				{
					IEnumerator enumerator2 = enumerator;
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(@lock);
				}
			}
		}
	}
}
[NativeCppClass]
internal enum _RUNTIME_REPORT_TYPE
{

}
[NativeCppClass]
internal enum _MEM_DEDICATED_ATTRIBUTE_TYPE
{

}
[NativeCppClass]
internal enum _ENERGY_SAVER_STATUS
{

}
[NativeCppClass]
internal enum _POWER_LIMIT_TYPES
{

}
[NativeCppClass]
internal enum POWER_SETTING_ALTITUDE
{

}
[NativeCppClass]
internal enum _RTL_SYSTEM_GLOBAL_DATA_ID
{

}
[NativeCppClass]
internal enum _FILE_INFO_BY_NAME_CLASS
{

}
[NativeCppClass]
internal enum DIRECTORY_FLAGS
{

}
[NativeCppClass]
internal enum _QUEUE_USER_APC_FLAGS
{

}
[NativeCppClass]
internal enum _MACHINE_ATTRIBUTES
{

}
[NativeCppClass]
internal enum DEVELOPER_DRIVE_ENABLEMENT_STATE
{

}
[NativeCppClass]
internal enum WIN32_MEMORY_PARTITION_INFORMATION_CLASS
{

}
[NativeCppClass]
internal enum FILE_WRITE_FLAGS
{

}
[NativeCppClass]
internal enum FILE_FLUSH_MODE
{

}
[NativeCppClass]
internal enum _DISPLAYCONFIG_ADVANCED_COLOR_MODE
{

}
[NativeCppClass]
internal enum LEGACY_TOUCHPAD_FEATURES
{

}
[NativeCppClass]
internal enum TOUCHPAD_SENSITIVITY_LEVEL
{

}
[NativeCppClass]
internal enum _WINDOW_PLACEMENT_STATE
{

}
[NativeCppClass]
internal enum _WINDOW_ACTION_KINDS
{

}
[NativeCppClass]
internal enum _WINDOW_ACTION_MODIFIERS
{

}
[NativeCppClass]
internal enum _MOVESIZE_OPERATION
{

}
[NativeCppClass]
internal enum ALLOC_CONSOLE_MODE
{

}
[NativeCppClass]
internal enum ALLOC_CONSOLE_RESULT
{

}
namespace std
{
	[NativeCppClass]
	internal enum align_val_t : ulong
	{

	}
}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_gchost_0000_0000_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_gchost_0000_0000_0002
{

}
[NativeCppClass]
internal enum ValidatorFlags
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0000_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0000_0002
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0000_0003
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0000_0004
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0000_0005
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0009_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0009_0002
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0009_0003
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0011_0001
{

}
[NativeCppClass]
internal enum ETaskType
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0020_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0021_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0021_0002
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0028_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0028_0002
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0028_0003
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0028_0004
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0030_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0030_0002
{

}
[NativeCppClass]
internal enum _CLRAssemblyIdentityFlags
{

}
[NativeCppClass]
internal enum _hostBiningPolicyModifyFlags
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0040_0001
{

}
[NativeCppClass]
internal enum _HostApplicationPolicy
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0045_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0046_0001
{

}
[NativeCppClass]
internal enum __MIDL___MIDL_itf_mscoree_0000_0048_0001
{

}
[NativeCppClass]
internal enum _crt_argv_mode
{

}
[NativeCppClass]
internal enum _crt_exit_return_mode
{

}
[NativeCppClass]
internal enum _crt_exit_cleanup_mode
{

}
[NativeCppClass]
internal enum _crt_app_type
{

}
[NativeCppClass]
internal enum ISA_AVAILABILITY
{

}
[NativeCppClass]
internal enum _EVENT_INFO_CLASS
{

}
[NativeCppClass]
internal enum __vcrt_lock_id
{

}
[NativeCppClass]
internal enum __scrt_module_type
{

}
[NativeCppClass]
internal enum __scrt_native_startup_state
{

}
namespace <CrtImplementationDetails>
{
	[NativeCppClass]
	internal enum TriBool
	{

	}
	[NativeCppClass]
	internal enum Progress
	{

	}
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct DefaultDomain
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	[NativeCppClass]
	internal struct LanguageSupport
	{
		private long <alignment member>;
	}
}
[StructLayout(LayoutKind.Sequential, Size = 8)]
[NativeCppClass]
internal struct gcroot<System::String ^>
{
	private long <alignment member>;
}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct $ArrayType$$$BY0A@P6AHXZ
	{
	}
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
[UnsafeValueType]
internal struct _EVENT_DESCRIPTOR
{
	private long <alignment member>;
}
namespace <CppImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	[NativeCppClass]
	internal struct $ArrayType$$$BY00Q6MPEBXXZ
	{
	}
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct $ArrayType$$$BY0A@P6AXXZ
	{
	}
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[UnsafeValueType]
[NativeCppClass]
internal struct _EVENT_DATA_DESCRIPTOR
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	[NativeCppClass]
	internal struct $UnnamedClass$0xeb4f7d22$379$
	{
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xeb4f7d22$380$
		{
			private short <alignment member>;
		}

		[FieldOffset(0)]
		private int <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	[NativeCppClass]
	internal struct $UnnamedClass$0xdf32f105$317$
	{
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		[NativeCppClass]
		internal struct $UnnamedClass$0xdf32f105$318$
		{
			private short <alignment member>;
		}

		[FieldOffset(0)]
		private int <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	[NativeCppClass]
	internal struct $UnnamedClass$0x91c65320$321$
	{
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		[NativeCppClass]
		internal struct $UnnamedClass$0x91c65320$322$
		{
			private short <alignment member>;
		}

		[FieldOffset(0)]
		private int <alignment member>;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	[NativeCppClass]
	internal struct $UnnamedClass$0x88c8ed9d$317$
	{
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		[NativeCppClass]
		internal struct $UnnamedClass$0x88c8ed9d$318$
		{
			private short <alignment member>;
		}

		[FieldOffset(0)]
		private int <alignment member>;
	}

	private long <alignment member>;
}
[StructLayout(LayoutKind.Sequential, Size = 1)]
[NativeCppClass]
internal struct __crt_fast_encoded_nullptr_t
{
}
namespace ?A0xeb4f7d22
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct __clr_placement_new_t
	{
	}
}
[StructLayout(LayoutKind.Sequential, Size = 56)]
[NativeCppClass]
[UnsafeValueType]
internal struct tagTEXTMETRICA
{
	private int <alignment member>;
}
namespace vc.cppcli.attributes.?A0xdf32f105
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal class CppInlineNamespaceAttribute : Attribute
	{
		public CppInlineNamespaceAttribute(string A_0)
		{
		}
	}
}
[StructLayout(LayoutKind.Sequential, Size = 8)]
[NativeCppClass]
internal struct _iobuf
{
	private long <alignment member>;
}
namespace _CPPCLI_IMPL_DETAILS
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct AtExitLock
	{
	}
}
namespace ?A0xdf32f105
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct __clr_placement_new_t
	{
	}
}
namespace vc.cppcli.attributes.?A0x91c65320
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal class CppInlineNamespaceAttribute : Attribute
	{
		public CppInlineNamespaceAttribute(string A_0)
		{
		}
	}
}
namespace <CrtImplementationDetails>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct ThisModule
	{
	}
}
namespace ?A0x91c65320
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct __clr_placement_new_t
	{
	}
}
namespace vc.cppcli.attributes.?A0x88c8ed9d
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal class CppInlineNamespaceAttribute : Attribute
	{
		public CppInlineNamespaceAttribute(string A_0)
		{
		}
	}
}
[StructLayout(LayoutKind.Sequential, Size = 16)]
[NativeCppClass]
internal struct _EXCEPTION_POINTERS
{
	private long <alignment member>;
}
namespace ?A0x88c8ed9d
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeCppClass]
	internal struct __clr_placement_new_t
	{
	}
}
