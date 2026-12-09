using RecompOne.Runtime.Memory;
using Recompiled;

var title = "PLACEHOLDERRecomp";

/* Select Standard UI or Big Picture UI */
RecompOne.Runtime.Runtime.UserInterface = new RecompOne.UI.ImGuiInterface();
//RecompOne.Runtime.Runtime.UserInterface = RecompOne.UI.BigPicture.UserInterfaces.Create();

var asm = System.Reflection.Assembly.GetExecutingAssembly();
if (Array.Find(asm.GetManifestResourceNames(), n => n.EndsWith(".languages.json")) is { } strings)
    RecompOne.UI.Localization.MergeEmbedded(asm, strings);

/* Register your menus here - Examples Below */
//TerrainPatch.Register();
//WidescreenPatch.Register();
//WidescreenSettings.Register();

/* Logging Options */
//RecompOne.Runtime.Log.BiosOn = true;
//RecompOne.Runtime.Log.CdOn = true;
//RecompOne.Runtime.Log.DmaOn = true;
//RecompOne.Runtime.Log.GpuOn = true;
//RecompOne.Runtime.Log.IrqOn = true;
//RecompOne.Runtime.Log.MdecOn = true;
//RecompOne.Runtime.Log.SdkOn = true;
//RecompOne.Runtime.Log.SpuOn = true;
//RecompOne.Runtime.Log.VSyncOn = true;

RecompOne.Runtime.Runtime.Run(() => Entry.Run(new PSMemory(0x00400000), args.Length > 0 ? args[0] : null, title));
return 0;
