using Barotrauma;
using Barotrauma.Items.Components;
using Barotrauma.Networking;

namespace oasis-plugin;

internal partial class PropelledMissile : Projectile
{
    #region Networking
    private readonly record struct PropelledMissileEventData(EventType Type) : IEventData;

    public override bool ValidateEventData(NetEntityEvent.IData data)
        => TryExtractEventData<PropelledMissileEventData>(data, out _);

    public override void ServerEventWrite(IWriteMessage msg, Client c, NetEntityEvent.IData? extraData = null)
    {
        base.ServerEventWrite(msg, c, extraData);

        PropelledMissileEventData data = ExtractEventData<PropelledMissileEventData>(extraData);
        msg.WriteRangedInteger((int)data.Type, 0, Enum.GetValues<EventType>().Length - 1);

        switch (data.Type)
        {
            case EventType.InitTracking:
                msg.WriteUInt16(turret?.Item.ID ?? Entity.NullEntityID);
                break;
            case EventType.InitOscillation:
                msg.WriteSingle(oscillationTimer);
                break;
        }
    }
    #endregion
}