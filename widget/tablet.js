'use strict';
// Only used when the page is served to a tablet by the Companion. The key comes from the QR code, in the part of the
// address that browsers never send; it answers the Companion's challenge, so it never crosses the network.
window.AsterionTablet=(()=>{
  if(document.documentElement.dataset.tablet!=='1')return null;
  const K=new Uint32Array(64),H0=new Uint32Array(8);
  {let n=0,c=2;const frac=x=>((x-Math.floor(x))*4294967296)>>>0;while(n<64){let prime=true;for(let i=2;i*i<=c;i++)if(c%i===0){prime=false;break;}if(prime){if(n<8)H0[n]=frac(Math.sqrt(c));K[n++]=frac(Math.cbrt(c));}c++;}}
  function sha256(bytes){
    const len=bytes.length,blocks=((len+8)>>6)+1,m=new Uint8Array(blocks*64);m.set(bytes);m[len]=128;const dv=new DataView(m.buffer);dv.setUint32(m.length-8,Math.floor(len/536870912));dv.setUint32(m.length-4,(len<<3)>>>0);
    const h=H0.slice(),w=new Uint32Array(64),r=(x,n)=>(x>>>n)|(x<<(32-n));
    for(let b=0;b<blocks;b++){for(let i=0;i<16;i++)w[i]=dv.getUint32(b*64+i*4);for(let i=16;i<64;i++){const x=w[i-15],y=w[i-2];w[i]=w[i-16]+(r(x,7)^r(x,18)^(x>>>3))+w[i-7]+(r(y,17)^r(y,19)^(y>>>10));}
      let [a,c,d,e,f,g,i2,j]=h;for(let i=0;i<64;i++){const t=(j+(r(f,6)^r(f,11)^r(f,25))+((f&g)^(~f&i2))+K[i]+w[i])|0,u=((r(a,2)^r(a,13)^r(a,22))+((a&c)^(a&d)^(c&d)))|0;j=i2;i2=g;g=f;f=(e+t)|0;e=d;d=c;c=a;a=(t+u)|0;}
      [a,c,d,e,f,g,i2,j].forEach((v,i)=>h[i]+=v);}
    const out=new Uint8Array(32),o=new DataView(out.buffer);h.forEach((v,i)=>o.setUint32(i*4,v));return out;
  }
  const utf=s=>new TextEncoder().encode(s),join=(a,b)=>{const x=new Uint8Array(a.length+b.length);x.set(a);x.set(b,a.length);return x;};
  function hmac(key,text){let k=utf(key);if(k.length>64)k=sha256(k);const p=new Uint8Array(64);p.set(k);return [...sha256(join(p.map(x=>x^0x5c),sha256(join(p.map(x=>x^0x36),utf(text)))))].map(x=>x.toString(16).padStart(2,'0')).join('');}

  const store={get(){try{return localStorage.getItem('asterion-key')||'';}catch{return '';}},set(v){try{localStorage.setItem('asterion-key',v);}catch{}}};
  const fromLink=/[#&]k=([0-9a-f]{8}\.[0-9a-f]{32})/.exec(location.hash)?.[1];if(fromLink)store.set(fromLink);
  const full=fromLink||store.get(),[id='',secret='']=full.split('.');
  // The key stays in the address: an iPad saves the address when the page is added to the Home Screen.
  if(full&&!fromLink)history.replaceState(null,'','#k='+full);
  const ua=navigator.userAgent,app=/AsterionApp/.test(ua),ipad=/iPad|iPhone/.test(ua)||(/Macintosh/.test(ua)&&navigator.maxTouchPoints>1),android=/Android/.test(ua),standalone=navigator.standalone===true||app;
  const name=app?(/AsterionApp\/[\d.]+ \(([^)]{1,40})\)/.exec(ua)?.[1]||'Tablette Android'):ipad?(/iPhone/.test(ua)?'iPhone':'iPad'):android?'Navigateur Android':'Navigateur';

  let box;function show(title,build){box?.remove();box=document.createElement('div');box.className='t-box';const c=document.createElement('div'),h=document.createElement('h1');h.textContent=title;c.append(h);build(c);box.append(c);document.body.append(box);}
  const p=(c,t)=>{const e=document.createElement('p');e.textContent=t;c.append(e);},link=(c,t,href,main)=>{const e=document.createElement('a');e.textContent=t;e.href=href;e.className=main?'main':'';c.append(e);return e;},close=(c,t)=>{const e=document.createElement('button');e.textContent=t;e.onclick=()=>{box.remove();box=null;try{sessionStorage.setItem('asterion-skip','1');}catch{}};c.append(e);};
  const steps=(c,list)=>{const o=document.createElement('ol');for(const t of list){const l=document.createElement('li');l.textContent=t;o.append(l);}c.append(o);};
  function refused(){show('Tablette non reconnue',c=>{p(c,'Le lien a expiré ou cette tablette a été retirée.');steps(c,['Sur le PC, ouvre Asterion puis « Connecter une tablette ».','Scanne le nouveau QR code avec l’appareil photo de la tablette.']);});}
  function welcome(){
    let skip=false;try{skip=sessionStorage.getItem('asterion-skip')==='1';}catch{}
    if(standalone||skip||!full)return;
    if(android)show('Asterion sur ta tablette',c=>{steps(c,['Installe l’application. Android demande une autorisation la première fois : c’est normal, elle ne vient pas du Play Store.','Reviens ici et ouvre Asterion.']);link(c,'1. INSTALLER L’APPLICATION','/asterion-edge-tablette.apk',true);link(c,'2. OUVRIR ASTERION','intent://'+location.host+'/#Intent;scheme=asterion;package=fr.asterion.edge;S.k='+full+';end');close(c,'Continuer dans le navigateur');});
    else if(ipad)show('Asterion sur ton iPad',c=>{steps(c,['Ouvre cette page dans Safari.','Touche le bouton Partager (le carré avec une flèche).','Choisis « Sur l’écran d’accueil », puis Ajouter.','Ouvre Asterion depuis l’écran d’accueil : il s’affiche en plein écran.']);close(c,'Continuer dans le navigateur');});
  }
  return{id,name,full,proof:nonce=>hmac(secret,nonce),hmac,refused,welcome,connected(){if(box?.dataset.kind==='refused'){box.remove();box=null;}}};
})();
