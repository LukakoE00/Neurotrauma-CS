namespace Neurotrauma;

public static class LootCrates
{
    public static object? OnMedStarterCrateSpawn(object[] args)
    {
        Item? item = args.Length > 2 ? args[2] as Item : null;
        if (item == null) return null;

        LuaCsSetup.Instance.Timer.Wait((object[] _) =>
        {
            if (item.Removed) return;
            if (item.Scale == 0.5f) return;
            item.Scale = 0.5f;

            SpawnToolbox1(item);
            SpawnToolbox2(item);
            // SpawnSurgeryToolbox(item);

            HF.SpawnItemPlusFunction("bloodanalyzer", item.OwnInventory, InvSlotType.Any, Vector2.Zero, null);

            HF.SpawnItemPlusFunction("healthscanner", item.OwnInventory, InvSlotType.Any, Vector2.Zero, p =>
            {
                Item? scanner = p[^1] as Item;
                if (scanner?.OwnInventory == null) return;

                ItemPrefab prefab = ItemPrefab.Find(null, "batterycell".ToIdentifier());
                if (prefab == null) return;

                Entity.Spawner.AddItemToSpawnQueue(prefab, scanner.WorldPosition, null,  null, battery => scanner.OwnInventory.TryPutItem(battery, null));
            }
            );

        }, 35);

        return null;
    }

    public static void SpawnToolbox1(Item item)
    {
        HF.SpawnItemPlusFunction("medtoolbox", item.OwnInventory, InvSlotType.Any, Vector2.Zero, p =>
        {
            var inv = (p[^1] as Item)?.OwnInventory;
            if (inv == null) return;

            HF.SpawnItemPlusFunction("defibrillator", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("autocpr", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("tourniquet", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("tourniquet", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("ringerssolution", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("ringerssolution", inv, InvSlotType.Any, Vector2.Zero, null);
            // HF.SpawnItemPlusFunction("surgicaldrill", inv, InvSlotType.Any, Vector2.Zero, null);
            // HF.SpawnItemPlusFunction("surgerysaw", inv, InvSlotType.Any, Vector2.Zero, null);
        }
        );
    }

    public static void SpawnToolbox2(Item item)
    {
        HF.SpawnItemPlusFunction("medtoolbox", item.OwnInventory, InvSlotType.Any, Vector2.Zero, p =>
        {
            var inv = (p[^1] as Item)?.OwnInventory;
            if (inv == null) return;

            HF.SpawnItemPlusFunction("antibleeding1", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("gypsum", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("opium", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("antibiotics", inv, InvSlotType.Any, Vector2.Zero, null);
            HF.SpawnItemPlusFunction("ointment", inv, InvSlotType.Any, Vector2.Zero, null);
        }
        );
    }

    public static object? OnGiveJobItems(params object[] args)
    {
        Character? character = args.Length > 0 ? args[0] as Character : null;
        if (character == null) return null;

        LuaCsSetup.Instance.Timer.Wait((object[] _) =>
        {
            foreach (Item item in character.Inventory.AllItems)
            {
                if (item?.Prefab?.Identifier.Value != "healthscanner") continue;
                if (item.OwnInventory == null) continue;
                if (item.OwnInventory.GetItemAt(0) != null) continue;

                ItemPrefab prefab = ItemPrefab.Find(null, "batterycell".ToIdentifier());
                if (prefab == null) continue;

                Entity.Spawner.AddItemToSpawnQueue(prefab, character.WorldPosition, null, null, battery => item.OwnInventory.TryPutItem(battery, character));
            }
        }, 1000);

        return null;
    }

    private const string FilledTag = "ntcs_filled";

    private static readonly Dictionary<string, string[]> Fills = new()
    {
        ["aed"] = ["batterycell"],
        ["autocpr"] = ["batterycell"],
        ["bvm"] = ["oxygentank"],
        ["antisepticspray"] = ["antiseptic"],
        ["organtoolbox"] = ["gelipack", "gelipack", "gelipack", "gelipack", "gelipack", "gelipack"],
    };

    private static void FillContainer(Item item, params string[] identifiers)
    {
        if (item.OwnInventory == null) return;

        foreach (var id in identifiers)
        {
            HF.SpawnItemPlusFunction(id, item.OwnInventory, InvSlotType.Any, Vector2.Zero, null);
        }
    }

    public static void FillMedcabinetItems()
    {
        foreach (Item item in Item.ItemList.ToList())
        {
            if (Fills.TryGetValue(item.Prefab.Identifier.Value, out var contents)
                && item.ContainerIdentifier.Value.Contains("medcabinet", StringComparison.OrdinalIgnoreCase)
                && !item.HasTag(FilledTag.ToIdentifier()))
            {
                item.AddTag(FilledTag.ToIdentifier());
                FillContainer(item, contents);
            }
        }
    }
}