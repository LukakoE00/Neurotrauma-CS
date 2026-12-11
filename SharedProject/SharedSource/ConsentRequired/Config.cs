using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Barotrauma.LuaCs.Events;
using MoonSharp.Interpreter;

namespace Neurotrauma;

public static class ConsentRequiredConfig
{

    public static List<string> AffectedItems = new List<string>()
	{
		// TODO: Make these afflictions use the new ID's!!!!!!!!

		// Neurotrauma
		// "healthscanner", // whats a tiny bit of radiation damage between friends?
		"bloodanalyzer", 
		"opium", 
		"antidama1", 
		"antidama2", 
		"antibleeding3", 
		"propofol", 
		"mannitol",
		"pressuremeds", 
		"meth",
		"needle",
		"adrenaline",
		"multiscalpel", 
		"advscalpel",
		"advhemostat", 
		"advretractors", 
		"tweezers",
		"surgicaldrill", 
		"surgerysaw",
		"organscalpel_liver", 
		"organscalpel_lungs", 
		"organscalpel_kidneys",
		"organscalpel_heart", 
		"organscalpel_brain", 
		"emptybloodpack", 
		"bloodpack",
		"alienblood",
		"tourniquet", 
		"defibrillator", 
		"aed", 
		"bvm", 
		"antibiotics", 
		"sulphuricacid", 
		"divingknife", 
		"divingknifedementonite",
		"divingknifehardened",
		"crowbar", 
		"crowbardementonite", 
		"crowbarhardened", 
		"stasisbag", 
		"autocpr", 
		// NeuroEyes
		"organscalpel_eyes",
		"blahajplusplus",
		// Pharmacy
		"custompill",
		"custompill_horsepill",
		"custompill_tablets",
		// vanilla
		"toyhammer",
	};

}
