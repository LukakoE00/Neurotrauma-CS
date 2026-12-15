using Barotrauma.Networking;
using MoonSharp.Interpreter;
using System.Xml.Linq;
using static Barotrauma.CharacterHealth;
using static System.Math;

namespace Neurotrauma
{
    /// <summary>
    /// A library used by NT and C# Addons.
    /// Provides helpful methods that deal with a multitude of things.
    /// Afflictions, Stats, Utility, Addons, Inventory and more.
    /// </summary>
    public static class HF // The HelperFunctions class
    {
        private static readonly Random Random = new Random();

        // All Extremity LimbTypes
        public static readonly List<LimbType> ArmsLegsToCheck = [LimbType.LeftArm, LimbType.RightArm, LimbType.LeftLeg, LimbType.RightLeg];

        // All Leg LimbTypes
        public static readonly List<LimbType> LegsToCheck = [LimbType.LeftLeg, LimbType.RightLeg];

        // All Arm LimbTypes
        public static readonly List<LimbType> ArmsToCheck = [LimbType.LeftArm, LimbType.RightArm];

        // All Prosthetic Slots
        public static readonly List<InvSlotType> ProstheticSlotTypes = [InvSlotType.LeftHandProsthetic, InvSlotType.RightHandProsthetic, InvSlotType.LeftLegProsthetic, InvSlotType.RightLegProsthetic];

        // All HealthUI Limbs
        public static readonly List<LimbType> LimbsToCheck = [LimbType.LeftArm, LimbType.RightArm, LimbType.LeftLeg, LimbType.RightLeg, LimbType.Torso, LimbType.Head];

        // Temporary Amputation debug print
        private static readonly HashSet<LimbType> AmputatableLimbTypes = new() { LimbType.LeftArm, LimbType.RightArm, LimbType.LeftLeg, LimbType.RightLeg, LimbType.Head};


        // Limb Dictionaries
        public static readonly Dictionary<LimbType, string> StringLimbsToCheck = new Dictionary<LimbType, string>()
        {
            { LimbType.LeftArm, "LeftArm" },
            { LimbType.RightArm, "RightArm" },
            { LimbType.LeftLeg, "LeftLeg" },
            { LimbType.RightLeg, "RightLeg" },
            { LimbType.Torso, "Torso" },
            { LimbType.Head, "Head" }
        };

        public static readonly Dictionary<LimbType, string> ShortHandLimbsToCheck = new Dictionary<LimbType, string>()
        {
            { LimbType.LeftArm, "la" },
            { LimbType.RightArm, "ra" },
            { LimbType.LeftLeg, "ll" },
            { LimbType.RightLeg, "rl" },
            { LimbType.Torso, "t" },
            { LimbType.Head, "h" }
        };

        public static readonly Dictionary<LimbType, double> DefaultLimbAffStrengths = new Dictionary<LimbType, double>()
        {
            { LimbType.Head, 0 },
            { LimbType.Torso, 0 },
            { LimbType.LeftArm, 0 },
            { LimbType.RightArm, 0 },
            { LimbType.LeftLeg, 0 },
            { LimbType.RightLeg, 0 }
        };

        public static readonly Dictionary<LimbType, int> DefaultLimbSymUpdateTime = new Dictionary<LimbType, int>()
        {
            { LimbType.Head, 0 },
            { LimbType.Torso, 0 },
            { LimbType.LeftArm, 0 },
            { LimbType.RightArm, 0 },
            { LimbType.LeftLeg, 0 },
            { LimbType.RightLeg, 0 }
        };

        // Determine the Prosthetic Inventory Slot from the respective LimbType
        public static InvSlotType LimbToProstheticSlot(LimbType limb) => limb switch
        {
            LimbType.LeftLeg => InvSlotType.LeftLegProsthetic,
            LimbType.RightLeg => InvSlotType.RightLegProsthetic,
            LimbType.LeftArm => InvSlotType.LeftHandProsthetic,
            LimbType.RightArm => InvSlotType.RightHandProsthetic,
            _ => InvSlotType.None
        };

        // Determine the LimbType from the respective Prosthetic Inventory Slot
        public static LimbType ProstheticSlotToLimb(InvSlotType slot) => slot switch
        {
            InvSlotType.LeftLegProsthetic => LimbType.LeftLeg,
            InvSlotType.RightLegProsthetic => LimbType.RightLeg,
            InvSlotType.LeftHandProsthetic => LimbType.LeftHand,
            InvSlotType.RightHandProsthetic => LimbType.RightHand,
            _ => LimbType.None
        };

        /// <summary>
        /// Returns the limb of a character given the LimbType.
        /// </summary>
        /// <param name="Character">Character to check.</param>
        /// <param name="GivenLimbType">LimbType to check.</param>
        /// <returns>The given limb on a character, else null.</returns>
        public static Limb GetCharacterLimb(Character Character, LimbType GivenLimbType)
        {
            return Character.AnimController.GetLimb(GivenLimbType);
        }

        /// <summary>
        /// Converts a limbtype into it's more common type. I.E LeftHand becomes LeftArm and RightFoot becomes RightArm. So on so forth.
        /// </summary>
        /// <param name="GivenLimbType">LimbType to check.</param>
        /// <returns>One of the Left/Right, Arm/Leg or Head/Torso Limbs.</returns>
        public static LimbType NormalizeLimbType(LimbType GivenLimbType) // Our beloved one and only normalize limb type.
        {
            if (LimbsToCheck.Contains(GivenLimbType)) { return GivenLimbType; }

            if (GivenLimbType == LimbType.LeftHand || GivenLimbType == LimbType.LeftForearm)
            {
                return LimbType.LeftArm;
            }

            if (GivenLimbType == LimbType.RightHand || GivenLimbType == LimbType.RightForearm)
            {
                return LimbType.RightArm;
            }

            if (GivenLimbType == LimbType.LeftFoot || GivenLimbType == LimbType.LeftThigh)
            {
                return LimbType.LeftLeg;
            }

            if (GivenLimbType == LimbType.RightFoot || GivenLimbType == LimbType.RightThigh)
            {
                return LimbType.RightLeg;
            }

            if (GivenLimbType == LimbType.Waist)
            {
                return LimbType.Torso;
            }

            return GivenLimbType;
        }

        /// <summary>
        /// Shorthand method for lua's wait function
        /// </summary>
        /// <param name="method"></param>
        /// <param name="msDelay"></param>
        public static void Wait(Action method, int msDelay)
        {
            LuaCsSetup.Instance.Timer.Wait((params object[] _) => {
                method.Invoke();
            }, msDelay);
        }

        /// <summary>
        /// Converts our limbtype into a string.
        /// </summary>
        /// <param name="GivenLimbType">LimbType to check.</param>
        /// <returns>A LimbType as a string, else null.</returns>
        public static string ?LimbToString(LimbType GivenLimbType)
        {
            LimbType NormalizedLimb = NormalizeLimbType(GivenLimbType);
            StringLimbsToCheck.TryGetValue(NormalizedLimb, out string ?Value);
            return Value;
        }

        /// <summary>
        /// Validates if a string Identifier is valid for a search.
        /// </summary>
        /// <param name="Identifier">Any identifier that needs to be checked.</param>
        /// <returns>True if the Identifier is valid, else False.</returns>
        public static bool IsValidIdentifier(string Identifier)
        {
            return !(Identifier == null || Identifier == "");
        }

        /// <summary>
        /// Converts our affliction ID into an affliction with our limb prefix.
        /// </summary>
        /// <param name="GivenLimbType">LimbType to convert to a prefix.</param>
        /// <param name="Identifier">Affliction Identifier to append to a limb prefix.</param>
        /// <returns>A concatenated string composed of the limb and the affliction identifier, else null.</returns>
        public static string ?CreateLimbAfflictionID(LimbType GivenLimbType, string Identifier)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);

            if (!ShortHandLimbsToCheck.TryGetValue(GivenLimbType, out string ?Value))
            {
                return null;
            }

            return $"{Value}_{Identifier}";
        }

        /// <summary>
        /// Checks our limb to see if it's an extremity.
        /// </summary>
        /// <param name="GivenLimbType">LimbType to check.</param>
        /// <returns>True if it is an extremity, else False.</returns>
        public static bool LimbIsExtremity(LimbType GivenLimbType)
        {
            return GivenLimbType != LimbType.Torso && GivenLimbType != LimbType.Head;
        }

        /// <summary>
        /// Locks an Arm by force-occupying that inventory slot.
        /// </summary>
        /// <param name="Character">The character whose arm to lock.</param>
        /// <param name="ArmToLock">The arm to lock, either "LeftArm" or "RightArm".</param>
        public static void ForceArmLock(Character Character, string ArmToLock)
        {
            // In Multiplayer, only run on the host.
#if CLIENT
                if (GameMain.IsMultiplayer)
                {
                    return;
                }
#endif

            // Safety check!
            if (ArmToLock != "LeftArm" && ArmToLock != "RightArm")
            {
                return;
            }

            // If the Entity Spawner isn't initialized yet, skip a game tick and try again!
            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) => { ForceArmLock(Character, ArmToLock); }, 35);
                return;
            }

            // Determine which Arm should be locked, then set the Inventory Slot accordingly.
            bool IsLeft = ArmToLock == "LeftArm";
            int HandIndex = IsLeft ? 5 : 6;
            InvSlotType Slot = IsLeft ? InvSlotType.LeftHand : InvSlotType.RightHand;

            // Drop the previously held item.
            Item PrevItem = Character.Inventory.GetItemAt(HandIndex);

            if (PrevItem != null)
            {
                PrevItem.Drop(Character, true);
            }

            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                ItemPrefab ArmLock = ItemPrefab.Find(null, "armlock".ToIdentifier());

                Entity.Spawner.AddItemToSpawnQueue(ArmLock, Character.WorldPosition, null, null, (Item spawnedItem) =>
                {
                    if (Character.Inventory != null)
                    {
                        Character.Inventory.TryPutItem(spawnedItem, null, [Slot]);
                    }
                });
            }, 35);

            return;
        }

        /// <summary>
        /// Returns the damage resistance to an affliction for a Character.
        /// </summary>
        /// <param name="Character">Character to check for resistances.</param>
        /// <param name="Identifier">Affliction Identifier whose resistance we want checked.</param>
        /// <param name="GivenLimbType">LimbType to check in case of limb-specific resistances.</param>
        /// <returns></returns>
        public static float GetResistance(Character Character, string Identifier, LimbType GivenLimbType = LimbType.Torso) // Only returns health Resistance
        {
            AfflictionPrefab Prefab = AfflictionPrefab.Prefabs[Identifier];
            return Character.CharacterHealth.GetResistance(Prefab, GivenLimbType);
        }

        /// <summary>
        /// Returns the damage resistance to an affliction present on an Item.
        /// </summary>
        /// <param name="Item">The item to check for resistances.</param>
        /// <param name="ResistanceID">The identifier of the Resistance we're checking for.</param>
        /// <returns>Actual damage multiplier for a type of resistance, else 1.</returns>
        public static float GetItemAfflictionResistance(Barotrauma.Item Item, string ResistanceID) // I thought this was a useful helper function. Credit to Antinous for the original method.
        {
            IEnumerable<ContentXElement> ItemElements = Item.Prefab.ConfigElement.Elements();
            foreach (ContentXElement ItemElement in ItemElements) // Iterate through our elements to find "Wearable"
            {
                if (ItemElement.Name == "Wearable")
                {
                    foreach (XElement Element in ItemElement.Elements())
                    {
                        if (Element.Name == "damagemodifier")
                        {
                            string Afflictions = Element.GetAttributeString("afflictiontypes", "").ToLower();
                            if (Afflictions.Contains(ResistanceID))
                            {
                                return (float)Convert.ToDouble(Element.GetAttributeString("damagemultiplier", "1"));
                            }
                        }
                    }
                }
            }
            return 1; // Womp Womp
        }

        /// <summary>
        /// Returns the depth of an item in the world; not to be confused with Sprite Depth.
        /// </summary>
        /// <param name="Item">Item to check.</param>
        /// <returns>Y-coordinate value of the given item</returns>
        public static float FindDepth(Barotrauma.Item Item)
        {
            return Level.Loaded.GetRealWorldDepth(Item.WorldPosition.Y);
        }

        /// <summary>
        /// Checks a character's inventory for a Barotrauma Item in a specific slot returns it.
        /// <para>If you want the Item Identifier, use GetCharacterInventorySlotIdentifier instead.</para>
        /// <para>Premade functions exist for Outer-, Head- and Innerwear; GetItemIn(LeftHand/RightHand/OuterWear/InnerWear/HeadWear/HeadSet) respectively.</para>
        /// </summary>
        /// <param name="Character">Character whose inventory to check.</param>
        /// <param name="Slot">Inventory slot index number.</param>
        /// <returns>The Item if present, else null.</returns>
        public static Barotrauma.Item GetCharacterInventorySlot(Character Character, int Slot)
        {
            return Character.Inventory.GetItemAt(Slot);
        }

        /// <summary>
        /// Checks the Right Hand inventory slot of a character for an item.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The item if present, else null.</returns>
        public static Barotrauma.Item GetItemInRightHand(Character Character)
        {
            return GetCharacterInventorySlot(Character, 6);
        }

        /// <summary>
        /// Checks the Left Hand inventory slot of a character for an item.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The item if present, else null.</returns>
        public static Barotrauma.Item GetItemInLeftHand(Character Character)
        {
            return GetCharacterInventorySlot(Character, 5);
        }

        /// <summary>
        /// Checks the Outerwear inventory slot of a character for an item.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The item if present, else null.</returns>
        public static Barotrauma.Item GetItemInOuterWear(Character Character)
        {
            return GetCharacterInventorySlot(Character, 4);
        }

        /// <summary>
        /// Checks the InnerWear inventory slot of a character for an item.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The item if present, else null.</returns>
        public static Barotrauma.Item GetItemInInnerWear(Character Character)
        {
            return GetCharacterInventorySlot(Character, 3);
        }

        /// <summary>
        /// Checks the HeadWear inventory slot of a character for an item.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The item if present, else null.</returns>
        public static Barotrauma.Item GetItemInHeadWear(Character Character)
        {
            return GetCharacterInventorySlot(Character, 2);
        }

        /// <summary>
        /// Checks the HeadSet inventory slot of a character for an item.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The item if present, else null.</returns>
        public static Barotrauma.Item GetItemInHeadSet(Character Character)
        {
            return GetCharacterInventorySlot(Character, 1);
        }

        /// <summary>
        /// Checks a character's inventory for a Barotrauma Item in a specific slot and returns the Identifier.
        /// <para>If you want the item itself, use GetCharacterInventorySlot instead.</para>
        /// <para>Premade functions exist for Outer-, Head- and Innerwear; Get(Outer/Head/Inner)WearIdentifier respectively.</para>
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="Slot">Inventory slot index number.</param>
        /// <returns>Item Identifier, else 'null' as a string.</returns>
        public static string GetCharacterInventorySlotIdentifier(Character Character, int Slot)
        {
            Barotrauma.Item Item = GetCharacterInventorySlot(Character, Slot);
            if (Item == null)
            {
                return "null";
            }

            return Item.Prefab.Identifier.Value;
        }

        /// <summary>
        /// Checks the OuterWear inventory slot of a character for an item and pulls its identifier.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The Item's Identifier if present, else 'null' as a string.</returns>
        public static string GetOuterWearIdentifier(Character Character)
        {
            return GetCharacterInventorySlotIdentifier(Character, 4);
        }

        /// <summary>
        /// Checks the InnerWear inventory slot of a character for an item and pulls its identifier.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The Item's Identifier if present, else 'null' as a string.</returns>
        public static string GetInnerWearIdentifier(Character Character)
        {
            return GetCharacterInventorySlotIdentifier(Character, 3);
        }

        /// <summary>
        /// Checks the HeadWear inventory slot of a character for an item and pulls its identifier.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>The Item's Identifier if present, else 'null' as a string.</returns>
        public static string GetHeadWearIdentifier(Character Character)
        {
            return GetCharacterInventorySlotIdentifier(Character, 2);
        }

        /// <summary>
        /// Prints a message in the chatbox for a client.
        /// </summary>
        /// <param name="Client">The client to whom the message should be sent.</param>
        /// <param name="Message">The actual message to send.</param>
        /// <param name="Color">Color that the message should be.</param>
        public static void DMClient(Client ?Client, string Message, Color? Color)
        {
            var chatMessage = ChatMessage.Create("", Message, ChatMessageType.Server, null);
            if (Color.HasValue) chatMessage.Color = Color.Value;

#if SERVER
            if (Client == null) return;

            LuaGame.SendDirectChatMessage(chatMessage, Client);

#else
            if (GameMain.IsMultiplayer)
            {
                GameMain.Client?.AddChatMessage(chatMessage);
            }
            else if (GameMain.GameSession?.CrewManager != null)
            {
                GameMain.GameSession.CrewManager.AddSinglePlayerChatMessage("", chatMessage.Text, ChatMessageType.Server, Character.Controlled);
            }
#endif
        }

        /// <summary>
        /// // Pulls a ConfigData entry that holds an RGB value, and turns it into a color.
        /// </summary>
        /// <param name="ConfigKey">Identifier corresponding to a config entry, specifically one with comma-seperated RGB values.</param>
        /// <returns>RGB color value.</returns>
        public static Color GetColorFromConfigEntry(string ConfigEntry)
        {
            List<string> rgbList = NTConfig.Get(ConfigEntry, []);
            if (rgbList == null || rgbList.Count == 0) return new Color(127, 255, 255);

            var rgbString = rgbList[0];
            var rgb = rgbString.Split(',');

            if (rgb.Length < 3)
            {
                return new Color(127, 255, 255);
            }

            return new Color(byte.Parse(rgb[0]), byte.Parse(rgb[1]), byte.Parse(rgb[2])
            );
        }

        /// <summary>
        /// Returns the Length / Magnitude of a Vector2.
        /// </summary>
        /// <param name="Vector">Vector whose length needs to be known.</param>
        /// <returns>Length / Magnitude value, else null.</returns>
        public static double Magnitude(Vector2 Vector)
        {
            return (double)Vector.Length();
        }

        /// <summary>
        /// Returns an unrounded, random number within a specific range.
        /// </summary>
        /// <param name="Min">Minimum value</param>
        /// <param name="Max">Maximum value</param>
        /// <returns>Float within the given range.</returns>
		public static float RandomRange(float Min, float Max)
        {
            return Min + (float)Random.NextDouble() * (Max - Min);
        }

        /// <summary>
        /// Determines whether or not a 'chance' check passed.
        /// </summary>
        /// <param name="Chance">Numerical value to denote chance; i.e. 0.5 = 50%.</param>
        /// <returns>True if the chance check passed; else False.</returns>
		public static bool Chance(float Chance)
        {
            return Random.NextDouble() < Chance;
        }

        /// <summary>
        /// Converts a boolean into the Out parameter if true, else 0.
        /// </summary>
        /// <param name="Value"></param>
        /// <param name="Out"></param>
        /// <returns></returns>
		public static float BoolToNum(bool Value, float Out = 1)
        {
            if (Value)
            {
                return Out;
            }

            return 0;
        }

        /// <summary>
        /// Checks if the game is currently paused. Multiplayer instances can never be paused.
        /// </summary>
        /// <returns>True if the game is paused, else False.</returns>
        public static bool GameIsPaused()
        {
#if SERVER
            return false;
#else
            return GameMain.Instance.Paused;
#endif
        }

        /// <summary>
        /// Checkes to see if a level is running.
        /// </summary>
        /// <returns>True if in a level, else false.</returns>
        public static bool InGame()
        {
#if SERVER
            if (GameMain.Server == null) return false;
            return GameMain.Server.GameStarted;
#elif SHARED
            return LuaGame.RoundStarted;
#endif
            if (GameMain.GameSession == null) return false;
            return GameMain.GameSession.IsRunning;
        }

        /// <summary>
        /// Checks to see if a game is Multiplayer.
        /// </summary>
        /// <returns>True if Multiplayer, else False.</returns>
        public static bool GameIsMultiplayer()
        {
            return GameMain.IsMultiplayer;
        }

        /// <summary>
        /// Checks to see if a game is Singleplayer.
        /// </summary>
        /// <returns>True if Singleplayer, else False.</returns>
        public static bool GameIsSingleplayer()
        {
            return GameMain.IsSingleplayer;
        }

        public static bool IsMain()
        {
#if SERVER
            return true;
#else
            if (GameIsSingleplayer())
            {
                return true;
            }
            else
            {
                return false;
            }
#endif
        }

        // Thank god, worse mode of all time
        public static bool InSubEditor()
        {
#if SERVER
            return false;
#endif
#if CLIENT
            return SubEditorScreen.IsSubEditor();
#endif
        }

        /// <summary>
        /// Gives an item to a character at a specific condition.
        /// </summary>
        /// <param name="Character">The character who will recieve the item.</param>
        /// <param name="ItemIdentifier">The identifier for the item to give.</param>
        /// <param name="Condition">The condition at which the item should be given.</param>
        public static void GiveItem(Character Character, string ItemIdentifier, float Condition = 100)
        {
            // HostSide Only
#if CLIENT
                if (HF.GameIsMultiplayer()) return;
#endif

            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    GiveItem(Character, ItemIdentifier, Condition);
                }, 35);

                return;
            }

            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                ItemPrefab prefab = ItemPrefab.Find(null, ItemIdentifier.ToIdentifier());
                Entity.Spawner.AddItemToSpawnQueue(prefab, Character.WorldPosition, null, null, item =>
                {
                    item.Condition = Condition;
                    Character.Inventory.TryPutItem(item, null, [InvSlotType.Any]);
                });
            }, 35);

            return;
        }

        /// <summary>
        /// Spawns an item that runs a function on spawn-in.
        /// </summary>
        /// <param name="ItemIdentifier">The identifier for the item to spawn.</param>
        /// <param name="Inventory">The inventory in which to spawn the item.</param>
        /// <param name="Slot">The slot in which to put the item.</param>
        /// <param name="Position">The position in the world where to spawn the item.</param>
        /// <param name="Function">The function to run when the item is spawned.</param>
        /// <param name="Parameters">The parameters for the function used by the item.</param>
        public static void SpawnItemPlusFunction(string ItemIdentifier, Inventory? Inventory, InvSlotType Slot, Vector2 Position, LuaCsAction? Function, params object[] Parameters)
        {
#if CLIENT
                if (HF.GameIsMultiplayer()) return;
#endif

            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    SpawnItemPlusFunction(ItemIdentifier, Inventory, Slot, Position, Function, Parameters);
                }, 35);

                return;
            }

            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                ItemPrefab prefab = ItemPrefab.Find(null, ItemIdentifier.ToIdentifier());

                Entity.Spawner.AddItemToSpawnQueue(prefab, Position, null, null, item =>
                {
                    if (Inventory != null)
                    {
                        Inventory.TryPutItem(item, null, [Slot], true, true);
                    }

                    // Not so sure on this part tbh - Lukako
                    object[] args = Parameters
                        .Concat(new object[] { item })
                        .ToArray();
                    Function?.Invoke(args);
                });

            }, 35);
        }

        /// <summary>
        /// Gives an item to a specified character, and takes a function to run on spawn.
        /// </summary>
        /// <param name="ItemIdentifier">The identifier for the item to give.</param>
        /// <param name="Character">The character to which the item should be given.</param>
        /// <param name="Function">The function to run when the item is spawned.</param>
        /// <param name="Parameters">The parameters for the function used by the item.</param>
        public static void GiveItemPlusFunction(string ItemIdentifier, Character Character, LuaCsAction Function, params object[] Parameters)
        {
#if CLIENT
                if (HF.GameIsMultiplayer()) return;
#endif

            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    GiveItemPlusFunction(ItemIdentifier, Character, Function, Parameters);
                }, 35);

                return;
            }

            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                ItemPrefab prefab = ItemPrefab.Find(null, ItemIdentifier.ToIdentifier());

                Entity.Spawner.AddItemToSpawnQueue(prefab, Character.WorldPosition, null, null, item =>
                {
                    if (Character?.Inventory != null)
                    {
                        Character.Inventory.TryPutItem(item, null, [InvSlotType.Any]);
                    }

                    object[] args = Parameters
                        .Concat(new object[] { item })
                        .ToArray();

                    Function?.Invoke(args);
                });

            }, 35);
        }

        /// <summary>
        /// Spawns an item at a given position.
        /// </summary>
        /// <param name="ItemIdentifier">The identifier for the item to spawn.</param>
        /// <param name="Position">The position in the world where the item will be spawned.</param>
        public static void SpawnItemAt(string ItemIdentifier, Vector2 Position)
        {
#if CLIENT
                if (HF.GameIsMultiplayer()) return;
#endif

            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    SpawnItemAt(ItemIdentifier, Position);
                }, 35);

                return;
            }

            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                ItemPrefab prefab = ItemPrefab.Find(null, ItemIdentifier.ToIdentifier());

                Entity.Spawner.AddItemToSpawnQueue(prefab, Position, null, null, null);
            }, 35);
        }

        /// <summary>
        /// Removes an item from the session.
        /// </summary>
        /// <param name="Item">A specific Item to be removed.</param>
        public static void RemoveItem(Item ?Item)
        {
#if CLIENT
                if (HF.GameIsMultiplayer()) return;
#endif

            if (Item == null || Item.Removed) return;

            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    RemoveItem(Item);
                }, 35);

                return;
            }

            Entity.Spawner.AddEntityToRemoveQueue(Item);
        }

        /// <summary>
        /// Checks an item to see if it has a specified tag.
        /// </summary>
        /// <param name="Item">The item to check for a tag.</param>
        /// <param name="Tag">The tag that gets checked for.</param>
        /// <returns></returns>
        public static bool ItemHasTag(Item Item, string Tag)
        {
            return Item != null && Item.HasTag(Tag.ToIdentifier());
        }

        /// <summary>
        /// Moves an item into a specified container.
        /// </summary>
        /// <param name="Container">The container in which the item shall be put.</param>
        /// <param name="Identifier">The identifier of the item that should be put into the container.</param>
        /// <param name="Index">The inventory slot index into which the item gets put.</param>
        public static void PutItemInContainer(Item Container, string Identifier, int Index = 0)
        {
#if CLIENT
                if (HF.GameIsMultiplayer()) return;
#endif

            if (Entity.Spawner == null)
            {
                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    PutItemInContainer(Container, Identifier, Index);
                }, 35);

                return;
            }

            Inventory ?inv = Container?.OwnInventory;
            if (inv == null) return;

            Item prevItem = inv.GetItemAt(Index);
            if (prevItem != null)
            {
                inv.RemoveItem(prevItem);
                prevItem.Drop(null, true, true);
            }

            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                ItemPrefab prefab = ItemPrefab.Find(null, Identifier.ToIdentifier());

                Entity.Spawner.AddItemToSpawnQueue(prefab, Container!.WorldPosition, null, null,
                    item =>
                    {
                        inv.TryPutItem(item, null, new InvSlotType[] { (InvSlotType)Index }, true, true);
                    });

            }, 35);
        }

        /// <summary>
        /// Removes a character from the session.
        /// </summary>
        /// <param name="Character">The character that gets removed.</param>
        public static void RemoveCharacter(Character Character)
        {
#if SHARED
#if CLIENT
            if (LuaGame.IsMultiplayer())
            {
                return;
            }
#endif
            if (Character == null || Character.Removed) {return;}    

            if (Entity.Spawner == null)
            {
                LuaCsTimer.Wait((params object[] _) => { RemoveCharacter(Character); }, 35); // Thanks Evil and Misinformation Factory
                return;
            }
            
            Entity.Spawner.AddEntityToRemoveQueue(Character)
#endif
        }

        /// <summary>
        /// Converts our cause of death to a string.
        /// </summary>
        /// <param name="COD">The Cause-Of-Death.</param>
        /// <returns>A string containing the cause-of-death</returns>
        public static string CauseOfDeathToString(CauseOfDeath COD) // COD Zombies?????
        {
            string Res;

            if (COD.Affliction != null && COD.Affliction.CauseOfDeathDescription != null)
            {
                Res = Convert.ToString(COD.Affliction.CauseOfDeathDescription) ?? "";
            }
            else
            {
                Res = Convert.ToString(COD.Type) ?? "";
            }
            return Res ?? "";
        }

        /// <summary>
        /// Explodes a person into itty bitty pieces.
        /// </summary>
        /// <param name="GivenEntity">Entity to explode.</param>
        /// <param name="Range">Range of the explosion.</param>
        /// <param name="Force">Force of the explosion; used for knockback.</param>
        /// <param name="Damage">Amount of damage the explosion does to characters.</param>
        /// <param name="StructureDamage">Amount of damage the explosion does to structures.</param>
        /// <param name="ItemDamage">Amount of damage the explosion does to items.</param>
        /// <param name="EmpStrength">Strength of the EMP caused by the explosion.</param>
        /// <param name="BallastFloraStrength">Amount of damage the explosion does to Ballast Flora</param>
        public static void Explode(Entity GivenEntity, float Range = 0, float Force = 0, float Damage = 0, float StructureDamage = 0, float ItemDamage = 0, float EmpStrength = 0, float BallastFloraStrength = 0)
        {
            LuaGame.Explode(GivenEntity.WorldPosition, Range, Force, Damage, StructureDamage, ItemDamage, EmpStrength, BallastFloraStrength);
        }

        /// <summary>
        /// Converts an Identifier type into a String.
        /// </summary>
        /// <param name="Identifier">The identifier that should be turned into a string.</param>
        /// <returns></returns>
        public static string GetText(Identifier Identifier)
        {
            LocalizedString Text = TextManager.Get(Identifier);
            return Convert.ToString(Text) ?? "";
        }

        public static string GetText(string ID, LanguageIdentifier Language) => GetText(ID.ToIdentifier(), Language);

        /// <summary>
        /// Gets the text of an Identifier in a specific language, falling back to English, then to the identifier itself.
        /// </summary>
        /// <param name="Identifier">The text identifier.</param>
        /// <param name="Language">The language to get the text in.</param>
        /// <returns></returns>
        public static string GetText(Identifier ID, LanguageIdentifier Language)
        {
            // We check for both the given language and english in case it isn't translated
            LanguageIdentifier[] langs = [Language, TextManager.DefaultLanguage];

            foreach (var lang in langs)
            {
                foreach (var textPack in TextManager.TextPacks[lang])
                {
                    // in case the given language is non existent
                    if (textPack == null) continue;

                    if (textPack.Texts.TryGetValue(ID, out var texts))
                    {
                        return texts[0].String;
                    }

                }
            }
            

            return ID.Value;
        }

        /// <summary>
        /// Returns a count of alive characters that have a certain type of job.
        /// </summary>
        /// <param name="JobIdentifier">The identifier of the job that will get its members tallied.</param>
        /// <returns></returns>
        public static int JobMemberCount(string JobIdentifier)
        {
            int Res = 0;
            foreach (Character Character in Character.CharacterList)
            {
                if (Character.IsHuman && (!Character.IsDead) && Character.Info.Job != null)
                {
                    if (Character.Info.Job.Prefab.Identifier.Value == JobIdentifier) { Res++; }
                }
            }
            return Res;
        }

        /// <summary>
        /// Sends a message to a client that pops into the GUI.
        /// </summary>
        /// <param name="Header"></param>
        /// <param name="Msg"></param>
        /// <param name="CharacterClient"></param>
        public static void SendTextBox(string Header, string Msg, Client CharacterClient)
        {
#if SERVER
            LuaGame.SendDirectChatMessage(Header, Msg, null!, ChatMessageType.MessageBox, CharacterClient);
#elif CLIENT
            new GUIMessageBox(Header, Msg);
#endif
        }

        /// <summary>
        /// Shorthand for LuaCsLogger; prints a message into the console. Prefixed by [Neurotrauma C#].
        /// </summary>
        /// <param name="Message">The message to print.</param>
        public static void Print(string Message)
        {
            LuaCsLogger.Log("[Neurotrauma C#] " + Message);
        }

        /// <summary>
        /// Shorthand for LuaCsLogger; prints a red message into the console. Prefixed by [Neurotrauma C#].
        /// </summary>
        /// <param name="Message">The message to print.</param>
        public static void PrintError(string Message)
        {
            LuaCsLogger.Log("[Neurotrauma C#] " + Message, Color.Red);
        }

        /// <summary>
        /// Shorthand for LuaCsLogger; prints an orange message into the console. Prefixed by [Neurotrauma C#].
        /// </summary>
        /// <param name="Message">The message to print.</param>
        public static void PrintWarning(string Message)
        {
            LuaCsLogger.Log("[Neurotrauma C#] " + Message, Color.Orange);
        }

        /// <summary>
        /// Shorthand for LuaCsLogger; prints a blue message into the console. Prefixed by [Neurotrauma C#].
        /// </summary>
        /// <param name="Message">The message to print.</param>
        public static void PrintUtility(string Message)
        {
            LuaCsLogger.Log("[Neurotrauma C#] " + Message, Color.SkyBlue);
        }

        /// <summary>
        /// Gets the skill level of a character for a certain skill-type.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="SkillType">The skill type to check.</param>
        /// <returns>The skill level if present, else 0.</returns>
        public static float GetSkillLevel(Character Character, Identifier SkillType)
        {
            return Character.GetSkillLevel(SkillType);
        }

        /// <summary>
        /// Gets the default skill level of a character for a certain skill-type.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="SkillType">The skill type to check.</param>
        /// <returns>The skill level's default value.</returns>
        public static float GetBaseSkillLevel(Character Character, Identifier SkillType)
        {
            return Character.Info.Job.GetSkillLevel(SkillType);
        }

        /// <summary>
        /// Runs a chance function to see if a skillcheck is passed.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="SkillType">The skill type to check.</param>
        /// <param name="RequiredAmount">The required amount of skill to guarantee a passed skillcheck.</param>
        /// <returns>True if the skill-check was passed, else False.</returns>
        public static bool GetSkillRequirementMet(Character Character, Identifier SkillType, float RequiredAmount)
        {
            float SkillLevel = GetSkillLevel(Character, SkillType);

            if (NTConfig.Get("NT_vanillaSkillCheck", false))
            {
                return Chance(Math.Clamp((100 - (RequiredAmount - SkillLevel)) / 100, 0, 1));
            }

            return Chance(Math.Clamp(SkillLevel / RequiredAmount, 0, 1));
        }

        public static float GetSkillLevel(Character Character, string SkillType)
        {
            return GetSkillLevel(Character, SkillType.ToIdentifier());
        }

        public static float GetBaseSkillLevel(Character Character, string SkillType)
        {
            return GetBaseSkillLevel(Character, SkillType.ToIdentifier());
        }

        public static bool GetSkillRequirementMet(Character Character, string SkillType, float RequiredAmount)
        {
            return GetSkillRequirementMet(Character, SkillType.ToIdentifier(), RequiredAmount);
        }

        public static void GiveSkill(Character Character, string SkillType, float Amount)
        {
            GiveSkill(Character, SkillType.ToIdentifier(), Amount);
        }

        public static void GiveSkillScaled(Character Character, string SkillType, float Amount)
        {
            GiveSkillScaled(Character, SkillType.ToIdentifier(), Amount);
        }

        public static string GetText(string Identifier)
        {
            return GetText(Identifier.ToIdentifier());
        }

        // For performances reason the check is cached in NTInfo to avoid looping all the time
        /// <summary>
        /// Check to see if Surgery Plus is enabled.
        /// </summary>
        /// <returns>True if it is, else False.</returns>
        public static bool IsNTSPEnabled()
        {
            return NTInfo.NTSPEnabled;
        }

        /// <summary>
        /// Checks a characters Surgery Skill if NTSP is present; otherwise it checks their Medical Skill.
        /// </summary>
        /// <param name="Character"></param>
        /// <returns>Surgery / Medical skill as a float.</returns>
        public static float GetSurgerySkill(Character Character)
        {
            if (IsNTSPEnabled() && NTConfig.Get("NTCS_SurgeryPlus_enableSurgerySkill", false))
            {
                return Math.Max(5f, Math.Max(GetSkillLevel(Character, "surgery".ToIdentifier()), GetSkillLevel(Character, "medical".ToIdentifier()) / 4));
            }

            return GetSkillLevel(Character, "medical".ToIdentifier());
        }

        /// <summary>
        /// Runs a chance function to see if a skillcheck is passed.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="RequiredAmount">The required amount of skill to guarantee a passed skillcheck.</param>
        /// <returns>True if the skill-check was passed, else False.</returns>
        public static bool GetSurgerySkillRequirementMet(Character Character, float RequiredAmount)
        {
            float SkillLevel = GetSurgerySkill(Character);

            if (NTConfig.Get("NT_vanillaSkillCheck", false))
            {
                return Chance(Math.Clamp((100 - (RequiredAmount - SkillLevel)) / 100, 0, 1));
            }
                
            return Chance(Math.Clamp(SkillLevel / RequiredAmount, 0, 1));
        }

        /// <summary>
        /// Increases a specific Skill's level by a given amount.
        /// </summary>
        /// <param name="Character">The character to give the skill.</param>
        /// <param name="SkillType">The skill type to increase.</param>
        /// <param name="Amount">The amount of skill the character should gain.</param>
        public static void GiveSkill(Character Character, Identifier SkillType, float Amount)
        {
            Character.Info.IncreaseSkillLevel(SkillType, Amount);
        }

        /// <summary>
        /// Increases a character's Surgery Skill by a given amount.
        /// </summary>
        /// <param name="Character">The character to give the skill.</param>
        /// <param name="Amount">The amount of skill the character should gain.</param>
        public static void GiveSurgerySkill(Character Character, float Amount)
        {
            if (IsNTSPEnabled() && NTConfig.Get("NTCS_SurgeryPlus_enableSurgerySkill", true))
            {
                Character.Info.IncreaseSkillLevel("surgery".ToIdentifier(), Amount);
            }
            else
            {
                Character.Info.IncreaseSkillLevel("medical".ToIdentifier(), Amount/4);
            }
        }

        /// <summary>
        /// Increases a specific Skill's level by a given amount, adjusted proportionally to the amount of skill they already have - the higher the skill already is the less experience they get..
        /// </summary>
        /// <param name="Character">The character to give the skill.</param>
        /// <param name="SkillType">The skill type to increase.</param>
        /// <param name="Amount">The amount of skill the character should gain.</param>
        public static void GiveSkillScaled(Character Character, Identifier SkillType, float Amount)
        {
            GiveSkill(Character, SkillType, (float)(Amount * 0.001 / Math.Max(GetSkillLevel(Character, SkillType), 1)));
        }

        /// <summary>
        /// Checks to see if a specific Flag is present on a character.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="FlagType">The flag to check for.</param>
        /// <returns>True if the flag is present, else False.</returns>
        public static bool HasAbilityFlag(Character Character, AbilityFlags FlagType)
        {
            return Character.HasAbilityFlag(FlagType);
        }

        /// <summary>
        /// The current velocity of a character.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <returns>A Vector2 corresponding to the Linear Velocity of the character.</returns>
        public static Vector2 GetVelocity(Character Character)
        {
            if (Character == null || Character.AnimController == null || Character.AnimController.MainLimb == null || Character.AnimController.MainLimb.body == null) 
            { 
                return new Vector2(0, 0); 
            }

            return Character.AnimController.MainLimb.body.LinearVelocity;
        }

        /// <summary>
        /// Checks to see if a character has a specific talent.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="Talent">The identifier of the talent to check for.</param>
        /// <returns>True if the talent is present, else False.</returns>
        public static bool HasTalent(Character Character, string Talent)
        {
            return Character.HasTalent(Talent.ToIdentifier());
        }

        /// <summary>
        /// Gives the distance between two characters.
        /// </summary>
        /// <param name="Character1">The first of the two characters.</param>
        /// <param name="Character2">The second of the two characters.</param>
        /// <returns>The distance between the two characters as a float.</returns>
        public static float CharacterDistance(Character Character1, Character Character2)
        {
            Vector2 Pos1 = Character1.WorldPosition;
            Vector2 Pos2 = Character2.WorldPosition;
            return Vector2.Distance(Pos1, Pos2);
        }

        /// <summary>
        /// Uppercases the first character of a string.
        /// </summary>
        /// <param name="Input">The string to amend.</param>
        /// <returns>The amended string.</returns>
        public static string FirstCharToUpper(string Input)
        {
            string UpperFirst = Input[0].ToString().ToUpper();
            string LowerLast = Input[1..];
            return UpperFirst + LowerLast;
        }

        /// <summary>
        /// Checks to see if at least one Addon is enabled.
        /// </summary>
        /// <returns>True if one or more addons are enabled, else False.</returns>
        public static bool UsingAddons()
        {
            return UsingLuaAddons() || UsingCSAddons();
        }

        /// <summary>
        /// Checks to see if a Lua addon is enabled.
        /// </summary>
        /// <returns>True if one or more Lua addons are enabled, else False.</returns>
        public static bool UsingLuaAddons()
        {
            return NTInfo.LuaRegisteredAddons.Count > 0;
        }

        /// <summary>
        /// Checks to see if a specific Lua addon is enabled.
        /// </summary>
        /// <param name="ModName">The mod name to check for.</param>
        /// <returns>True if the addon in question is enabled, else False.</returns>
        public static bool UsingLuaAddon(string ModName)
        {
            return NTInfo.LuaRegisteredAddons.ContainsKey(ModName);
        }

        /// <summary>
        /// Checks to see if a C# addon is enabled.
        /// </summary>
        /// <returns>True if one or more C# addons are enabled, else False.</returns>
        public static bool UsingCSAddons()
        {
            return NTInfo.RegisteredAddons.Count > 0;
        }

        /// <summary>
        /// Checks to see if a specific C# addon is enabled.
        /// </summary>
        /// <param name="ModName">The mod name to check for.</param>
        /// <returns>True if the addon in question is enabled, else False.</returns>
        public static bool UsingCSAddon(string ModName)
        {
            return NTInfo.RegisteredAddons.ContainsKey(ModName);
        }

        /// <summary>
        /// Clamps NTCS AffData between the Min and Max Strength set in the relevant Affliction.
        /// </summary>
        /// <param name="Value">Given Value to clamp.</param>
        /// <param name="Aff">The affliction that determines the values to clamp to.</param>
        /// <returns>A double with the clamped value.</returns>
        public static double AffClamp(double Value, NTAfflictions.NTAfflictionPrefab Aff)
        {
            return Math.Clamp(Value, Aff.MinStrength, Aff.MaxStrength);
        }

        /// <summary>
        /// Checks to see if a value somehow overflowed into infinity.
        /// </summary>
        /// <param name="Value">The value to check.</param>
        /// <returns>True if it is NaN/Infinity, else False.</returns>
        public static bool IsNaNOrInfinity(double Value)
        {
            return Double.IsNaN(Value) || Double.IsInfinity(Value);
        }

        /// <summary>
        /// Converts a NaN/Infinity into 0.
        /// </summary>
        /// <param name="Value">The value to convert.</param>
        /// <returns>0 or the original value.</returns>
        public static double NormalizeDouble(double Value)
        {
            if (IsNaNOrInfinity(Value))
            {
                return 0;
            }

            return Value;
        }

        /// <summary>
        /// Converts a NaN/Infinity into 0.
        /// </summary>
        /// <param name="Value">The value to convert.</param>
        /// <returns>0 or the original value.</returns>
        public static float NormalizeFloat(float Value)
        {
            if (IsNaNOrInfinity((double)Value))
            {
                return 0;
            }

            return Value;
        }

        /// <summary>
        /// Checks to see if a character is valid.
        /// </summary>
        /// <param name="character"></param>
        /// <returns>True if valid, else false.</returns>
        public static bool IsCharacterValid(Character character)
        {
            return (character != null && character.CharacterHealth != null && character.IdFreed == false);
        }

        // ---------------------------------------- Affliction Related Helper Functions -------------------------------------------------- \\
        /// <summary>
        /// Checks a character for a specific affliction.
        /// </summary>
        /// <param name="Character">The character to check.</param>
        /// <param name="Identifier">The affliction identifier to look for.</param>
        /// <param name="MinAmount">The Minimum Amount of strength this affliction should have to return true.</param>
        /// <returns>True if the Affliction is present, else False.</returns>
        public static bool HasAffliction(Character Character, string Identifier = "", float MinAmount = 0)
        {
            if (Identifier == "" || Character.CharacterHealth == null) 
            { 
                return false; 
            }

            // Is the affliction null?
            Affliction Aff = GetAffliction(Character, Identifier);
            if (Aff == null) 
            { 
                return false; 
            } 

            float AffStrength = Aff.Strength;
            if (AffStrength >= MinAmount)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Checks a character for a specific affliction.
        /// </summary>
        /// <param name="Target">The character to check.</param>
        /// <param name="Identifier">The affliction identifier to look for.</param>
        /// <param name="GivenLimbType">The limb to check.</param>
        /// <param name="MinAmount">The Minimum Amount of strength this affliction should have to return true.</param>
        /// <returns>True if the Affliction is present, else False.</returns>
        public static bool HasAfflictionLimb(Character Target, string AfflictionID, LimbType GivenLimbType = LimbType.Torso, float MinAmount = 0)
        {
            if (string.IsNullOrEmpty(AfflictionID) || Target?.CharacterHealth == null) return false;

            if (LimbIsAmputated(Target, GivenLimbType))
            {
                switch (GivenLimbType)
                {

                    case LimbType.LeftLeg:
                    case LimbType.LeftThigh:
                    case LimbType.LeftFoot:
                        GivenLimbType = LimbType.LeftThigh;
                        break;
                    case LimbType.RightLeg:
                    case LimbType.RightThigh:
                    case LimbType.RightFoot:
                        GivenLimbType = LimbType.RightThigh;
                        break;
                }
            }

            Limb? limb = Target.AnimController.GetLimb(GivenLimbType);
            if (limb == null) return false;

            //if (NTHumanUpdate.UpdatingHuman && NTConfig.Get("NT_CacheAfflictionsDuringHumanUpdate",true)) // If in a human update, just fetch the cached the affliction!
            //{
            //    return NTHumanUpdate.HasCachedAffliction(Target, limb.type, AfflictionID);
            //}

            Affliction aff = Target.CharacterHealth.GetAffliction(AfflictionID.ToIdentifier(), limb);
            return aff != null && aff.Strength >= MinAmount;
        }

        private static readonly List<List<LimbType>> LocalLimbsToCheck = [[LimbType.LeftArm, LimbType.LeftForearm, LimbType.LeftHand],[LimbType.RightArm, LimbType.RightForearm, LimbType.RightHand],
                                                        [LimbType.LeftLeg, LimbType.LeftThigh, LimbType.LeftFoot],[LimbType.RightLeg, LimbType.RightThigh, LimbType.RightFoot]];

        /// <summary>
        /// Checks to see if an Extremity has an affliction.
        /// </summary>
        /// <param name="Target">The character to check.</param>
        /// <param name="AfflictionID">The affliction identifier to look for.</param>
        /// <param name="GivenLimbType">The limb to check.</param>
        /// <param name="MinAmount">The Minimum Amount of strength this affliction should have to return true.</param>
        /// <returns>True if the Affliction is present, else False.</returns>
        public static bool HasAfflictionExtremity(Character Target, string AfflictionID, LimbType GivenLimbType = LimbType.Torso, double MinAmount = 0.5)
        {
            Affliction? Aff = null;

            foreach (List<LimbType> SubList in LocalLimbsToCheck)
            {
                if (HF.NormalizeLimbType(GivenLimbType) == SubList[0])
                {
                    Aff = GetAfflictionLimb(Target,AfflictionID, SubList[0]);
                    if (Aff == null)
                    {
                        Aff = GetAfflictionLimb(Target, AfflictionID, SubList[1]);
                    }
                    if (Aff == null)
                    {
                        Aff = GetAfflictionLimb(Target, AfflictionID, SubList[2]);
                    }
                    break; // We can end the for loop, we found what we were looking for.
                }
            }

            bool Res = false;
            if (Aff != null)
            {
                Res = Aff.Strength >= MinAmount;
            }

            return Res;
        }

        /// <summary>
        /// Fetches an Affliction from a character.
        /// </summary>
        /// <param name="Target">The character to check.</param>
        /// <param name="AfflictionID">The Affliction Identifier to fetch.</param>
        /// <returns>Returns a Barotrauma Affliction if present.</returns>
        public static Affliction GetAffliction(Character Target, String AfflictionID = "")
        {
            return Target.CharacterHealth.GetAffliction(AfflictionID); // No error handling on this one, gonna need someone smarter to do that.
        }

        /// <summary>
        /// Fetches a limb-specific Affliction from a character.
        /// </summary>
        /// <param name="Target">The character to check.</param>
        /// <param name="AfflictionID">The Affliction Identifier to fetch.</param>
        /// <param name="GivenLimbType">Limb to grab the affliction from.</param>
        /// <returns>Returns a Barotrauma Affliction if present.</returns>
        public static Affliction ?GetAfflictionLimb(Character Target, String AfflictionID, LimbType GivenLimbType = LimbType.Torso)
        {

            if (Target == null || Target.CharacterHealth == null || Target.IdFreed) return null;

            if (LimbIsAmputated(Target, GivenLimbType))
            {
                switch (GivenLimbType)
                {

                    case LimbType.LeftLeg:
                    case LimbType.LeftThigh:
                    case LimbType.LeftFoot:
                        GivenLimbType = LimbType.LeftThigh;
                        break;
                    case LimbType.RightLeg:
                    case LimbType.RightThigh:
                    case LimbType.RightFoot:
                        GivenLimbType = LimbType.RightThigh;
                        break;
                }
            }

            Limb? RealLimb = Target.AnimController.GetLimb(GivenLimbType, excludeSevered: false);
            if (RealLimb == null) return null;

            return Target.CharacterHealth.GetAffliction(AfflictionID.ToIdentifier(), RealLimb);
        }

        /// <summary>
        /// Fetches the strength of an affliction.
        /// </summary>
        /// <param name="Target">The character to check.</param>
        /// <param name="AfflictionID">The Affliction Identifier to check.</param>
        /// <param name="DefaultValue">Fallback value.</param>
        /// <returns>Actual strength of the given affliction if present, else the defaultvalue.</returns>
        public static float GetAfflictionStrength(Character Target, string AfflictionID = "", float DefaultValue = 0)
        {
            Affliction aff = GetAffliction(Target, AfflictionID);

            if (aff == null)
            {
                return DefaultValue;
            }

            return NormalizeFloat(aff.Strength);
        }

        /// <summary>
        /// Fetches the strength of an affliction on a given limb.
        /// </summary>
        /// <param name="Target">The character to check.</param>
        /// <param name="GivenLimbType">The limb to check.</param>
        /// <param name="AfflictionID">The Affliction Identifier to check.</param>
        /// <param name="DefaultValue">Fallback value.</param>
        /// <returns>Actual strength of the given affliction if present, else the defaultvalue.</returns>
        public static float GetAfflictionStrengthLimb(Character Target, LimbType GivenLimbType = LimbType.Torso, string AfflictionID = "", float DefaultValue = 0)
        {
            Affliction? aff = GetAfflictionLimb(Target, AfflictionID, GivenLimbType);

            if (aff == null)
            {
                return DefaultValue;
            }

            return NormalizeFloat(aff.Strength);
        }

        /// <summary>
        /// Sets the visual symptom on a character.
        /// </summary>
        /// <param name="Target">The character to add the affliction to.</param>
        /// <param name="AfflictionID">The affliction's identifier.</param>
        /// <param name="Strength">The strength of the affliction.</param>
        /// <param name="Aggressor">Possible aggressor that caused the affliction.</param>
        public static void SetVisualSymptom(Character Target, string VisualSymptomID, float Strength)
        {
            if (!NTConfig.Get("NT_visualSymptoms", true))
            {
                return;
            }

            SetAffliction(Target, VisualSymptomID, Strength, null);
        }

        public static void SetVisualSymptom(NTHuman Target, string VisualSymptomID, float Strength)
        {
            if (!NTConfig.Get("NT_visualSymptoms", true))
            {
                return;
            }

            SetAffliction(Target.Human, VisualSymptomID, Strength, null);
        }

        /// <summary>
        /// Adds an affliction to a character with a given strength; adds on top of existing strength.
        /// </summary>
        /// <param name="Target">The character to add the affliction to.</param>
        /// <param name="AfflictionID">The affliction's identifier.</param>
        /// <param name="Strength">The strength of the affliction.</param>
        /// <param name="Aggressor">Possible aggressor that caused the affliction.</param>
        public static void AddAffliction(Character Target, string AfflictionID, float Strength, Character ?Aggressor = null)
        {
            float prev = GetAfflictionStrength(Target, AfflictionID, 0f);
            SetAffliction(Target, AfflictionID, prev + Strength, Aggressor == null ? Target : Aggressor);
        }

        /// <summary>
        /// Sets an affliction on a character with a given strength; replacing existing strength.
        /// </summary>
        /// <param name="Target">The character to add the affliction to.</param>
        /// <param name="AfflictionID">The affliction's identifier.</param>
        /// <param name="Strength">The strength of the affliction.</param>
        /// <param name="Aggressor">Possible aggressor that caused the affliction.</param>
        /// <param name="PreviousStrength">Previous strength if hardcoded.</param>
        public static void SetAffliction(Character Target, string AfflictionID, float Strength, Character ?Aggressor = null, float PreviousStrength = 0)
        {         
            SetAfflictionLimb(Target, AfflictionID, LimbType.Torso, NormalizeFloat(Strength), Aggressor == null ? Target : Aggressor, PreviousStrength);
        }

        /// <summary>
        /// Sets a limb-specific affliction on a character with a given strength; replacing existing strength.
        /// </summary>
        /// <param name="Target">The character to add the affliction to.</param>
        /// <param name="AfflictionID">The affliction's identifier.</param>
        /// <param name="GivenLimbType"></param>
        /// <param name="Strength">The strength of the affliction.</param>
        /// <param name="Aggressor">Possible aggressor that caused the affliction.</param>
        /// <param name="PreviousStrength">Previous strength if hardcoded.</param>
        public static void SetAfflictionLimb(Character Target, string AfflictionID, LimbType GivenLimbType, float Strength, Character ?Aggressor = null, float PreviousStrength = 0)
        {
            if (LimbIsAmputated(Target, GivenLimbType))
            {
                switch (GivenLimbType)
                {

                    case LimbType.LeftLeg:
                    case LimbType.LeftThigh:
                    case LimbType.LeftFoot:
                        GivenLimbType = LimbType.LeftThigh;
                        break;
                    case LimbType.RightLeg:
                    case LimbType.RightThigh:
                    case LimbType.RightFoot:
                        GivenLimbType = LimbType.RightThigh;
                        break;
                }
            }

            Limb? RealLimb = Target.AnimController.GetLimb(GivenLimbType, excludeSevered: false);
            if (RealLimb == null) return;

            // This Error was in the original but not ported for some reason?
            if ((!AfflictionPrefab.Prefabs.TryGet(AfflictionID, out AfflictionPrefab? Prefab)) || Prefab == null || Target == null || Target.CharacterHealth == null)
            {
                HF.PrintError(string.Format(
                    "Can't apply affliction to character limb\ncharacter = {0}, limbtype = {1}, affliction = {2}, strength = {3}",
                    Target != null ? Target.Name : "nil",
                    GivenLimbType.ToString(),
                    Prefab != null ? $"{Prefab.Name} ({Prefab.Identifier})" : AfflictionID ?? "nil",
                    Strength.ToString("F3")
                ));
                return;
            }

            float Resistance = Target.CharacterHealth.GetResistance(Prefab, GivenLimbType);
            if (Resistance >= 1)
            {
                return;
            }

            // Flip the resistances effects so we get the right values accounting for them
            float ScaledStrength = Strength * Target.CharacterHealth.MaxVitality / 100 / (1 - Resistance);
            Affliction Affliction = Prefab.Instantiate(HF.NormalizeFloat(ScaledStrength), Aggressor);
            bool RecalculateVitality = NTC.AfflictionsAffectingVitality.Contains(AfflictionID);

            Target.CharacterHealth.ApplyAffliction(
                RealLimb,
                Affliction,
                false,
                false,
                (!NTHumanUpdate.UpdatingHuman) && NTConfig.Get("NT_SkipVitalityCalculations",true) // DO NOT, calculate vitality if it's a human update.
            );
        }

        /// <summary>
        /// Adds a limb-specific affliction to a character with a given strength; adds on top of existing strength.
        /// </summary>
        /// <param name="Target">The character to add the affliction to.</param>
        /// <param name="AfflictionID">The affliction's identifier.</param>
        /// <param name="GivenLimbType">Limb to add the affliction to.</param>
        /// <param name="Strength">The strength of the affliction.</param>
        /// <param name="Aggressor">Possible aggressor that caused the affliction.</param>
        public static void AddAfflictionLimb(Character Target, string AfflictionID, LimbType GivenLimbType, float Strength, Character ?Aggressor = null)
        {

            if (LimbIsAmputated(Target, GivenLimbType))
            {
                switch (GivenLimbType)
                {

                    case LimbType.LeftLeg:
                    case LimbType.LeftThigh:
                    case LimbType.LeftFoot:
                        GivenLimbType = LimbType.LeftThigh;
                        break;
                    case LimbType.RightLeg:
                    case LimbType.RightThigh:
                    case LimbType.RightFoot:
                        GivenLimbType = LimbType.RightThigh;
                        break;
                }
            }

            Limb? RealLimb = Target.AnimController.GetLimb(GivenLimbType, excludeSevered: false);
            if (RealLimb == null) return;

            if (Aggressor == null)
            {
                Aggressor = Target;
            }

            if (Strength < 0)
            {
                Target.CharacterHealth.ReduceAfflictionOnLimb(
                    RealLimb,
                    AfflictionID.ToIdentifier(),
                    HF.NormalizeFloat(-Strength),
                    null,
                    Aggressor);

                return;
            }

            if ((!AfflictionPrefab.Prefabs.TryGet(AfflictionID, out AfflictionPrefab? Prefab)) || Prefab == null || Target == null || Target.CharacterHealth == null)
            {
                return;
            }

            float Resistance = Target.CharacterHealth.GetResistance(Prefab, GivenLimbType);

            if (Resistance >= 1)
            {
                return;
            }

            float ScaledStrength = Strength * Target.CharacterHealth.MaxVitality / 100 / (1 - Resistance);
            Affliction Affliction = Prefab.Instantiate(ScaledStrength, Aggressor);
            bool RecalculateVitality = NTC.AfflictionsAffectingVitality.Contains(AfflictionID);

            // No need to manually calculate strength, just stack it - Lukako
            Target.CharacterHealth.ApplyAffliction(
                RealLimb,
                Affliction,
                true,
                false,
                RecalculateVitality
            );
        }

        /// <summary>
        /// Adds an affliction to a character, considering type resistance.
        /// </summary>
        /// <param name="Target">The character to add the affliction to.</param>
        /// <param name="AfflictionID">The affliction's identifier.</param>
        /// <param name="Strength">The amount of strength that should be added.</param>
        /// <param name="Aggressor">Possible aggressor that caused the affliction.</param>
        public static void AddAfflictionResisted(Character Target, string AfflictionID, float Strength, Character ?Aggressor = null)
        {
            if (Aggressor == null)
            {
                Aggressor = Target;
            }

            float PrevStrength = GetAfflictionStrength(Target, AfflictionID);
            Strength *= 1 - GetResistance(Target, AfflictionID);

            SetAffliction(Target, AfflictionID, Strength + PrevStrength, Aggressor, PrevStrength);
        }

        // Needed for some slow-acting Consumables. - Lukako
        /// <summary>
        /// Applies a given Affliction over a given Duration.
        /// </summary>
        /// <param name="Target">Character to apply the affliction to.</param>
        /// <param name="AfflictionID">Identifier of the affliction to apply.</param>
        /// <param name="TotalAmount">Total combined strength of applications.</param>
        /// <param name="Duration">Amount of time in seconds over which the application happens.</param>
        /// <param name="Aggressor">Character that's considered the one applying the affliction.</param>
        public static void ApplyAfflictionOverTime(Character Target, string AfflictionID, float TotalAmount, float Duration, Character ?Aggressor = null)
        {
            if (Aggressor == null)
            {
                Aggressor = Target;
            }

            int Applications = (int)Duration;
            if (Applications <= 0 || Target == null)
            {
                return;
            }

            float AfflictionAmountPerApplication = TotalAmount / Applications;

            void ApplyAfflictionAgain(int RemainingApplications)
            {
                if (RemainingApplications <= 0 || Target == null || Target.Removed)
                {
                    return;
                }

                HF.AddAffliction(Target, AfflictionID, AfflictionAmountPerApplication, Aggressor);

                LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
                {
                    ApplyAfflictionAgain(RemainingApplications - 1);
                }, 1000);
            }

            // Start the loop
            ApplyAfflictionAgain(Applications);
        }

        /// <summary>
        /// Applies a limb-specific affliction only when the clamped strength differs from the clamped previous strength.
        /// </summary>
        /// <param name="Character">The character to apply the affliction to.</param>
        /// <param name="LimbType">The limb type to apply the affliction to.</param>
        /// <param name="Identifier">The affliction's identifier.</param>
        /// <param name="Strength">The new strength of the affliction.</param>
        /// <param name="PreviousStrength">The previous strength of the affliction.</param>
        /// <param name="MinStrength">The minimum allowed strength.</param>
        /// <param name="MaxStrength">The maximum allowed strength.</param>
        public static void ApplyAfflictionChangeLimb(
            Character Character,
            LimbType LimbType,
            string Identifier,
            float Strength,
            float PreviousStrength,
            float MinStrength,
            float MaxStrength)
        {
            Strength = HF.Clamp(Strength, MinStrength, MaxStrength);
            PreviousStrength = HF.Clamp(PreviousStrength, MinStrength, MaxStrength);

            if (PreviousStrength != Strength)
            {
                SetAfflictionLimb(
                    Character,
                    Identifier,
                    LimbType,
                    Strength
                );
            }
        }


        // ---------------------------------------- Specific Affliction Helper Functions -------------------------------------------------- \\

        /// <summary>
        /// Dislocates a limb on a character.
        /// </summary>
        /// <param name="Character">Character whose limb will get dislocated.</param>
        /// <param name="GivenLimbType">Limb to dislocate.</param>
        /// <param name="Strength">Dislocation strength. Negative values will reduce it.</param>
        public static void DislocateLimb(Character Character, LimbType GivenLimbType, float Strength = 1)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);
            AddAfflictionLimb(Character, "dislocation", GivenLimbType, Strength, Character);
        }

        /// <summary>
        /// Fractures a limb on a character.
        /// </summary>
        /// <param name="Character">Character whose limb will get fractured.</param>
        /// <param name="GivenLimbType">Limb to fracture.</param>
        /// <param name="Strength">Fracture strength. Negative values will reduce it.</param>
        public static void BreakLimb(Character Character, LimbType GivenLimbType, float Strength = 1)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);

            if (GivenLimbType == LimbType.Head)
            {
                AddAfflictionLimb(Character, "fracturedskull", GivenLimbType, Strength, Character);
            } 
            else if (GivenLimbType == LimbType.Torso) 
            {
                AddAfflictionLimb(Character, "fracturedribs", GivenLimbType, Strength, Character);
            } 
            else
            {
                AddAfflictionLimb(Character, "fracturedextremity", GivenLimbType, Strength, Character);

                if (Strength > 0 && NTConfig.Get("NT_fracturesRemoveCasts", true))
                {
                    SetAfflictionLimb(Character, "plastercast", GivenLimbType, 0);
                }
            }
        }

        /// <summary>
        /// Cuts an artery of a character.
        /// </summary>
        /// <param name="Character">Character to cut an artery of.</param>
        /// <param name="GivenLimbType">Limb to cut the artery of.</param>
        /// <param name="Strength">Arterial Cut strength. Negative values will reduce it.</param>
        public static void ArteryCutLimb(Character Character, LimbType GivenLimbType, float Strength = 1)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);
            if (GivenLimbType == LimbType.Torso)
            {
                AddAffliction(Character, "aorticrupture", Strength);
            }
            else
            {
                AddAfflictionLimb(Character, "arterialcut", GivenLimbType, Strength, Character);
            }
        }

        /// <summary>
        /// Checks to see if a limb is dislocated.
        /// </summary>
        /// <param name="Character">Character to check.</param>
        /// <param name="GivenLimbType">Limb to check.</param>
        /// <param name="IsArm">Manual toggle for arm-locking functionality.</param>
        /// <returns>True if the limb is dislocated, else False. Additionally, returns a MinAmount of 100 if IsArm is True; else MinAmount is 0.</returns>
        public static bool LimbIsDislocated(Character Character, LimbType GivenLimbType, bool IsArm = false)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);

            if (IsArm) 
            { 
                return HasAfflictionLimb(Character, "dislocation", GivenLimbType, 100); 
            }

            return HasAfflictionLimb(Character, "dislocation", GivenLimbType);
        }

        /// <summary>
        /// Checks to see if a limb is fractured.
        /// </summary>
        /// <param name="Character">Character to check.</param>
        /// <param name="GivenLimbType">Limb to check.</param>
        /// <param name="IsArm">Manual toggle for arm-locking functionality.</param>
        /// <returns>True if the limb is fractured, else False. Additionally, returns a MinAmount of 100 if IsArm is True; else MinAmount is 0.</returns>
        public static bool LimbIsBroken(Character Character, LimbType GivenLimbType, bool IsArm = false)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);
            if (IsArm) 
            { 
                return HasAfflictionLimb(Character, "fracturedextremity", GivenLimbType, 100); 
            }

            return HasAfflictionLimb(Character, "fracturedextremity", GivenLimbType, 0);
        }

        /// <summary>
        /// Checks to see if a limb has an arterial cut.
        /// </summary>
        /// <param name="Character">Character to check.</param>
        /// <param name="GivenLimbType">Limb to check.</param>
        /// <returns>True if the limb has an arterial cut, else False.</returns>
        public static bool LimbIsArterialCut(Character Character, LimbType GivenLimbType)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);

            return HasAfflictionLimb(Character, "arterialcut", GivenLimbType);
        }

        /// <summary>
        /// Checks if Surgery can be performed on a character.
        /// </summary>
        /// <param name="Character">The character that gets checked for Surgery Viability.</param>
        /// <returns>'True' if Surgery can be performed; otherwise 'False'.</returns>
        public static bool CanPerformSurgeryOn(Character Character)
        {
            return HasAffliction(Character, "analgesia", 1) || HasAffliction(Character, "unconsciousness", (float).1);
        }

        /// <summary>
        /// Grants a character temporary immunity to traumatic shock when they are created if they have a surgery incision.
        /// </summary>
        /// <param name="character">The character to grant temporary traumatic shock immunity.</param>
        public static void GiveTraumaticShockImmunity(params object[] args)
        {
            var character = args[0] as Character;
            
            LuaCsSetup.Instance.Timer.Wait((params object[] _) =>
            {
                if (character == null || character.Removed) return;

                if (HasAffliction(character, "surgeryincision"))
                {
                    SetAffliction(character, "tshocktimeout", 300f);
                }
            }, 5000);
        }


        /// <summary>
        /// Handles fibrillation.
        /// </summary>
        /// <param name="Character">Character to undergo fibrillation.</param>
        /// <param name="Amount">Amount of fibrillation to experience.</param>
        public static void Fibrillate(Character Character, float Amount)
        {
            float Tachycardia = GetAfflictionStrength(Character, "increasedheartrate");
            float Fibrillation = GetAfflictionStrength(Character, "fibrillation");
            float CardiacArrest = GetAfflictionStrength(Character, "cardiacarrest");

            // Already in cardiac arrest? Don't do anything.
            if (CardiacArrest > 0) 
            { 
                return; 
            }

            float PreviousAmount = Tachycardia / 5;
            if (Fibrillation > 0) 
            { 
                PreviousAmount = 20 + Fibrillation; 
            }

            float NewAmount = PreviousAmount + Amount;

            //0 - 20: 0 - 100 % tachycardia
            // 20 - 120: 0 - 100 % fibrillation
            // > 120: cardiac arrest

            if (NewAmount < 20)
            {
                Tachycardia = NewAmount * 5;
                Fibrillation = 0;
            }
            else
            {
                if (NewAmount < 120)
                {
                    Tachycardia = 0;
                    Fibrillation = NewAmount - 20;
                }
                else
                {
                    Tachycardia = 0;
                    Fibrillation = 0;
                    SetAffliction(Character, "cardiacarrest", 10, Character, CardiacArrest);
                }
            }

            SetAffliction(Character, "increasedheartrate", Tachycardia, Character, 0);
            SetAffliction(Character, "fibrillation", Fibrillation, Character, 0);
        }

        /// <summary>
        /// Should the limb of this character be locked?
        /// </summary>
        /// <param name="C">The character to check.</param>
        /// <param name="Limb">The limb to check.</param>
        /// <param name="Key">The stat relevant for this limb.</param>
        /// <returns>True if it should, else False.</returns>
        public static bool LimbLockedInitial(NTHuman C, LimbType Limb, string Key)
        {
            bool IsArm = Limb == LimbType.LeftArm || Limb == LimbType.RightArm;

            return (
                C.HasSymptom(Key)
                || (IsArm && LimbIsAmputated(C.Human, Limb))

                || (GetAfflictionStrengthLimb(C.Human, Limb, "bandaged") <= 0
                    && GetAfflictionStrengthLimb(C.Human, Limb, "bandageddirty") <= 0
                    && GetAfflictionStrength(C.Human, "afadrenaline") <= 0
                    && LimbIsDislocated(C.Human, Limb))

                || (GetAfflictionStrengthLimb(C.Human, Limb, "plastercast") <= 0
                    && GetAfflictionStrength(C.Human, "afadrenaline") <= 0
                    && LimbIsBroken(C.Human, Limb))
            );
        }

        /// <summary>
        /// Calculates organ damage / regeneration for non-kidney organs.
        /// </summary>
        /// <param name="C">The character whose organs are changed.</param>
        /// <param name="DamageValue">Current organ damage amount.</param>
        /// <param name="NoMaxStrength">Should the maximum amount of damage be uncapped?</param>
        /// <returns>Amended damage value as a double.</returns>
        public static float OrganDamageCalc(NTHuman C, float DamageValue, float deltaTime,bool NoMaxStrength = false)
        {
            if (DamageValue >= 99 && !(NoMaxStrength))
            {
                return 100;
            }

            return DamageValue - 0.01f 
                * C.GetFloatStat("healingrate") 
                * C.GetFloatStat("specificOrganDamageHealMultiplier") 
                * deltaTime;
        }

        /// <summary>
        /// Calculates organ damage / regeneration for kidneys.
        /// </summary>
        /// <param name="C">The character whose organs are changed.</param>
        /// <param name="DamageValue">Current organ damage amount.</param>
        /// <returns>Amended damage value as a double.</returns>
        public static float KidneyDamageCalc(NTHuman C, float DamageValue, float deltaTime)
        {
            if (DamageValue >= 99)
            {
                return 100;
            }

            if (DamageValue >= 50)
            {
                if (DamageValue <= 51)
                { 
                    return DamageValue; 
                }

                return DamageValue - 0.01f * C.GetFloatStat("healingrate") * C.GetFloatStat("specificOrganDamageHealMultiplier") * deltaTime;
            }
            return DamageValue - 0.02f * C.GetFloatStat("healingrate") * C.GetFloatStat("specificOrganDamageHealMultiplier") * deltaTime;
        }

        // ---------------------------------------- Client Related Helper Functions -------------------------------------------------- \\

        /// <summary>
        /// Determines whether an enabled Workshop package matches the specified package identifier.
        /// </summary>
        /// <param name="DesiredPackageIdentifier">The identifier of the Workshop package to find.</param>
        /// <returns><see langword="true"/> when an enabled Workshop package has the specified identifier; otherwise, <see
        /// langword="false"/>.</returns>
        public static bool IsWorkshopPackageEnabledByID(string DesiredPackageIdentifier)
        {
            //rewrote this a bit, so you can just pass an ID without needing to loop through every package manually from where you are calling
            var packages = ContentPackageManager.EnabledPackages.All;
            foreach (var package in packages)
            {
                if (package.UgcId.TryUnwrap(out var ugcId) && ugcId.ToString() == DesiredPackageIdentifier)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Converts a character to a client.
        /// </summary>
        /// <param name="Character">The character to convert.</param>
        /// <returns>Client object if valid, else null.</returns>
        public static Client ?CharacterToClient(Character Character)
        {
#if SERVER
            foreach (Client client in GameMain.Server.ConnectedClients)
            {
                if (client.Character == Character)
                {
                    return client;
                }
            }
#endif

            return null;
        }

        /// <summary>
        /// Converts a username to a client.
        /// </summary>
        /// <param name="Name">The username to convert.</param>
        /// <returns>Client object if valid, else null.</returns>
        public static Client ?ClientFromName(string Name)
        {
#if SERVER
            foreach (Client client in GameMain.Server.ConnectedClients)
            {
                if (client.Name == Name)
                {
                    return client;
                }
            }
#endif

            return null;
        }

        public static Character ?CharacterFromName(string Name)
        {
            foreach (Character character in Character.CharacterList)
            {
                if (character.Name == Name)
                {
                    return character;
                }
            }

            return null;
        }

        public static NTHuman ?NTHumanFromName(string Name)
        {
            Character ?character = CharacterFromName(Name);
            if (character == null)
            {
                return null;
            }
            return NTHuman.NTHumans[character];
        }

        /// <summary>
        /// Determines which items should be dynamically removed and which should not.
        /// </summary>
        /// <returns>A list of items to use.</returns>
        public static Dictionary<string, bool> DynamicUnavailableItems()
        {
            Dictionary<string, bool> blockedItems = new Dictionary<string, bool>();

            // Hardmode Aortic Rupture; enable/disable stent + balloon
            if (!NTConfig.Get("NT_HardmodeAorticRupture", false))
            {
                blockedItems["medstent"] = true;
                blockedItems["endovascballoon"] = true;
            }

            // Sodium Nitroprusside
            if (!NTConfig.Get("NT_DoNitroprusside", false))
            {
                blockedItems["pressuremeds"] = true;
            }

            // Organ scalpels
            if (!NTConfig.Get("NT_DoOrganScalpels", false))
            {
                blockedItems["organscalpel_liver"] = true;
                blockedItems["organscalpel_kidneys"] = true;
                blockedItems["organscalpel_heart"] = true;
                blockedItems["organscalpel_lungs"] = true;
                blockedItems["organscalpel_brain"] = true;
                blockedItems["surgerytoolboxsetscalpel"] = true;
            }

            return blockedItems;
        }

        /// <summary>
        /// Adds a lua hook to the event service.
        /// </summary>
        /// <param name="EventName"></param>
        /// <param name="Identifier"></param>
        /// <param name="Callback"></param>
        public static void AddLuaHook(string eventName, string hookName, Func<object[], object?> callback)
        {
            LuaCsSetup.Instance.Hook.Add(eventName, hookName, new LuaCsFunc(args => callback(args)!));
        }

        // ---------------------------------------- Lua Helper Functions -------------------------------------------------- \\

        // larp
        public static float Lerp(float A, float B, float T)
        {
            return float.Lerp(A, B, T);
        }

        public static float Clamp(float Value, float Minimum, float Maximum)
        {
            return Math.Clamp(Value, Minimum, Maximum);
        }

        public static float Round(float Value, int NumberOfDecimalPlaces = 0)
        {
            return MathF.Round(Value, NumberOfDecimalPlaces);
        }

        public static bool StartsWith(string String, string Start)
        {
            return String.StartsWith(Start);
        }

        public static string[] SplitString(string StringToSplit, string Separator)
        {
            return StringToSplit.Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries);
        }

        public static string ReplaceString(string StringToReplace, string ValueToReplace, string ValueToReplaceWith)
        {
            return StringToReplace.Replace(ValueToReplace, ValueToReplaceWith);
        }

        public static float Distance(Vector2 Pos1, Vector2 Pos2)
        {
            return Vector2.Distance(Pos1, Pos2);
        }

        public static bool TableContains(Table Table, DynValue Value)
        {
            if (Table == null) return false;

            string ?Target = Value.ToObject()?.ToString();

            foreach (var Pair in Table.Pairs)
            {
                if (Pair.Value.ToObject()?.ToString() == Target)
                {
                    return true; 
                }
            }

            return false;
        }

        /// <summary>
        /// Registers a new command in the debug console.
        /// </summary>
        public static void AddCommand(string CommandName, string Help, Action<string[]> OnExecute, Func<string[][]>? GetValidArgs = null, bool IsCheat = false)
        {
            DebugConsole.commands.Add(new DebugConsole.Command(
                CommandName, 
                Help,
                OnExecute,
                GetValidArgs,
                IsCheat
                ));
        }

        /// <summary>
        /// Registers a new command in the debug console.
        /// </summary>
        public static void AddCommand(string CommandName, string Help, LuaCsAction OnExecute, LuaCsAction? GetValidArgs = null, bool IsCheat = false)
        {
            //Func<string[][]> NewValidateArgs = () => { return ;  };

            //DebugConsole.commands.Add(new DebugConsole.Command(
                //CommandName,
                //Help,
                //(string[] args) => { OnExecute.Invoke(args); },
                //() => { return GetValidArgs?.Invoke(); },
                //IsCheat
                //));
        }

        // ---------------------------------------- NEW AMPUTATION FUNCTIONS ----------------------------------------

        /// <summary>
        /// Checks to see if a limb was amputated.
        /// </summary>
        /// <param name="Character">Character to check.</param>
        /// <param name="GivenLimbType">Limb to check.</param>
        /// <returns>True if the limb was amputated, else False.</returns>
        public static bool LimbIsAmputated(Character Character, LimbType GivenLimbType)
        {
            var Limbs = Character?.AnimController?.Limbs;
            if (Limbs == null) return false;

            LimbType Extremity = NormalizeLimbType(GivenLimbType);
            return Limbs.Any(SubLimb => SubLimb != null && SubLimb.IsSevered && NormalizeLimbType(SubLimb.type) == Extremity);
        }

        /// <summary>
        /// Amputates an extremity by applying the amputation_nt affliction; its XML BreakLimb effect does the actual severing.
        /// </summary>
        /// <param name="Character">Character whose limb will be amputated.</param>
        /// <param name="GivenLimbType">The limb to amputate.</param>
        /// <param name="Attacker">A possible attacker that caused the amputation.</param>
        /// <returns>True if the affliction was applied, False if the limb was already gone.</returns>
        public static bool AmputateLimb(Character Character, LimbType GivenLimbType, Character? Attacker = null, bool IsTraumatic = false)
        {
            GivenLimbType = NormalizeLimbType(GivenLimbType);

            if (!AmputatableLimbTypes.Contains(GivenLimbType))
            {
                HF.PrintError($"Tried to amputate {GivenLimbType}, which is not a valid limb. Please report this!");
                return false;
            }

            if (IsTraumatic)
            {
                SetAfflictionLimb(Character, "arterialcut", GivenLimbType, 100f, null);
            }

            SetAfflictionLimb(Character, "gangrene", GivenLimbType, 0f, null);
            SetAfflictionLimb(Character, "amputation_nt", GivenLimbType, 100f, null);

            return true;
        }

        private static readonly HashSet<(Character, LimbType)> AmputationsToDo = new();

        /// <summary>
        /// Amputates an extremity and gives the surgeon the respective limb item.
        /// </summary>
        /// <param name="UsingCharacter">Character performing the surgery.</param>
        /// <param name="GivenLimbType">The limb to amputate.</param>
        /// <param name="TargetCharacter">Character receiving the surgery.</param>
        public static void AmputateLimbAndGenerateItem(Character? UsingCharacter, LimbType GivenLimbType, Character TargetCharacter, bool IsTraumatic = false)
        {
            if (TargetCharacter == null || TargetCharacter.Removed) return;
            if (UsingCharacter == null || UsingCharacter.Removed) return;

            GivenLimbType = NormalizeLimbType(GivenLimbType);

            if (!AmputatableLimbTypes.Contains(GivenLimbType))
            {
                HF.PrintError($"Tried to amputate {GivenLimbType}, which is not a valid limb. Please report this!");
                return;
            }

            // If the limb is already considered, move on. This prevents 2 different damage types from simultaneously dropping a limb.
            if (LimbIsAmputated(TargetCharacter, GivenLimbType) || (!AmputationsToDo.Add((TargetCharacter, GivenLimbType))))
            {
                return;
            }

            LuaCsSetup.Instance.Timer.Wait(_ => AmputationsToDo.Remove((TargetCharacter, GivenLimbType)), 2000);

            if (GivenLimbType == LimbType.Head)
            {
                GetItemInHeadWear(TargetCharacter)?.Drop(TargetCharacter, true);
            }

            bool dropLimb = (!LimbIsAmputated(TargetCharacter, GivenLimbType)) && (!HasAfflictionLimb(TargetCharacter, "gangrene", GivenLimbType, 15));

            // Check whether the limb has an equipped prosthetic.
            InvSlotType ProstheticSlot = LimbToProstheticSlot(GivenLimbType);
            var HasProsthetic = ProstheticSlot != InvSlotType.None ? TargetCharacter.Inventory.GetItemInLimbSlot(ProstheticSlot) : null;

            if (!AmputateLimb(TargetCharacter, GivenLimbType, UsingCharacter, IsTraumatic)) return;

            // Drop prosthetic only on traumatic amputation.
            if (IsTraumatic)
            {
                HasProsthetic?.Drop(TargetCharacter, ignoreStuckInHand: true);
            }

            // Do not generate a limb item if a prosthetic was present or gangrene prevents it.
            if (HasProsthetic != null || !dropLimb) return;

            string? itemIdentifier = GivenLimbType switch
            {
                LimbType.RightLeg => "rleg",
                LimbType.LeftLeg => "lleg",
                LimbType.RightArm => "rarm",
                LimbType.LeftArm => "larm",
                LimbType.Head => IsTraumatic ? "headta" : "headsa",
                _ => null
            };

            if (itemIdentifier == null) return;

            if (IsTraumatic)
            {
                SetAfflictionLimb(TargetCharacter, "arterialcut", GivenLimbType, 100f, null);
                SpawnItemAt(itemIdentifier, TargetCharacter.WorldPosition);
                return;
            }

            GiveItem(UsingCharacter, itemIdentifier);
            GiveSurgerySkill(UsingCharacter, 0.5f);
        }

        /// <summary>
        /// Regenerates a severed extremity (see Amputations.RegenerateLimb).
        /// </summary>
        /// <param name="Character">Character whose limb will be regenerated.</param>
        /// <param name="GivenLimbType">Any limb of the extremity to regenerate.</param>
        /// <returns>True if something was regenerated, else False.</returns>
        public static void RegenerateLimb(Character Character, LimbType GivenLimbType, Character UsingCharacter)
        {
            Amputations.RegenerateLimb(Character, GivenLimbType);
        }

        /// <summary>
        /// Returns the people to a given person in the form Dictionary<NTHuman,Double (Float)>
        /// </summary>
        public static Dictionary<NTHuman,Double> GetNTHumansTo(Character Person, Double MaxDistance = 100)
        {
            Dictionary<NTHuman, Double> People = new() { };

            foreach (KeyValuePair<Character,NTHuman> kvp in NTHuman.NTHumans)
            {
                NTHuman Human = kvp.Value;
                Character HumanCharacter = kvp.Key;

                Double Distance = Abs(Person.WorldPosition.Length() - HumanCharacter.WorldPosition.Length());

                if (Distance < MaxDistance)
                {
                    People[Human] = Distance;
                }
            }

            return People;
        }
    }
}