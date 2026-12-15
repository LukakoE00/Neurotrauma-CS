using MoonSharp.Interpreter;

namespace Neurotrauma;


public class NTAfflictions
{

    /// <summary>
    /// Determines how often an affliction gets updated; By default : Low every 6 seconds, Medium every 4 seconds and High every 2 seconds.
    /// <br />
    /// Actual values are defined in the Neurotrauma Config.
    /// </summary>
    /// <
    public enum AfflictionPriority
    {
        LOW, 
        MEDIUM, 
        HIGH 
    }

    /// <summary>
    /// Stores every defined affliction. 
    /// Key is Affliction ID and Value is the NTAfflictionPrefab.
    /// </summary>
    public static Dictionary<string, NTAfflictionPrefab> NTAfflictionsPrefabRegistry { get; } = new Dictionary<string, NTAfflictionPrefab>(); // Stores all of our registered afflictions (regardless of categeory)
    
    /// <summary>
    /// Stores which mod defined an affliction last. 
    /// Key is Mod Name and Value is Affliction ID.
    /// </summary>
    public static Dictionary<string, string> NTAfflictionsPrefabModDefinerRegistry { get; } = new Dictionary<string, string>(); // Stores the mod that defined the affliction

    /// <summary>
    /// When an NTAfflictionPrefab is overriden, the old NTAfflictionPrefab is stored here in case a mod needs to access the original affliction. 
    /// The Key is a tuple of (ModName, AfflictionID) and the Value is the old Prefab.
    /// </summary>
    public static Dictionary<(string, string), NTAfflictionPrefab> NTOldAfflictionsPrefabRegistry { get; } = new Dictionary<(string, string), NTAfflictionPrefab>();

    public static List<string> ConstantAfflicitonPrefabs { get; } = new List<string>();

    public class NTAfflictionsLoader
    {
        public string ModID { get; private set; } = "";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ModID"></param>
        public NTAfflictionsLoader(string ModID)
        {
            this.ModID = ModID;
        }

        /// <summary>
        /// Register a new affliction to the Neurotrauma affliction registry. If the affliction already has a registered function, it will not be registered again.
        /// <example>
        /// <code>
        /// NTAfflictionPrefabBuilder builder = new NTAfflictionPrefabBuilder();
        /// NTAfflictionPrefab MyAffliction = builder.New("MyAfflictionID").Build();
        /// 
        /// var NTAfflictionsLoader = new NTAfflictions.NTAfflictionsLoader("MyMod");
        /// NTAfflictionsLoader.Register(MyAffliction);
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="affliction">The affliction to register. Use the NTAfflictionPrefabBuilder to create one.</param>
        /// <returns>true if the function was registered successfully, false otherwise (the affliction already has a function assigned).</returns>s
        public bool Register(NTAfflictionPrefab affliction)
        {
            if (NTConfig.Get("NT_DEBUG_MODE", false))
            {
                HF.PrintUtility($"[{this.ModID}] Registering affliction: {affliction.ID}");
            }

            if (NTAfflictionsPrefabRegistry.ContainsKey(affliction.ID))
            {
                HF.PrintError($"[{this.ModID}] Affliction with ID '{affliction.ID}' already is registered by '{NTAfflictionsPrefabModDefinerRegistry[affliction.ID]}'.");
                return false;
            }

            NTAfflictionsPrefabRegistry.Add(affliction.ID, affliction);
            NTAfflictionsPrefabModDefinerRegistry[affliction.ID] = this.ModID;
            return true;
        }


        /// <returns>Returns false if any affliction fails to register, true otherwise.</returns>
        public bool Registers(List<NTAfflictionPrefab> afflictions)
        {
            bool allRegistered = true;
            foreach (var affliction in afflictions)
            {
                if (!Register(affliction))
                {
                    allRegistered = false;
                }
            }
            return allRegistered;
        }


        /// <summary>
        /// Overrides the update function for an existing item. If the item does not have a registered update function, it will register it instead.
        /// </summary>
        /// <param name="RegisterInstead">If true, the given function will be registered if the given item has no function to override. If false it will do nothing.</param>
        /// <returns>true if the function was overridden or registered successfully, false otherwise.</returns>
        public bool Override(NTAfflictionPrefab Affliction, bool RegisterInstead = true)
        {
            if (NTConfig.Get("NT_DEBUG_MODE", false))
            {
                HF.PrintUtility($"[{this.ModID}] Overriding affliction: {Affliction.ID}");
            }

            if (!NTAfflictionsPrefabRegistry.ContainsKey(Affliction.ID))
            {
                if (RegisterInstead)
                {
                    if (NTConfig.Get("NT_DEBUG_MODE", false))
                    {
                        HF.PrintWarning($"[{this.ModID}] Affliction with ID '{Affliction.ID}' is not registered. Will register instead.");
                    }
                    return Register(Affliction);
                }

                HF.PrintError($"[{this.ModID}] Affliction with ID '{Affliction.ID}' is not already registered.");
                return false;

            }

            NTOldAfflictionsPrefabRegistry[(NTAfflictionsPrefabModDefinerRegistry[Affliction.ID], Affliction.ID)] = NTAfflictionsPrefabRegistry[Affliction.ID];
            NTAfflictionsPrefabRegistry[Affliction.ID] = Affliction;
            NTAfflictionsPrefabModDefinerRegistry[Affliction.ID] = this.ModID;
            return true;
        }

        /// <summary>
        /// Moves the NTAfflictionPrefab associated with the given affliction ID from the NTAfflictionsPrefabRegistry to the NTOldAfflictionsPrefabRegistry. This will have the effect of no longer being updated on HumanUpdate. 
        /// </summary>
        /// <param name="AfflictionID">The ID of the affliction defined in the XML.</param>
        /// <returns>true if there was an affliction to remove, false otherwise.</returns>
        public bool Remove(string AfflictionID)
        {
            // TODO: set debug mode to false when going public to avoid spamming console like retards
            if (NTConfig.Get("NT_DEBUG_MODE", false))
            {
                HF.PrintUtility($"[{this.ModID}] Removing affliction: {AfflictionID}");
            }


            if (!NTAfflictionsPrefabRegistry.ContainsKey(AfflictionID))
            {
                HF.PrintError($"[{this.ModID}] Affliction with ID '{AfflictionID}' is not registered.");
                return false;
            }

            NTOldAfflictionsPrefabRegistry[(NTAfflictionsPrefabModDefinerRegistry[AfflictionID], AfflictionID)] = NTAfflictionsPrefabRegistry[AfflictionID];
            NTAfflictionsPrefabRegistry.Remove(AfflictionID);
            return true;
        }

        /// <summary>
        /// Check if the given affliction ID has a corresponding NTAfflictionPrefab registered.
        /// </summary>
        /// <param name="AfflictionID">The ID of the affliction defined in the XML.</param>
        /// <returns>true if the affliction has a corresponding NTAfflictionPrefab registered, false otherwise.</returns>
        public bool Exists(string AfflictionID)
        {
            return NTAfflictionsPrefabRegistry.ContainsKey(AfflictionID);
        }


        /// <param name="AfflictionID">The ID of the affliction defined in the XML.</param>
        /// <returns>Returns the NTAfflictionPrefab associated with the given ID, or null if no NTAfflictionPrefab is associated.</returns>
        public NTAfflictionPrefab? Get(string AfflictionID)
        {
            if (NTAfflictionsPrefabRegistry.ContainsKey(AfflictionID))
            {
                return NTAfflictionsPrefabRegistry[AfflictionID];
            }
            return null;
        }

        /// <summary>
        /// Calls the old function of an affliction, useful if you want to add functionalities on top of another afflictions.
        /// </summary>
        /// <param name="ModName">The name defined in their NTAfflictionsLoader.</param>
        /// <param name="AfflictionID">The ID of the affliction defined in the XML.</param>
        public void CallOldUpdate(string ModName, string AfflictionID, NTHuman C, string ID, LimbType Limb, float DeltaTime)
        {
            if (!NTOldAfflictionsPrefabRegistry.ContainsKey((ModName, AfflictionID)))
            {
                HF.PrintError($"The affliction {AfflictionID} was never overriden by {ModName}!");
                return;
            }

            NTAfflictionPrefab OldAff = NTOldAfflictionsPrefabRegistry[(ModName, AfflictionID)];
            OldAff.Update(C, ID, Limb, DeltaTime);
        }

        // FUCK YOU COOKIE I CAN DO WHATEVER I WANT
        /// <summary>
        /// Pre-Extend an affliction's update function.
        /// Useful for partial overrides.
        /// </summary>
        public void PreExtend(string AfflictionID, LuaCsFunc UpdateFunction, string ExtensionName = "Vanilla")
        {
            Action<NTHuman, String, LimbType, float> LuaUpdate = (C, ID, Limb, DeltaTime) => 
            {
                try
                {
                    UpdateFunction.Invoke(C, ID, Limb, DeltaTime);
                }
                catch
                {
                    HF.PrintError($"[{this.ModID}] Attempted to update extended ID '{AfflictionID}' : failed on extension '{ExtensionName}'.");
                    return;
                }
            };

            if (NTConfig.Get("NT_DEBUG_MODE", false)) HF.PrintUtility($"[{this.ModID}] Extending affliction: {AfflictionID}");

            if (!NTAfflictionsPrefabRegistry.ContainsKey(AfflictionID))
            {
                HF.PrintError($"[{this.ModID}] Trying to extend affliction with ID '{AfflictionID}' : affliction is not already registered or it was removed, cannot extend it.");
                return;
            }

#pragma warning disable CS8602 // Cannot be null we check earlier for its existence.
            NTAfflictionPrefab ?aff = Get(AfflictionID);
#pragma warning restore CS8602

            if (aff == null) return;
            aff.UpdateAction = LuaUpdate + aff.UpdateAction;

        }

        /// <summary>
        /// Extend an affliction's update function.
        /// Useful for partial overrides.
        /// </summary>
        public void Extend(string AfflictionID, LuaCsFunc UpdateFunction, string ExtensionName = "Vanilla")
        {
            Action<NTHuman, String, LimbType, float> LuaUpdate = (C, ID, Limb, DeltaTime) => 
            {
                try
                {
                    UpdateFunction.Invoke(C, ID, Limb, DeltaTime);
                }
                catch
                {
                    HF.PrintError($"[{this.ModID}] Attempted to update extended ID '{AfflictionID}' : failed on extension '{ExtensionName}'.");
                    return;
                }
            };

            if (NTConfig.Get("NT_DEBUG_MODE", false)) HF.PrintUtility($"[{this.ModID}] Extending affliction: {AfflictionID}");

            if (!NTAfflictionsPrefabRegistry.ContainsKey(AfflictionID))
            {
                HF.PrintError($"[{this.ModID}] Trying to extend affliction with ID '{AfflictionID}' : affliction is not already registered or it was removed, cannot extend it.");
                return;
            }

#pragma warning disable CS8602 // Cannot be null we check earlier for its existence.
            NTAfflictionPrefab ?aff = Get(AfflictionID);
#pragma warning restore CS8602

            if (aff == null) return;
            aff.UpdateAction = aff.UpdateAction + LuaUpdate;

        }
    }

    /// <summary>
    /// A builder for creating new NTAfflictionPrefab instances.
    /// <b>CALL New("AfflictionID") BEFORE BUILDING A NEW AFFLICTION!</b>
    /// </summary>
    public class NTAfflictionPrefabBuilder
    {

#pragma warning disable CS8618 
        private NTAfflictionPrefab Affliction;
#pragma warning restore CS8618

        public NTAfflictionPrefabBuilder New(string AfflictionID)
        {
            this.Affliction = new NTAfflictionPrefab(AfflictionID);
            return this;
        }

        /// <summary>
        /// Default is false
        /// </summary>
        public NTAfflictionPrefabBuilder IsConst(bool Const)
        {
            this.Affliction.Const = Const;

            if (Const)
            {
                if (!ConstantAfflicitonPrefabs.Contains(this.Affliction.ID))
                {
                    ConstantAfflicitonPrefabs.Add(this.Affliction.ID);
                }

            } else
            {
                // In case we have an override.
                if (ConstantAfflicitonPrefabs.Contains(this.Affliction.ID)) {
                    ConstantAfflicitonPrefabs.Remove(this.Affliction.ID);
                }

            }



            return this;
        }

        /// <summary>
        /// Default is true
        /// </summary>
        public NTAfflictionPrefabBuilder IsReal(bool Real)
        {
            this.Affliction.Real = Real;
            return this;
        }

        /// <summary>
        /// Default is false
        /// </summary>
        public NTAfflictionPrefabBuilder IsLimbSpecific(bool LimbSpecific)
        {
            this.Affliction.LimbSpecific = LimbSpecific;
            return this;
        }

        /// <summary>
        /// Default is false
        /// </summary>
        public NTAfflictionPrefabBuilder IsSymptom(bool Symptom)
        {
            this.Affliction.Symptom = Symptom;
            return this;
        }

        /// <summary>
        /// Default is 0
        /// </summary>
        public NTAfflictionPrefabBuilder SetDelay(int Delay)
        {
            this.Affliction.Delay = Delay;
            return this;
        }

        /// <summary>
        /// Default is 0, 100, 0
        /// </summary>
        public NTAfflictionPrefabBuilder SetStrengths(int MinStrength, int MaxStrength, int DefaultStrength)
        {
            this.Affliction.MinStrength = MinStrength;
            this.Affliction.MaxStrength = MaxStrength;
            this.Affliction.DefaultStrength = DefaultStrength;
            return this;
        }

        /// <summary>
        /// Default is HIGH
        /// </summary>
        public NTAfflictionPrefabBuilder SetPriority(AfflictionPriority Priority)
        {
            this.Affliction.Priority = Priority;
            return this;
        }

        /// <summary>
        /// Default is false
        /// </summary>
        public NTAfflictionPrefabBuilder SetDelayLimbUpdates(bool UpdateStatus)
        {
            this.Affliction.DelayLimbUpdates = UpdateStatus;
            return this;
        }

        /// <summary>
        /// DEPRECATED
        /// Default is true
        /// </summary>
        [Obsolete("IgnoreStasis is no longer used, instead add a check in your Affliction's update function")]
        public NTAfflictionPrefabBuilder SetIgnoreStasis(bool IgnoreStasis)
        {
            this.Affliction.IgnoreStasis = IgnoreStasis;
            return this;
        }

        //TODO: check if summary is factual.
        /// <summary>
        /// If LimbSpecific is false then the LimbType will always be Torso.
        /// </summary>
        public NTAfflictionPrefabBuilder SetUpdateAction(Action<NTHuman, string, LimbType, float> UpdateAction)
        {
            this.Affliction.UpdateAction = UpdateAction;
            return this;
        }

        public NTAfflictionPrefabBuilder SetUpdateAction(LuaCsAction UpdateAction)
        {
            this.Affliction.UpdateAction = (NTHuman C, string ID, LimbType Limb, float DeltaTime) =>
            {
                try
                {
                    UpdateAction(C, ID, Limb, DeltaTime);
                } catch(Exception e)
                {
                    HF.PrintError($"[Lua] Error when updating {ID} : {e.Message}");
                }
                
            };
            return this;
        }

        public NTAfflictionPrefab Build()
        {
            return this.Affliction;
        }

    }

    public class NTAfflictionPrefab : ICloneable
    {
        /// <summary>
        /// Should this affliction always be running? If on, regardless of current affliction strength, this will update.
        /// </summary>
        public bool Const = false;

        /// <summary>
        /// Does this affliction actually have an XML prefab? If true, gets/sets the affliction prefab, else uses the custom strength only.
        /// </summary>
        public bool Real = true;

        /// <summary>
        /// If set to true, the affliction will update for every limb on the Human, else will only update the specified limb by XML.
        /// </summary>
        public bool LimbSpecific = false;

        /// <summary>
        /// If set to true, this affliction will be interactible thourgh the NTSymptom class.
        /// </summary>
        public bool Symptom = false;

        /// <summary>
        /// Delays the update from occuring for as many human updates as the delay. Decremented each time the affliction is update. (Only is used when a character is first created.)
        /// </summary>
        public int Delay = 0;

        /// <summary>
        /// The minimum strength the affliction can have.
        /// </summary>
        public float MinStrength { get; set; } = 0;

        /// <summary>
        /// The maximum strength the affliction can have.
        /// </summary>
        public float MaxStrength { get; set; } = 100;

        /// <summary>
        /// The strength of the affliction on creation.
        /// </summary>
        public float DefaultStrength { get; set; } = 0;

        /// <summary>
        /// The priority of our affliction, higher intervals mean more updates.
        /// </summary>
        public AfflictionPriority Priority { get; set; } = AfflictionPriority.HIGH;

        /// <summary>
        /// If true, limb afflictions will be updated over a period of time, rather than all at once. If false all limbs update at once.
        /// NOTE: If true, other afflictions cannot accurately read the new aff data until AFTER the update, due to the delay.
        /// </summary>
        public bool DelayLimbUpdates { get; set; } = false;

        /// <summary>
        /// If false, doesnt update on stasis.
        /// </summary>
        [Obsolete("IgnoreStasis is no longer used, instead add a check in your Affliction's update function", true)]
        public bool IgnoreStasis { get; set; } = true;

        /// <summary>
        /// The ID of the affliction.
        /// </summary>
        public string ID { get; private set; } = "";

        /// <summary>
        /// The main update function of our affliction.
        /// </summary>
        public Action<NTHuman, string, LimbType, float> UpdateAction =
            (NTHuman C, string ID, LimbType Limb, float DeltaTime) =>
            {
                // Insert your Affliction Update in here.
            };

        public void Update(NTHuman C, string ID, LimbType Limb, float DeltaTime)
        {
            UpdateAction.Invoke(C, ID, Limb, DeltaTime);
        }

        public NTAfflictionPrefab(string id)
        {
            this.ID = id;
        }

        public object Clone()
        {
            NTAfflictionPrefab aff = new NTAfflictionPrefab(this.ID)
            {
                Const = this.Const,
                Real = this.Real,
                LimbSpecific = this.LimbSpecific,
                Symptom = this.Symptom,
                Delay = this.Delay,
                MinStrength = this.MinStrength,
                MaxStrength = this.MaxStrength,
                DefaultStrength = this.DefaultStrength,
                Priority = this.Priority,
                //IgnoreStasis = this.IgnoreStasis,
                UpdateAction = this.UpdateAction
            };
            return aff;
        }

    }

    public class NTSymptoms
    {

        /// <summary>
        /// Stores infos concerning a single symptom in NTHuman.
        /// </summary>
        public class NTSymptomData
        {
            public int Duration { get; set; }
            public NTAfflictionPrefab Affliction { get; private set; }
            public LimbType Limb { get; private set; }

            public NTSymptomData(NTAfflictionPrefab Affliction, int Duration, LimbType Limb = LimbType.None)
            {
                this.Affliction = Affliction;
                this.Duration = Duration;

                if (Affliction.LimbSpecific)
                {
                    this.Limb = Limb;
                }

            }

        }



    }

}
