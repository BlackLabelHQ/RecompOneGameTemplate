using RecompOne.Runtime.Memory;
using Recompiled;

var title = "PLACEHOLDERRecomp";

var asm = System.Reflection.Assembly.GetExecutingAssembly();

if (Array.Find(asm.GetManifestResourceNames(), n => n.EndsWith(".languages.json", StringComparison.OrdinalIgnoreCase)) is { } languagesRes)
    RecompOne.Runtime.Runtime.AddLanguages(asm, languagesRes);

/* Register your menus here - Examples Below */

//TerrainPatch.Register();
//WidescreenPatch.Register();
//WidescreenSettings.Register();


RecompOne.Runtime.Runtime.Run(() => Entry.Run(new PSMemory(0x00400000), args.Length > 0 ? args[0] : null, title));
return 0;
