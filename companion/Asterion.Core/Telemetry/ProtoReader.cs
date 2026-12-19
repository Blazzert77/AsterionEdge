using System.Buffers.Binary;
using System.Text;
namespace Asterion.Core.Telemetry;

/// <summary>Minimal protobuf wire reader. Unknown fields are skipped, so a game patch that adds fields does not break it.</summary>
public ref struct ProtoReader(ReadOnlySpan<byte> data)
{
    readonly ReadOnlySpan<byte> data=data;
    int position=0;
    public int Field { get; private set; }
    public int Wire { get; private set; }
    public bool Next()
    {
        if(position>=data.Length)return false;
        ulong tag=Varint();Field=(int)(tag>>3);Wire=(int)(tag&7);
        if(Field==0)throw new InvalidDataException("Invalid field number");
        return true;
    }
    public ulong Varint()
    {
        ulong value=0;
        for(int shift=0;shift<64;shift+=7)
        {
            if(position>=data.Length)throw new InvalidDataException("Truncated varint");
            byte b=data[position++];value|=(ulong)(b&0x7f)<<shift;
            if((b&0x80)==0)return value;
        }
        throw new InvalidDataException("Varint too long");
    }
    ReadOnlySpan<byte> Take(int count)
    {
        if(count<0||count>data.Length-position)throw new InvalidDataException("Truncated field");
        var part=data.Slice(position,count);position+=count;return part;
    }
    public bool Bool()=>Varint()!=0;
    public int Int()=>(int)Varint();
    public long Long()=>(long)Varint();
    public float Float()=>BinaryPrimitives.ReadSingleLittleEndian(Take(4));
    public double Double()=>BinaryPrimitives.ReadDoubleLittleEndian(Take(8));
    public ReadOnlySpan<byte> Bytes()=>Take(checked((int)Varint()));
    public ProtoReader Message()=>new(Bytes());
    public string Text()=>Encoding.UTF8.GetString(Bytes());
    /// <summary>A repeated float arrives packed or one by one, depending on the sender.</summary>
    public void Floats(List<float> into)
    {
        if(Wire==5){into.Add(Float());return;}
        var packed=Bytes();
        for(int i=0;i+4<=packed.Length;i+=4)into.Add(BinaryPrimitives.ReadSingleLittleEndian(packed.Slice(i,4)));
    }
    public void Skip()
    {
        switch(Wire)
        {
            case 0:Varint();break;case 1:Take(8);break;case 2:Bytes();break;case 5:Take(4);break;
            default:throw new InvalidDataException("Unsupported wire type "+Wire);
        }
    }
}

public static class ProtoWriter
{
    static void Varint(List<byte> to,ulong v){while(v>0x7f){to.Add((byte)(v|0x80));v>>=7;}to.Add((byte)v);}
    /// <summary>TriggerGameActionRequest { action_name = 1; optional hold_ms = 2; }</summary>
    public static byte[] TriggerRequest(string action,int? holdMs)
    {
        var to=new List<byte>();var name=Encoding.UTF8.GetBytes(action);
        to.Add(0x0a);Varint(to,(ulong)name.Length);to.AddRange(name);
        if(holdMs is >0){to.Add(0x10);Varint(to,(ulong)holdMs.Value);}
        return to.ToArray();
    }
}
