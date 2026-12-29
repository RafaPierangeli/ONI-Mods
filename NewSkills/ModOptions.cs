using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace NewSkills
{

[JsonObject(MemberSerialization.OptIn)]
//[ConfigFile("config.json", true)]
//[ModInfo("https://www.github.com/peterhaneve/ONIMods")]
public class ModOptions
{
    [Option("Enable Mass Pop-up", "Enable percent of mass dig.")]
    [JsonProperty]
    public bool EnableMassPopUp { get; set; }

    public ModOptions()
    {
        EnableMassPopUp = true; 
    }
}
}