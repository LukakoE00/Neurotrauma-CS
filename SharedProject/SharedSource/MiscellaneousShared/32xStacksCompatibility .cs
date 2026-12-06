namespace Neurotrauma;
// just so people would stop complaining about their morphine not working!
// and just as a good qol feature for those who use 32x stacks (xml one) <- maybe in future add support for lua one too?
internal static class _32xStacksCompatibility
{
    // excluded antibloodloss2 (O- blood)
    private static readonly (string Name, string Identifier)[] ItemsToOverrideBase =
    {
    #region vanilla medical items override
    ("Morphine", "antidama1"),
    ("Opium", "opium"),
    ("Bandage", "antibleeding1"),
    ("Plastiseal", "antibleeding2"),
    ("Antibiotic glue", "antibleeding3"),
    ("Fentanyl", "antidama2"),
    ("Saline", "antibloodloss1"),
    ("Broad Spectrum Antibiotics", "antibiotics"),
    ("Deusizine", "deusizine"),
    ("Liquid Oxygen", "liquidoxygenite"),
    ("Calyxanide", "calyxanide"),
    ("Haloperidol", "antipsychosis"),
    ("Naloxone", "antinarc"),
    ("Anti Rad", "antirad"),
    ("Paralysis Antidote", "antiparalysis"),
    ("Adrenaline", "adrenaline"),
    ("Tonic liquid", "tonicliquid"),
    ("Stabilozine", "stabilozine"),
    ("Morbusine Antidote", "morbusineantidote"),
    ("Cyanide Antidote", "cyanideantidote"),
    ("Sufforine Antidote", "sufforinantidote"),
    ("Delirium Antidote", "deliriumineantidote"),
    ("Pomegrenade Extract", "pomegrenadeextract"),
    ("Chloral Hydrate", "chloralhydrate"),
    ("Radio toxin", "radiotoxin"),
    ("Morbisine", "morbusine"),
    ("Cyanide", "cyanide"),
    ("Sufforine", "sufforin"),
    ("Deliriumine", "deliriumine"),
    ("Paralyzant", "paralyzant"),
    ("Raptor Bane Extract", "raptorbaneextract"),
    ("Bufo toxin", "hallucinogenicbufotoxin"),
    ("Sulfiric acid", "sulphuricacid"),
    ("Methamphetamine", "meth"),
    ("Anabolic Steroids", "steroids"),
    ("Hyperzine", "hyperzine"),
    ("Ethanol", "ethanol"),
    ("Energy Drink", "energydrink"),
    ("Protein Bar", "proteinbar"),
    ("Mindsense", "mindsense"),
    ("Combat Stimulant", "combatstimulantsyringe"),
    ("Pressure Stabilizer", "pressurestabilizer"),
    ("Endocrine booster", "endocrinebooster"),
    ("Sulfiric Acid Syringe", "sulphuricacidsyringe"),
    ("Rum", "rum")
#endregion
    };
    private static readonly (string Name, string Identifier)[] ItemsToOverrideNTCS =
    {
    #region neurotrauma items override
    ("Blank donor card", "bloodcollector"),
    ("Blood pack O-", "antibloodloss2"), //interestingly bloodpacko_negative doesn't work :think:
    ("Blood pack O+", "bloodpacko_positive"),
    ("Blood pack A+", "bloodpacka_positive"),
    ("Blood pack A-", "bloodpacka_negative"),
    ("Blood pack B+", "bloodpackb_positive"),
    ("Blood pack B-", "bloodpackb_negative"),
    ("Blood pack AB+", "bloodpackab_positive"),
    ("Blood pack AB-", "bloodpackab_negative"),
    ("Empty blood pack", "emptybloodpack"),
    ("Antibiotic ointment", "ointment"),
    ("Azathioprine", "immunosuppressant"),
    ("Tourniquet", "tourniquet"),
    ("Gypsum", "gypsum"),
    ("Ringer's solution", "ringerssolution"),
    ("Mannitol", "mannitol"),
    ("Thiamine", "thiamine"),
    ("Streptokinase", "streptokinase"),
    ("Propofol", "propofol"),
    ("Analgesic Tank", "analgesictank"),
    ("Toxic Filter", "toxfilter"),
    ("dialyzer", "dialyzer"),
    ("Suture", "suture"),
    ("Drainage", "drainage"),
    ("Endovascular Balloon", "endovascballoon"),
    ("Medical Stent", "medstent"),
    ("Antiseptic", "antiseptic"),
    ("Sodium Nitroprusside", "pressuremeds") // who even uses this
    #endregion
    };

    //private static readonly (string Name, string Identifier)[] ItemsToOverrideNTCSThermal =
    //{
     //#region NTCS Thermal items override
     //("Heatpads", "heatpads"),
     //("Warm rag", "warm_rag")
     //#endregion
    //};
    //private static readonly (string Name, string Identifier)[] ItemsToOverrideNTCSGrafting  =
    //{
     //#region NTCS Grafting override
     //#endregion
    //};
    public static void Register()
    {
        bool OverrideNeurotraumaItems = NTConfig.Get("NT_EnableNeurotrauma32xStacksCompatibility", true);
        //check if 32x stacks is enabled
        bool Is32xStacksEnabled = HF.IsWorkshopPackageEnabledByID("2683570256");
        if (!Is32xStacksEnabled) { return; }
        HF.PrintUtility("Found 32x Stacks package, overriding items");

        // check if NTCS addons are present
        //bool IsNTCSThermalEnabled = HF.IsWorkshopPackageEnabledByID("3821023763");
        //bool IsNTCSGraftingEnabled = HF.IsWorkshopPackageEnabledByID("3836733196");

        // Base NTCS and 32x Stacks are present?
        OverrideItems(ItemsToOverrideBase);
        if (OverrideNeurotraumaItems) { 
            OverrideItems(ItemsToOverrideNTCS);
        }
        // NTCS thermal is present?
        //if (IsNTCSThermalEnabled && OverrideNeurotraumaItems) {
        //    OverrideItems(ItemsToOverrideNTCSThermal);
        //}
        // NTCS grafting is present?
        //if (IsNTCSGraftingEnabled && OverrideNeurotraumaItems) {
        //    OverrideItems(ItemsToOverrideNTCSGrafting);
        //}
    }
    private static void OverrideItems(IEnumerable<(string Name, string Identifier)> items)
    {
        foreach (var entry in items)
        {
            ItemPrefab? prefab = ItemPrefab.Prefabs.FirstOrDefault(item => item.Identifier.Value == entry.Identifier);

            if (prefab == null)
            {
                HF.PrintError($"32x Stacks compatibility: item prefab '{entry.Identifier}' ({entry.Name}) was not found.");
                continue;
            }
            SetCharacterStackLimit(prefab);
        }
    }
    private static void SetCharacterStackLimit(ItemPrefab prefab)
    {
        // use reflection to access the private setter for MaxStackSizeCharacterInventory
        // please don't break :pray:
        PropertyInfo? characterMaxSizeProperty = typeof(ItemPrefab)
            .GetProperty(
                nameof(ItemPrefab.MaxStackSizeCharacterInventory),
                BindingFlags.Instance | BindingFlags.Public
            );

        if (characterMaxSizeProperty == null)
        {
            HF.PrintError($"32x Stacks compatibility: character stack property was not found {prefab.Identifier.Value}");
            return;
        }

        MethodInfo? setter = characterMaxSizeProperty.GetSetMethod(nonPublic: true);

        if (setter == null)
        {
            HF.PrintError($"32x Stacks compatibility: private stack setter was not found {prefab.Identifier.Value}");
            return;
        }

        object? previousValue = characterMaxSizeProperty.GetValue(prefab);
        // set the value to 32 or the max stack size
        setter.Invoke(prefab, new object[] { Math.Min(prefab.maxStackSize, 32) });

        if (NTConfig.Get("NT_DEBUG_MODE", true))
        {
            object? currentValue = characterMaxSizeProperty.GetValue(prefab);
            HF.Print($"Set {prefab.Identifier.Value} character stack limit: {previousValue} -> {currentValue}.");
        }
    }
}