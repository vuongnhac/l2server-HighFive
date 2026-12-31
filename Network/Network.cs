public enum State { CONNECTED, DISCONNECTED, CLOSING, AUTHENTICATED, ENTERING, IN_GAME, DISABLED }

public static class Network
{
    public static void WriteId(this BinaryWriter writer, ServerPackets packet)
    {
        writer.Write((byte)packet);
        if ((int)packet > 255) writer.Write((ushort)((int)packet >> 8));
    }

    public static bool CanDispatch(ReadOnlySpan<byte> payload, State state)
    {
        if (payload.IsEmpty) return false;
        if (payload[0] != 0xD0) return ((ClientPackets)payload[0]).Allows(state);
        return payload.Length >= 3 && ((ExClientPackets)System.Buffers.Binary.BinaryPrimitives
            .ReadUInt16LittleEndian(payload[1..])).Allows(state);
    }
}

public static partial class Incoming
{
    static string ReadText(BinaryReader r)
    {
        var text = new System.Text.StringBuilder();
        while (r.BaseStream.Position + 1 < r.BaseStream.Length)
        {
            ushort next = r.ReadUInt16();
            if (next == 0) break;
            text.Append((char)next);
        }
        return text.ToString();
    }

    // The caller supplies a decrypted payload without the frame length.
    public static object Decode(byte[] payload, State state)
    {
        if (!Network.CanDispatch(payload, state))
            throw new InvalidDataException("Unknown opcode, truncated header or invalid state.");
        using var r = new BinaryReader(new MemoryStream(payload, false));
        int id = r.ReadByte();
        if (id == 0xD0) id = 65536 + r.ReadUInt16();
        return DecodeBody(id, r);
    }
}
