using System.Text;
namespace Asterion.Core;

/// <summary>Small QR encoder for short links: byte mode, error correction M, versions 1 to 10 (up to 213 bytes). ISO/IEC 18004.</summary>
public static class QrCode
{
    // version -> error-correction bytes per block, (blocks, data bytes per block) groups
    static readonly (int Ec,(int N,int Data)[] Blocks)[] Spec=[
        (10,[(1,16)]),(16,[(1,28)]),(26,[(1,44)]),(18,[(2,32)]),(24,[(2,43)]),(16,[(4,27)]),(18,[(4,31)]),(22,[(2,38),(2,39)]),(22,[(3,36),(2,37)]),(26,[(4,43),(1,44)])];
    static readonly int[][] Align=[[],[6,18],[6,22],[6,26],[6,30],[6,34],[6,22,38],[6,24,42],[6,26,46],[6,28,50]];
    static int Mul(int a,int b){int r=0;for(;b>0;b>>=1){if((b&1)!=0)r^=a;a<<=1;if((a&256)!=0)a^=0x11d;}return r;}
    static byte[] Ecc(byte[] data,int n)
    {
        var gen=new int[n];gen[n-1]=1;int root=1;
        for(int i=0;i<n;i++){for(int j=0;j<n;j++){gen[j]=Mul(gen[j],root);if(j+1<n)gen[j]^=gen[j+1];}root=Mul(root,2);}
        var rem=new int[n];foreach(byte b in data){int f=b^rem[0];Array.Copy(rem,1,rem,0,n-1);rem[n-1]=0;for(int j=0;j<n;j++)rem[j]^=Mul(gen[j],f);}
        return rem.Select(x=>(byte)x).ToArray();
    }
    public static bool[,] Encode(string text)
    {
        byte[] input=Encoding.UTF8.GetBytes(text);int v=1;
        for(;;v++){if(v>10)throw new ArgumentException("Text too long for this QR encoder");int room=Spec[v-1].Blocks.Sum(b=>b.N*b.Data)*8;if(4+(v<10?8:16)+input.Length*8<=room)break;}
        var (ec,blocks)=Spec[v-1];int capacity=blocks.Sum(b=>b.N*b.Data);
        var bits=new List<bool>();void Put(int value,int n){for(int i=n-1;i>=0;i--)bits.Add((value>>i&1)!=0);}
        Put(4,4);Put(input.Length,v<10?8:16);foreach(byte b in input)Put(b,8);
        Put(0,Math.Min(4,capacity*8-bits.Count));while(bits.Count%8!=0)bits.Add(false);
        for(int pad=0xEC;bits.Count<capacity*8;pad^=0xEC^0x11)Put(pad,8);
        var data=Enumerable.Range(0,capacity).Select(i=>{int b=0;for(int k=0;k<8;k++)b=b<<1|(bits[i*8+k]?1:0);return (byte)b;}).ToArray();
        var parts=new List<(byte[] D,byte[] E)>();int at=0;foreach(var (n,len) in blocks)for(int i=0;i<n;i++){var d=data[at..(at+len)];at+=len;parts.Add((d,Ecc(d,ec)));}
        var stream=new List<byte>();for(int i=0;i<parts.Max(p=>p.D.Length);i++)foreach(var p in parts)if(i<p.D.Length)stream.Add(p.D[i]);
        for(int i=0;i<ec;i++)foreach(var p in parts)stream.Add(p.E[i]);

        int size=17+4*v;var m=new bool[size,size];var fixedCell=new bool[size,size];   // [row, column]
        void Set(int r,int c,bool on){if(r<0||c<0||r>=size||c>=size)return;m[r,c]=on;fixedCell[r,c]=true;}
        for(int i=0;i<size;i++){Set(6,i,i%2==0);Set(i,6,i%2==0);}
        foreach(var (r0,c0) in new[]{(3,3),(3,size-4),(size-4,3)})for(int r=-4;r<=4;r++)for(int c=-4;c<=4;c++){int d=Math.Max(Math.Abs(r),Math.Abs(c));Set(r0+r,c0+c,d!=2&&d!=4);}
        var a=Align[v-1];foreach(int r0 in a)foreach(int c0 in a){if(r0==6&&c0==6||r0==6&&c0==size-7||r0==size-7&&c0==6)continue;for(int r=-2;r<=2;r++)for(int c=-2;c<=2;c++)Set(r0+r,c0+c,Math.Max(Math.Abs(r),Math.Abs(c))!=1);}
        if(v>=7){int rem=v;for(int i=0;i<12;i++)rem=rem<<1^(rem>>11)*0x1F25;int info=v<<12|rem;for(int i=0;i<18;i++){bool on=(info>>i&1)!=0;Set(size-11+i%3,i/3,on);Set(i/3,size-11+i%3,on);}}
        void Format(int mask)
        {
            int d=mask,rem=d;for(int i=0;i<10;i++)rem=rem<<1^(rem>>9)*0x537;int f=(d<<10|rem)^0x5412;bool B(int i)=>(f>>i&1)!=0; // level M = 00
            for(int i=0;i<=5;i++)Set(i,8,B(i));Set(7,8,B(6));Set(8,8,B(7));Set(8,7,B(8));for(int i=9;i<15;i++)Set(8,14-i,B(i));
            for(int i=0;i<8;i++)Set(8,size-1-i,B(i));for(int i=8;i<15;i++)Set(size-15+i,8,B(i));Set(size-8,8,true);
        }
        Format(0);
        int bit=0;for(int right=size-1;right>=1;right-=2){if(right==6)right=5;for(int k=0;k<size;k++)for(int j=0;j<2;j++){int c=right-j,r=((right+1)&2)==0?size-1-k:k;if(!fixedCell[r,c]&&bit<stream.Count*8){m[r,c]=(stream[bit>>3]>>(7-(bit&7))&1)!=0;bit++;}}}
        static bool Mask(int k,int r,int c)=>k switch{0=>(r+c)%2==0,1=>r%2==0,2=>c%3==0,3=>(r+c)%3==0,4=>(r/2+c/3)%2==0,5=>r*c%2+r*c%3==0,6=>(r*c%2+r*c%3)%2==0,_=>((r+c)%2+r*c%3)%2==0};
        bool[,]? best=null;int low=int.MaxValue;
        for(int k=0;k<8;k++)
        {
            Format(k);var t=(bool[,])m.Clone();for(int r=0;r<size;r++)for(int c=0;c<size;c++)if(!fixedCell[r,c]&&Mask(k,r,c))t[r,c]=!t[r,c];
            int score=Penalty(t,size);if(score<low){low=score;best=t;}
        }
        return best!;
    }
    static int Penalty(bool[,] m,int n)
    {
        int p=0,dark=0;
        for(int dir=0;dir<2;dir++)for(int i=0;i<n;i++)
        {
            bool At(int j)=>dir==0?m[i,j]:m[j,i];int run=1;
            for(int j=1;j<=n;j++){if(j<n&&At(j)==At(j-1))run++;else{if(run>=5)p+=run-2;run=1;}}
            for(int j=0;j+6<n;j++)if(At(j)&&!At(j+1)&&At(j+2)&&At(j+3)&&At(j+4)&&!At(j+5)&&At(j+6)){bool Quiet(int from)=>Enumerable.Range(from,4).All(x=>x<0||x>=n||!At(x));if(Quiet(j-4)||Quiet(j+7))p+=40;}
        }
        for(int r=0;r<n;r++)for(int c=0;c<n;c++){if(m[r,c])dark++;if(r+1<n&&c+1<n&&m[r,c]==m[r+1,c]&&m[r,c]==m[r,c+1]&&m[r,c]==m[r+1,c+1])p+=3;}
        return p+Math.Abs(dark*20-n*n*10)/(n*n)*10;
    }
    public static string Svg(string text)
    {
        var m=Encode(text);int n=m.GetLength(0);var d=new StringBuilder();
        for(int r=0;r<n;r++)for(int c=0;c<n;c++)if(m[r,c])d.Append($"M{c+4} {r+4}h1v1h-1z");
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {n+8} {n+8}\" shape-rendering=\"crispEdges\"><path fill=\"#fff\" d=\"M0 0h{n+8}v{n+8}H0z\"/><path d=\"{d}\"/></svg>";
    }
}
