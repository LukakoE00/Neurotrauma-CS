using Barotrauma;
using Barotrauma.Networking;
using Barotrauma.Plugins;

namespace Neurotrauma;

public partial class Initialization
{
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

            ushort userId = msg.ReadUInt16();
            ushort targetId = msg.ReadUInt16();
            int selectedLimbIndex = msg.ReadInt32();
            string itemIdentifier = msg.ReadString();

            Character? user = Character.CharacterList.FirstOrDefault(c => c.ID == userId);
            Character? target = Character.CharacterList.FirstOrDefault(c => c.ID == targetId);
            Limb? targetLimb = target?.AnimController.Limbs.FirstOrDefault(l => l.HealthIndex == selectedLimbIndex);
            NTHuman? u = user == null ? null : NTHuman.getNTHumanFromCharacter(user);
            NTHuman? t = target == null ? null : NTHuman.getNTHumanFromCharacter(target);

            if (u == null || t == null || targetLimb == null) return;

            Initialization.NTItemsLoader.Get(itemIdentifier)?.Invoke(new NTItems.ItemUpdateFunctionInfos(null, u, t, targetLimb));
        });
    }

    partial void DisposeServer()
    {
    }
}