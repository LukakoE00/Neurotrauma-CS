using MoonSharp.Interpreter;

namespace Neurotrauma;
// just so people would stop complaining about their morphine not working!
// and just as a good qol feature for those who use 32x stacks (xml one) 
public static class _32xStacksCompatibility
{
    // TODO add actuall lua support and not half baked C# support!
    // TODO move all of the addon support to their respective addons as this is a LOT of arrays
    // TODO fix o- bloodpacks registering as "blood pack" and many more items losing their description
    // TODO cleanup error handling
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideBase =
    {
    #region vanilla medical items override
    DefineItem("Morphine", "antidama1"),
    DefineItem("Opium", "opium"),
    DefineItem("Bandage", "antibleeding1"),
    DefineItem("Plastiseal", "antibleeding2"),
    DefineItem("Antibiotic glue", "antibleeding3"),
    DefineItem("Fentanyl", "antidama2"),
    DefineItem("Saline", "antibloodloss1"),
    DefineItem("Broad Spectrum Antibiotics", "antibiotics"),
    DefineItem("Deusizine", "deusizine"),
    DefineItem("Liquid Oxygen", "liquidoxygenite"),
    DefineItem("Calyxanide", "calyxanide"),
    DefineItem("Haloperidol", "antipsychosis"),
    DefineItem("Naloxone", "antinarc"),
    DefineItem("Anti Rad", "antirad"),
    DefineItem("Paralysis Antidote", "antiparalysis"),
    DefineItem("Adrenaline", "adrenaline"),
    DefineItem("Tonic liquid", "tonicliquid"),
    DefineItem("Stabilozine", "stabilozine"),
    DefineItem("Morbusine Antidote", "morbusineantidote"),
    DefineItem("Cyanide Antidote", "cyanideantidote"),
    DefineItem("Sufforine Antidote", "sufforinantidote"),
    DefineItem("Delirium Antidote", "deliriumineantidote"),
    DefineItem("Pomegrenade Extract", "pomegrenadeextract"),
    DefineItem("Chloral Hydrate", "chloralhydrate"),
    DefineItem("Radio toxin", "radiotoxin"),
    DefineItem("Morbisine", "morbusine"),
    DefineItem("Cyanide", "cyanide"),
    DefineItem("Sufforine", "sufforin"),
    DefineItem("Deliriumine", "deliriumine"),
    DefineItem("Paralyzant", "paralyzant"),
    DefineItem("Raptor Bane Extract", "raptorbaneextract"),
    DefineItem("Bufo toxin", "hallucinogenicbufotoxin"),
    DefineItem("Sulfiric acid", "sulphuricacid"),
    DefineItem("Methamphetamine", "meth"),
    DefineItem("Anabolic Steroids", "steroids"),
    DefineItem("Hyperzine", "hyperzine"),
    DefineItem("Ethanol", "ethanol"),
    DefineItem("Energy Drink", "energydrink"),
    DefineItem("Protein Bar", "proteinbar"),
    DefineItem("Mindsense", "mindsense"),
    DefineItem("Combat Stimulant", "combatstimulantsyringe"),
    DefineItem("Pressure Stabilizer", "pressurestabilizer"),
    DefineItem("Endocrine booster", "endocrinebooster"),
    DefineItem("Sulfiric Acid Syringe", "sulphuricacidsyringe"),
    DefineItem("Rum", "rum")
#endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCS =
    {
    #region neurotrauma items override
    DefineItem("Blank donor card", "bloodcollector"),
    DefineItem("Blood pack O-", "antibloodloss2"), //interestingly bloodpacko_negative doesn't work :think:
    DefineItem("Blood pack O+", "bloodpacko_positive"),
    DefineItem("Blood pack A+", "bloodpacka_positive"),
    DefineItem("Blood pack A-", "bloodpacka_negative"),
    DefineItem("Blood pack B+", "bloodpackb_positive"),
    DefineItem("Blood pack B-", "bloodpackb_negative"),
    DefineItem("Blood pack AB+", "bloodpackab_positive"),
    DefineItem("Blood pack AB-", "bloodpackab_negative"),
    DefineItem("Empty blood pack", "emptybloodpack"),
    DefineItem("Antibiotic ointment", "ointment"),
    DefineItem("Azathioprine", "immunosuppressant"),
    DefineItem("Tourniquet", "tourniquet", false),
    DefineItem("Gypsum", "gypsum", false),
    DefineItem("Ringer's solution", "ringerssolution"),
    DefineItem("Mannitol", "mannitol"),
    DefineItem ("Thiamine", "thiamine"),
    DefineItem("Streptokinase", "streptokinase"),
    DefineItem("Propofol", "propofol"),
    DefineItem("Analgesic Tank", "analgesictank"),
    DefineItem("Toxic Filter", "toxfilter"),
    DefineItem("dialyzer", "dialyzer"),
    DefineItem("Suture", "suture"),
    DefineItem("Drainage", "drainage", false),
    DefineItem ("Endovascular Balloon", "endovascballoon", false),
    DefineItem ("Medical Stent", "medstent", false),
    DefineItem("Antiseptic", "antiseptic"),
    DefineItem("Sodium Nitroprusside", "pressuremeds")
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSThermal =
    {
    #region NTCS Thermal items override
    DefineItem("Heatpads", "heatpads"),
    DefineItem("Warm rag", "warm_rag"),
    DefineItem("Warm I.V Bag", "warm_iv_bag"),
    DefineItem("Alteplase", "alteplase"),
    DefineItem("Furosemide", "furosemide"),
    DefineItem("Stasis-Starter", "stasis_starter"),
    DefineItem("A.A.F.N", "aafn"),
    DefineItem("Cryo Tank", "cryotank"),
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSGrafting =
    {
    #region NTCS Grafting items override
    DefineItem("DNA Ligation Enhancer", "GraftingCure"),
    DefineItem("DNA Splicer", "DNASplicer"),
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSNaniteIntegration =
    {
    #region NTCS Nanite Integration items override
    DefineItem("Nanite Base", "nanitebase"),
    DefineItem("Nanite Remover", "naniteremover"),
    DefineItem("Reconstructor Nanite", "reconstructornanite"),
    DefineItem("Bone fix Nanite", "bonefixnanite"),
    DefineItem("Antioxnanite", "antitoxnanite"),
    DefineItem("Oxygen Blood Nanite", "oxybloodnanite"),
    DefineItem("Neural Nanite", "neuralnanite"),
    DefineItem("Husk Nanite", "husknanite"),
    DefineItem("Vigor Buff Nanite", "vigorbuffnanite"),
    DefineItem("Hyper Buff Nanite", "hyperbuffnanite"),
    DefineItem("Vision Buff Nanite", "visionbuffnanite"),
    DefineItem("Emergency Energy Injection", "emergencyenergyinjection"),
    DefineItem("Fulgurium Battery Cell", "fulguriumbatterycell")
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSEyes =
    {
    #region NTCS Eyes items override
    DefineItem("Organic Lens", "it_organiclens"),
    DefineItem("Medical Lens", "it_medicallens"),
    DefineItem("Electrical Lens", "it_electricallens"),
    DefineItem("Nightvision Lens", "it_nightlens"),
    DefineItem("Thermal Lens", "it_thermallens"),
    DefineItem("Plastic Eyes", "it_plasticeye"),
    DefineItem("Eye Drops", "it_eyedrop"),
    DefineItem("Eye Connector", "it_eyeconnector")
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSInfections =
    {
    #region NTCS Infections items override
    DefineItem("Ampicillin", "ampicillin"),
    DefineItem("Augmentin", "augmentin"),
    DefineItem("Vancomycin", "vancomycin"),
    DefineItem("Gentamicin", "gentamicin"),
    DefineItem("Co-trimoxazole", "cotrim"),
    DefineItem("Imipenem", "imipenem"),
    DefineItem("Ceftazidime", "ceftazidime"),
    DefineItem("Dextromethorphan", "dextromethorphan"),
    DefineItem("Remdesivir", "remdesivir"),
    DefineItem("Zinc supplement", "zincsupplement"),
    DefineItem("Hydrocortisone", "hydrocortisone"),
    DefineItem("Ascorbic Acid", "ascorbicacid"),
    DefineItem ("Streptococcus tube", "streptube"),
    DefineItem("Staphylococcus tube", "staphtube"),
    DefineItem("Pseudomonas tube", "pseudotube"),
    DefineItem("Provobacter tube", "provotube"),
    DefineItem("Aerogonella tube", "aerotube"),
    DefineItem("MRSA tube", "mrsatube"),
    DefineItem("Culture tube", "culturetube"),
    DefineItem("Streptococcus Vaccine", "strepvac"),
    DefineItem("Staphylococcus Vaccine", "staphvac"),
    DefineItem("Pseudomonas Vaccine", "pseudovac"),
    DefineItem("Provobacter Vaccine", "provovac"),
    DefineItem("Aerogonella Vaccine", "aerovac"),
    DefineItem("Influenza Vaccine", "fluvac"),
    DefineItem("Europan Cough Vaccine", "europanvac"),
    DefineItem("Viral medium", "viralmedium"),
    DefineItem("Common cold", "coldviralmedium"),
    DefineItem("Influenza", "fluviralmedium"),
    DefineItem("Europan Cough", "europanviralmedium"),
    DefineItem("Weaponized Streptococcus", "weaponstrep"),
    DefineItem("Weaponized Staphylococcus", "weaponstaph"),
    DefineItem("Weaponized Pseudomonas", "weaponpseudo"),
    DefineItem("Weaponized Provobacter", "weaponprovo"),
    DefineItem("Weaponized Aerogonella", "weaponaero"),
    DefineItem("Weaponized MRSA", "weaponmrsa")
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSSurgeryPlus =
    {
    #region NTCS SurgeryPlus items override
    DefineItem("Triage tags", "triagetag"),
    DefineItem("Manual Triage Tags", "manualtriagetag"),
    DefineItem("Mannitol Plus", "mannitolplus"),
    DefineItem("Experimental Treatment", "experimentaltreatment"),
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSCybernetics =
    {
    #region NTCS Cybernetics items override
    DefineItem("Immunosuppressant Inhaler", "immunosuppressantinhaler"),
    DefineItem("Blood Pack C+", "bloodpackabc_positive")
    #endregion
    };
    private static readonly (string Name, string Identifier, bool followMaxStackSize)[] ItemsToOverrideNTCSPharmacy =
    {
    #region NTCS Pharmacy items override
    DefineItem("Base Custom Pill", "custompill"),
    DefineItem("Horse Pill", "custompill_horsepill"),
    DefineItem("Custom Tablets", "custompill_tablets"),

    #endregion
    };

    //add ability for other addons to add their own items cause it's nice to do and why not
    private static bool hasRegistered;
    private static readonly List<(string Name, string Identifier, bool followMaxStackSize)> ItemsToOverrideCustomAddons = new();
    private static List<(string Identifier, int characterMaxStackSize, int maxStackSize)> RegisteredItems = new();
    public static (string Name, string Identifier, bool followMaxStackSize) DefineItem(string Name, string Identifier, bool followMaxStackSize = true)
    {
        // used for cases where item preferably should be 32x but MaxStackSize stops it from happening
        return (Name, Identifier, followMaxStackSize);
    }
    public static void AddItems(IEnumerable<(string Name, string Identifier, bool followMaxStackSize)> items)
    {
        if (items == null) return;
        var newItems = new List<(string Name, string Identifier, bool followMaxStackSize)>();

        // simple duplicate check
        foreach (var item in items)
        {
            if (ItemsToOverrideCustomAddons.Any(existing =>
                existing.Identifier.Equals(item.Identifier, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            ItemsToOverrideCustomAddons.Add(item);
            newItems.Add(item);
        }
        // add this so no matter of load order, they will always register
        if (hasRegistered && CanOverrideNeurotraumaItems())
        {
            OverrideItems(newItems);
        }
    }
    public static void AddItemsLua(Table items)
    {
        if (items == null) return;

        var itemsToRegister = new List<(string Name, string Identifier, bool followMaxStackSize)>();

        foreach (TablePair pair in items.Pairs)
        {
            Table item = pair.Value.Table;
            DynValue nameValue = item.Get("name");
            DynValue identifierValue = item.Get("identifier");
            DynValue followValue = item.Get("followMaxStackSize");

            if (nameValue.Type != DataType.String || identifierValue.Type != DataType.String) return;

            bool followMaxStackSize = followValue.IsNil() ? true : followValue.Boolean;
            itemsToRegister.Add((nameValue.String, identifierValue.String, followMaxStackSize));
        }
        AddItems(itemsToRegister);
    }
    private static bool Is32xStacksEnabled()
    {
        return HF.IsWorkshopPackageEnabledByID("2683570256");
    }
    private static bool CanOverrideNeurotraumaItems()
    {
        return NTConfig.Get("NT_EnableNeurotrauma32xStacksCompatibility", true);
    }
    [MoonSharpHidden]
    public static void Register()
    {
        bool OverrideNeurotraumaItems = CanOverrideNeurotraumaItems();
        //check if 32x stacks is enabled
        if (!Is32xStacksEnabled()) return;
        HF.PrintUtility("Found 32x Stacks package, overriding items");
        if (hasRegistered) return; // just in case
        hasRegistered = true;

        // check if NTCS addons are present
        bool IsNTCSThermalEnabled = HF.IsWorkshopPackageEnabledByID("3821023763");
        bool IsNTCSGraftingEnabled = HF.IsWorkshopPackageEnabledByID("3836733196");
        bool IsNTCSNaniteIntegrationEnabled = HF.IsWorkshopPackageEnabledByID("3816472416");
        bool IsNTCSEyesEnabled = HF.IsWorkshopPackageEnabledByID("3820738363");
        bool IsNTCSInfectionsEnabled = HF.IsWorkshopPackageEnabledByID("3816468450");
        bool IsNTCSSurgeryPlusEnabled = HF.IsWorkshopPackageEnabledByID("3816469440");
        bool IsNTCSCyberneticsEnabled = HF.IsWorkshopPackageEnabledByID("3816467889");
        bool IsNTCSPharmacyEnabled = HF.IsWorkshopPackageEnabledByID("3816469939");

        // Base NTCS and 32x Stacks are present?
        OverrideItems(ItemsToOverrideBase);
        if (OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCS);
            OverrideItems(ItemsToOverrideCustomAddons);
        }
        // NTCS thermal is present?
        if (IsNTCSThermalEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSThermal);
        }
        // NTCS grafting is present?
        if (IsNTCSGraftingEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSGrafting);
        }
        // NTCS Nanite Integration is present?
        if (IsNTCSNaniteIntegrationEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSNaniteIntegration);
        }
        // NTCS Eyes is present?
        if (IsNTCSEyesEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSEyes);
        }
        // NTCS Infections is present?
        if (IsNTCSInfectionsEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSInfections);
        }
        // NTCS Surgery Plus is present?
        if (IsNTCSSurgeryPlusEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSSurgeryPlus);
        }
        // NTCS Cybernetics is present?
        if (IsNTCSCyberneticsEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSCybernetics);
        }
        // NTCS Pharmacy present
        if (IsNTCSPharmacyEnabled && OverrideNeurotraumaItems)
        {
            OverrideItems(ItemsToOverrideNTCSPharmacy);
        }
    }
    [MoonSharpHidden]
    public static void ClientUnregister()
    {
        // nice to have as we modify both client and server, and client saves shit in the memory and doesn't reload prefabs i believe
        PropertyInfo? characterMaxSizeProperty = typeof(ItemPrefab)
            .GetProperty(
                nameof(ItemPrefab.MaxStackSizeCharacterInventory),
                BindingFlags.Instance | BindingFlags.Public
            );
        PropertyInfo? maxSizeProperty = typeof(ItemPrefab)
            .GetProperty(
                nameof(ItemPrefab.MaxStackSize),
                BindingFlags.Instance | BindingFlags.Public
            );

        if (characterMaxSizeProperty == null || maxSizeProperty == null) return;

        MethodInfo? characterMaxSizePropertySetter = characterMaxSizeProperty.GetSetMethod(nonPublic: true);
        MethodInfo? maxSizePropertySetter = maxSizeProperty.GetSetMethod(nonPublic: true); ;

        if (characterMaxSizePropertySetter == null || maxSizePropertySetter == null) return;
        foreach (var entry in RegisteredItems)
        {
            ItemPrefab? prefab = ItemPrefab.Prefabs.FirstOrDefault(item => item.Identifier.Value == entry.Identifier);
            if (prefab == null)
            {
                HF.PrintError($"[ClientUnregister] 32x Stacks compatibility: item prefab '{entry.Identifier}' was not found.");
                continue;
            }

            if (prefab.maxStackSize != entry.maxStackSize)
            {
                maxSizePropertySetter.Invoke(prefab, new object[] { entry.maxStackSize });
            }
            if (prefab.maxStackSizeCharacterInventory != entry.characterMaxStackSize)
            {
                characterMaxSizePropertySetter.Invoke(prefab, new object[] { entry.characterMaxStackSize });
            }
        }
        // just in case
        RegisteredItems.Clear();
        hasRegistered = false;
    }
    private static void OverrideItems(IEnumerable<(string Name, string Identifier, bool followMaxStackSize)> items)
    {
        foreach (var entry in items)
        {
            ItemPrefab? prefab = ItemPrefab.Prefabs.FirstOrDefault(item => item.Identifier.Value == entry.Identifier);

            if (prefab == null)
            {
                HF.PrintError($"32x Stacks compatibility: item prefab '{entry.Identifier}' ({entry.Name}) was not found.");
                continue;
            }
            RegisteredItems.Add((entry.Identifier, prefab.maxStackSizeCharacterInventory, prefab.maxStackSize));
            SetCharacterStackLimit(prefab, entry.followMaxStackSize);
        }
    }
    private static void SetCharacterStackLimit(ItemPrefab prefab, bool followMaxStackSize)
    {
        // since this is pretty prone for breaking, add extensive error checking
        // use reflection to access the private setter for MaxStackSizeCharacterInventory and MaxStackSize
        // please don't break :pray:
        PropertyInfo? characterMaxSizeProperty = typeof(ItemPrefab)
            .GetProperty(
                nameof(ItemPrefab.MaxStackSizeCharacterInventory),
                BindingFlags.Instance | BindingFlags.Public
            );
        PropertyInfo? maxSizeProperty = typeof(ItemPrefab)
            .GetProperty(
                nameof(ItemPrefab.MaxStackSize),
                BindingFlags.Instance | BindingFlags.Public
            );

        if (characterMaxSizeProperty == null || maxSizeProperty == null)
        {
            HF.PrintError($"32x Stacks compatibility: character stack properties were not found for {prefab.Identifier.Value}\n" +
                $"(characterMaxStackSize = {characterMaxSizeProperty?.ToString() ?? "null"})\n" +
                $"(maxStackSize = {maxSizeProperty?.ToString() ?? "null"})\n" +
                $"Please report");
            return;
        }

        MethodInfo? characterMaxSizePropertySetter = characterMaxSizeProperty.GetSetMethod(nonPublic: true);
        MethodInfo? maxSizePropertySetter = maxSizeProperty.GetSetMethod(nonPublic: true); ;

        if (characterMaxSizePropertySetter == null || maxSizePropertySetter == null)
        {
            HF.PrintError($"32x Stacks compatibility: private stack setters were not found for {prefab.Identifier.Value}\n" +
                $"(characterMaxSizePropertySetter = {characterMaxSizePropertySetter?.ToString() ?? "null"})\n" +
                $"(maxSizePropertySetter = {maxSizePropertySetter?.ToString() ?? "null"})\n" +
                $"Please report");
            return;
        }

        object? characterMaxSizePropertyPreviousValue = characterMaxSizeProperty.GetValue(prefab);
        object? maxSizePropertyPreviousValue = maxSizeProperty.GetValue(prefab);
        if (followMaxStackSize)
        {
            characterMaxSizePropertySetter.Invoke(prefab, new object[] { Math.Min(prefab.maxStackSize, 32) });
        }
        else
        {
            maxSizePropertySetter.Invoke(prefab, new object[] { Math.Max(32, (int)maxSizePropertyPreviousValue!) });
            characterMaxSizePropertySetter.Invoke(prefab, new object[] { Math.Max(32, (int)characterMaxSizePropertyPreviousValue!) });
        }

        if (NTConfig.Get("NT_DEBUG_MODE", false))
        {
            object? characterMaxSizePropertyCurrentValue = characterMaxSizeProperty.GetValue(prefab);
            object? maxSizePropertyCurrentValue = maxSizeProperty.GetValue(prefab);
            HF.Print($"Set {prefab.Identifier.Value} character stack limit: {characterMaxSizePropertyPreviousValue} -> {characterMaxSizePropertyCurrentValue}. " +
                $"| max stack limit {maxSizePropertyPreviousValue} -> {maxSizePropertyCurrentValue}");
        }
    }
}

