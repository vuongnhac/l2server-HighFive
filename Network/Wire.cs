using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

internal static class Wire
{
    public static int RandomId() => BitConverter.ToInt32(RandomNumberGenerator.GetBytes(4));
    public static byte[] Packet(int id, params object[] fields)
    {
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write((byte)id);
        foreach (var field in fields)
            switch(field)
            {
                case int x: w.Write(x); break;
                case long x: w.Write(x); break;
                case double x: w.Write(x); break;
                case byte x: w.Write(x); break;
                case short x: w.Write(x); break;
                case bool x: w.Write(x); break;
                case string x: w.Write(Encoding.Unicode.GetBytes(x + "\0")); break;
                case byte[] x: w.Write(x); break;
                case int[] xs: foreach (var x in xs) w.Write(x); break;
                case short[] ws: foreach (var x in ws) w.Write(x); break;
                default: throw new ArgumentException(field.GetType().Name);
            }
        return ms.ToArray();
    }
    public static string Text(this BinaryReader r, int max)
    {
        var s = new StringBuilder();
        while(s.Length <= max)
        {
            var c = r.ReadUInt16();
            if (c == 0) return s.ToString();
            s.Append((char)c);
        }
        throw new InvalidDataException("String too long");
    }
    public static async Task Send(this Stream stream, byte[] bytes, CancellationToken ct)
    {
        var frame = new byte[bytes.Length+2];
        BinaryPrimitives.WriteUInt16LittleEndian(frame, checked((ushort)frame.Length));
        bytes.CopyTo(frame,2);
        await stream.WriteAsync(frame, ct);
    }
    /// <summary>Everything one turn has to say, in a single write.</summary>
    public static async Task SendAll(this Stream stream, byte[][] packets, CancellationToken ct)
    {
        if(packets.Length==0)return;
        var all = new byte[packets.Sum(p=>p.Length+2)];
        int at = 0;
        foreach(var p in packets)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(all.AsSpan(at), checked((ushort)(p.Length+2)));
            p.CopyTo(all,at+2);
            at += p.Length+2;
        }
        await stream.WriteAsync(all, ct);
    }
    public static async Task<byte[]> Receive(this Stream stream, CancellationToken ct)
    {
        var header = new byte[2];
        await stream.ReadExactlyAsync(header,ct);
        var length = BinaryPrimitives.ReadUInt16LittleEndian(header);
        if(length < 3 || length > 16384) throw new InvalidDataException("Frame length");
        var data = new byte[length-2];
        await stream.ReadExactlyAsync(data,ct);
        return data;
    }
}

// L2J LoginEncryption, NewCrypt and ScrambledKeyPair wire compatibility.
internal sealed class LoginCodec
{
    public static readonly byte[] Initial = Convert.FromHexString("6B60CB5B82CE90B1CC2B6C556C6C6C6C");
    public readonly byte[] Key = RandomNumberGenerator.GetBytes(16);
    readonly Org.BouncyCastle.Crypto.AsymmetricCipherKeyPair pair;
    public LoginCodec()
    {
        var generator = new Org.BouncyCastle.Crypto.Generators.RsaKeyPairGenerator();
        generator.Init(new RsaKeyGenerationParameters(Org.BouncyCastle.Math.BigInteger.ValueOf(65537),
            new SecureRandom(),1024,80));
        pair = generator.GenerateKeyPair();
    }
    public byte[] Init(int session)
    {
        var m = ((RsaKeyParameters)pair.Public).Modulus.ToByteArrayUnsigned();
        for(int i=0;i<4;i++) (m[i],m[77+i])=(m[77+i],m[i]);
        for(int i=0;i<64;i++) m[i]^=m[i+64];
        for(int i=0;i<4;i++) m[i+13]^=m[i+52];
        for(int i=0;i<64;i++) m[i+64]^=m[i];
        return Encode(Wire.Packet(0,session,0xc621,m,0x29DD954E,0x77C39CFC,
            unchecked((int)0x97ADB620),0x07BDE0F7,Key,false),Initial,true);
    }
    public (string User,string Password) Credentials(byte[] data)
    {
        if(data.Length < 129 || data[0]!=0) throw new InvalidDataException();
        int blocks = data.Length >= 257 ? 2 : 1;
        var engine = new RsaBlindedEngine();
        engine.Init(false,pair.Private);
        var plain = new byte[128*blocks];
        try
        {
            for(int i=0;i<blocks;i++)
            {
                var decoded = engine.ProcessBlock(data,1+128*i,128);
                decoded.CopyTo(plain,128*(i+1)-decoded.Length);
                CryptographicOperations.ZeroMemory(decoded);
            }
            string Field(int i,int n) => Encoding.UTF8.GetString(plain,i,n).Trim('\0',' ');
            return blocks==1 ? (Field(94,14),Field(108,16)) :
                (Field(78,50)+Field(206,14),Field(220,16));
        }
        finally { CryptographicOperations.ZeroMemory(plain); }
    }
    public static void Transform(byte[] data,byte[] key,bool encrypt)
    {
        if (data.Length < 8 || data.Length%8!=0) throw new InvalidDataException("Alignment");
        var cipher = new BlowfishEngine();
        cipher.Init(encrypt,new KeyParameter(key));
        for(int i=0;i<data.Length;i+=8)
        {
            Array.Reverse(data,i,4); Array.Reverse(data,i+4,4);
            cipher.ProcessBlock(data,i,data,i);
            Array.Reverse(data,i,4); Array.Reverse(data,i+4,4);
        }
    }
    static int Sum(byte[] bytes)
    {
        int result=0;
        for(int i=0;i<bytes.Length-4;i+=4) result ^= BitConverter.ToInt32(bytes,i);
        return result;
    }
    public static byte[] Encode(byte[] body,byte[] key,bool init=false)
    {
        var bytes = new byte[((body.Length+(init?8:4))/8+2)*8];
        body.CopyTo(bytes,0);
        if(init)
        {
            int rolling = Wire.RandomId();
            for(int i=4;i<bytes.Length-8;i+=4)
            {
                int word=BitConverter.ToInt32(bytes,i);
                rolling=unchecked(rolling+word);
                BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(i),word^rolling);
            }
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(^8),rolling);
        }
        else BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(^4),Sum(bytes));
        Transform(bytes,key,true);
        return bytes;
    }
    public static byte[] Decode(byte[] data,byte[] key)
    {
        Transform(data,key,false);
        if(Sum(data)!=BitConverter.ToInt32(data,data.Length-4)) throw new InvalidDataException("Checksum");
        return data;
    }
}
