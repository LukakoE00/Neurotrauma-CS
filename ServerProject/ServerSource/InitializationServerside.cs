using Barotrauma;
using Barotrauma.Networking;
using Barotrauma.Plugins;

namespace Neurotrauma;

public partial class Initialization
{
    private static readonly Dictionary<Client, double> LastButtonUsed = new();
    private const double ServerCooldown = 0.4;

    public partial void InitProjectSpecific()
    {
        // gulp
        LuaCsSetup.Instance.Networking.Receive("NT.ConfigUpdate", (object[] args) =>
        {
            IReadMessage msg = (IReadMessage)args[0];
            Client? sender = args.Length > 1 ? args[1] as Client : null;

            if (sender == null || !sender.HasPermission(ClientPermissions.ManageSettings))
            {
                return;
            }

            NTConfig.ReceiveConfig(msg);
        });

        LuaCsSetup.Instance.Networking.Receive("NT.ConfigRequest", (object[] args) =>
        {
            Client? sender = args.Length > 1 ? args[1] as Client : null;

            if (sender == null || !(sender.HasPermission(ClientPermissions.ManageSettings)))
            {
                return;
            }

            NTConfig.SendConfig();
        });

        LuaCsSetup.Instance.Networking.Receive("NT.HUIButtonTreatment", (object[] args) =>
        {
            IReadMessage msg = (IReadMessage)args[0];
            Client? Sender = args.Length > 1 ? args[1] as Client : null;

            ushort TargetID = msg.ReadUInt16();
            int SelectedLimbIndex = msg.ReadInt32();
            string ButtonID = msg.ReadString();

            Character? user = Sender?.Character;
            Character? target = Character.CharacterList.FirstOrDefault(c => c.ID == TargetID);
            Limb? targetLimb = target?.AnimController.Limbs.FirstOrDefault(l => l.HealthIndex == SelectedLimbIndex);
            NTHuman? u = user == null ? null : NTHuman.getNTHumanFromCharacter(user);
            NTHuman? t = target == null ? null : NTHuman.getNTHumanFromCharacter(target);
            ButtonData? ButtonUsed = ButtonData.Find(ButtonID);

            // Does all the data we need even eixist?
            if (Sender == null || user == null || target == null || u == null || t == null || targetLimb == null) return;
            // Button pressed on client must also exist as a known button on the server.
            if (ButtonUsed == null || string.IsNullOrEmpty(ButtonUsed.ItemIdentifier)) return;
            if (user.IsDead || user.IsIncapacitated || target.Removed) return;
            // No range shenanigans.
            if (target != user && !user.CanInteractWith(target)) return;
            if (ButtonUsed.RequiredLimb != null && targetLimb.type != ButtonUsed.RequiredLimb) return;
            if (!string.IsNullOrEmpty(ButtonUsed.RequiredItemIdentifier) && user.Inventory?.FindItemByIdentifier(ButtonUsed.RequiredItemIdentifier.ToIdentifier(), recursive: true) == null) return;
            // Can't spam server requests
            if (LastButtonUsed.TryGetValue(Sender, out double last) && Timing.TotalTime < last + ServerCooldown) return;

            LastButtonUsed[Sender] = Timing.TotalTime;

            Initialization.NTItemsLoader.Get(ButtonUsed.ItemIdentifier)?.Invoke(new NTItems.ItemUpdateFunctionInfos(null!, u, t, targetLimb));
        });
    }

    public partial void DisposeProjectSpecific()
    {
        LastButtonUsed.Clear();
    }
}