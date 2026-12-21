'use strict';
// Cockpit screens. Shows only what the Companion sends; every game action starts from a finger on a button.
window.AsterionCockpit=(link)=>{
  const I={ship:'M12 1 15 8 15 13 21 19 16 18 14 22 12 19 10 22 8 18 3 19 9 13 9 8Z M12 5V16',gear:'M9 2H15M12 2V14M9 8H15M12 13 5 21H19Z M8 18H16',vtol:'M3 15 7 8 12 13 17 8 21 15 M4 5H8M16 5H20',doors:'M4 3H20V21H4Z M12 3V21 M9 11V14M15 11V14',lockd:'M5 11H19V21H5Z M8 11V7A4 4 0 0 1 16 7V11M12 15V17',lights:'M3 10 8 7V17L3 14Z M10 9H14V15H10 M17 6 20 3M17 12H23M17 18 20 21',master:'M3 12 8 7 13 12 8 17Z M15 12H23 M19 8V16',brake:'M4 9 12 3 20 9 12 15Z M5 15 12 21 19 15',dec:'M3 12H9M15 12H21M9 7V17M15 7V17',g:'M3 12H7L9 7 13 17 15 12H21',lim:'M3 12A9 9 0 1 0 21 12A9 9 0 1 0 3 12M12 12 16 8M8 16H16',esp:'M12 3V21M5 8 12 3 19 8M7 14H17',grav:'M12 3V15M7 10 12 15 17 10M4 20H20',prox:'M3 13A9 9 0 0 1 21 13M7 13A5 5 0 0 1 17 13M12 13V21',atc:'M5 5A10 10 0 0 0 5 19M19 5A10 10 0 0 1 19 19M8.5 8.5A5 5 0 0 0 8.5 15.5M15.5 8.5A5 5 0 0 1 15.5 15.5M12 12H12.01',eye:'M2 12C5 6 19 6 22 12C19 18 5 18 2 12ZM12 9A3 3 0 1 0 12 15A3 3 0 1 0 12 9',cam:'M3 7H8L10 4H15L17 7H21V20H3Z M16 13A4 4 0 1 0 8 13A4 4 0 1 0 16 13',map:'M12 2 14 9 21 12 14 14 12 22 10 14 2 12 10 9Z',mobi:'M3 7H21V17H3Z M6 4H18M6 20H18',weap:'M6 4V15M12 3V15M18 4V15M5 19H7M11 19H13M17 19H19',eng:'M5 9 12 2 19 9 15 9 12 20 9 9Z',sh:'M12 2 21 6 19 15 12 22 5 15 3 6Z',cool:'M12 2V22M3.3 7L20.7 17M3.3 17L20.7 7',pwr:'M12 2V11 M7 5A9 9 0 1 0 17 5',up:'M5 14 12 7 19 14 M5 19 12 12 19 19',dn:'M5 5 12 12 19 5 M5 10 12 17 19 10',lock:'M4 9V4H9M15 4H20V9M20 15V20H15M9 20H4V15 M8 8 16 16M16 8 8 16',dia:'M12 2 22 12 12 22 2 12Z M12 8 16 12 12 16 8 12Z',pin:'M3 8V3H8M16 3H21V8M21 16V21H16M8 21H3V16 M16 12A4 4 0 1 0 8 12A4 4 0 1 0 16 12',mis:'M5 19 17 5 21 3 19 8 8 20Z M10 12 4 11 2 15 7 16 M12 14 13 21 17 19 16 10',decoy:'M12 3V9M12 9 6 15M12 9 18 15M6 15V21M18 15V21M12 9V21',noise:'M3 12Q6 5 9 12T15 12T21 12M3 18Q6 13 9 18T15 18T21 18',scan:'M12 12 19 5M3 12A9 9 0 1 0 12 3M7 12A5 5 0 1 0 12 7',ping:'M2 9Q12 -2 22 9M5 12Q12 4 19 12M8 15Q12 10 16 15M11 19H13',mod:'M4 4H20V20H4Z M9 9H15V15H9Z',helm:'M4 13V10A8 8 0 0 1 20 10V16L16 21H8L4 16Z M5 10H19L17 15H7Z',heal:'M9 3H15V9H21V15H15V21H9V15H3V9H9Z',emo:'M12 2A3 3 0 1 0 12 8A3 3 0 1 0 12 2 M12 8V17M5 11 12 13 20 5M12 17 7 23M12 17 17 23',tool:'M14.5 6.5A4.5 4.5 0 0 0 8.6 12L3 17.6 6.4 21 12 15.4A4.5 4.5 0 0 0 17.5 9.5L14.8 12.2 11.8 9.2Z',eject:'M5 18 10 6 16 6 13 15 19 18 M11 2H17 M4 22H20',skull:'M4 10A8 8 0 0 1 20 10V15L16 17V21H8V17L4 15Z M7 10H10V13H7Z M14 10H17V13H14Z M12 16V19',set:'M4 7H20M4 12H20M4 17H20M8 5V9M15 10V14M10 15V19',
    // Own symbols for the three seeker types; no game artwork.
    ir:'M12 2C13 7 18 9 18 15A6 6 0 0 1 6 15C6 12 8 11 8.5 8 10 9 10.5 10 10.5 11.5 12 9 12.5 6 12 2Z',em:'M13 2 5 14H11L10 22 19 9H13Z',cs:'M12 3 21 8V16L12 21 3 16V8Z M3 8 12 13 21 8M12 13V21'};
  const NS='http://www.w3.org/2000/svg';
  const el=(tag,cls,text)=>{const e=document.createElement(tag);if(cls)e.className=cls;if(text!=null)e.textContent=text;return e;};
  const add=(p,...c)=>{p.append(...c);return p;};
  const ic=(name,size=40)=>{const s=document.createElementNS(NS,'svg');s.setAttribute('class','ic');s.setAttribute('viewBox','0 0 24 24');s.setAttribute('width',size);s.setAttribute('height',size);s.setAttribute('aria-hidden','true');const p=document.createElementNS(NS,'path');p.setAttribute('d',I[name]||I.dia);s.append(p);return s;};
  // Screens are built once; afterwards only changed values touch the page, so a button never moves under a finger.
  let live=[];const on=fn=>live.push(fn);
  const text=(e,v)=>{v=v==null?'—':String(v);if(e.textContent!==v)e.textContent=v;};
  const cls=(e,v)=>{if(e.className!==v)e.className=v;};
  const hide=(e,v)=>{if(e.hidden!==v){e.hidden=v;e.style.display=v?'none':'';}};
  const pct=v=>v==null?'—':Math.round(v*100)+' %';
  const num=v=>v==null?'—':Number(v).toLocaleString('fr-FR');
  const dist=m=>m==null?'—':m>=1e9?(m/1e9).toLocaleString('fr-FR',{maximumFractionDigits:1})+' Gm':m>=1e6?(m/1e6).toLocaleString('fr-FR',{maximumFractionDigits:1})+' Mm':m>=1e3?(m/1e3).toLocaleString('fr-FR',{maximumFractionDigits:1})+' km':Math.round(m)+' m';
  const clock=s=>s==null?'—':(s>=3600?Math.floor(s/3600)+':':'')+String(Math.floor(s/60)%60).padStart(2,'0')+':'+String(Math.floor(s%60)).padStart(2,'0');
  const pt=(cx,cy,r,a)=>{a=a*Math.PI/180;return (cx+r*Math.cos(a)).toFixed(1)+' '+(cy+r*Math.sin(a)).toFixed(1);};
  const arc=(cx,cy,r,a,b)=>'M'+pt(cx,cy,r,a)+'A'+r+' '+r+' 0 '+(b-a>180?1:0)+' 1 '+pt(cx,cy,r,b);
  const svg=(w,h)=>{const s=document.createElementNS(NS,'svg');s.setAttribute('viewBox',`0 0 ${w} ${h}`);s.setAttribute('width',w);s.setAttribute('height',h);s.setAttribute('aria-hidden','true');return s;};
  const path=(s,d,stroke,width,fill='none')=>{const p=document.createElementNS(NS,'path');if(d)p.setAttribute('d',d);p.setAttribute('fill',fill);p.style.stroke=stroke;p.setAttribute('stroke-width',width);s.append(p);return p;};

  const root=document.getElementById('stage');
  let d={link:'Off'},state=null,connected=false,page='vol',manual=false,suggested='',built='',icueFps=null;
  const act=id=>(state?.actions||[]).find(a=>a.id===id);
  const bound=id=>connected&&(state?.simulation||!!act(id)?.bound);
  const key=id=>{const a=act(id);return !a||!a.input?'':a.input.replace(/^(kb1|mo1)_/i,'').replace('mouse','souris ').toUpperCase();};

  // Orders leave one after the other, so quick taps on + are all counted.
  let chain=Promise.resolve(),waiting=0;
  function press(id,button){
    const a=act(id);
    if(!connected){toast('Companion déconnecté.');return;}
    const noKey=!state?.simulation&&!a?.input&&state?.keys?.ready&&state.keys.missing>0;
    if(!state?.simulation&&!a?.bound){if(noKey){keysOpen=true;refresh();}else noBinding();return;}    if(waiting>=8)return;waiting++;
    chain=chain.then(()=>link.send('action',id)).then(()=>{if(button){button.classList.add('sent');setTimeout(()=>button.classList.remove('sent'),200);}}).catch(e=>{if(noKey){keysOpen=true;refresh();}else toast(e.message);}).finally(()=>waiting--);
  }
  let toastTimer;function toast(t){const e=root.querySelector('.c-toast');if(!e)return;e.textContent=t;e.classList.add('show');clearTimeout(toastTimer);toastTimer=setTimeout(()=>e.classList.remove('show'),2600);}

  // id, label, icon, [text on, text off], warn when on, invert
  const T={doors:['Portes','doors',['OUVERTES','FERMÉES'],1],doorlocks:['Verrous','lockd',['VERROUILLÉ','DÉVERROUILLÉ']],lights:['Lumières','lights',['ALLUMÉES','ÉTEINTES']],lightamp:['Vision nuit','eye',['ACTIVE','COUPÉE']],gear:['Train','gear',['SORTI','RENTRÉ'],1],master:['Mode','master',['NAV','SCM']],vtol:['VTOL','vtol',['DÉPLOYÉ','RENTRÉ'],1],decoupled:['Couplage','dec',['DÉCOUPLÉ','COUPLÉ'],1],gsafe:['G-Safe','g',['ACTIF','COUPÉ']],esp:['ESP','esp',['ACTIF','COUPÉ']],limiter:['Limiteur','lim',['ACTIF','COUPÉ']],gravity:['Gravité','grav',['ACTIF','COUPÉ']],proximity:['Proximité','prox',['ACTIF','COUPÉ']],gimbal:['Cardans','pin',['BLOQUÉS','LIBRES']],weapons:['Armes','weap',['ALLUMÉES','COUPÉES']],engines:['Moteurs','eng',['ALLUMÉS','COUPÉS']],shields:['Boucliers','sh',['ALLUMÉS','COUPÉS']],
    landing:['ATC','atc'],startup:['Démarrage','ship'],scan:['Scan','scan',['ACTIF','INACTIF']],ping:['Ping','ping'],camera:['Caméra','cam'],starmap:['Carte','map'],mobiglas:['mobiGlas','mobi'],brake:['Frein spatial','brake'],helmet:['Casque','helm'],flashlight:['Lampe torche','lights'],inventory:['Inventaire','mod'],helmetstow:['Casque à la ceinture','helm'],wipe:['Essuyer visière','eye'],repair:['Réparer tout','tool'],shieldsMax:['Boucliers max','sh'],attacker:['Attaquant','dia'],hostile:['Hostile suivant','dia'],lock:['Verrouiller','lock'],
    miningmode:['Mode minage','mod',['ACTIF','INACTIF']],jettison:['Larguer volatil','dn'],panic:['Tir panique','decoy'],autoland:['Atterrissage auto','gear'],cargo:['Charger cargo','dn'],dock:['Amarrage','dec'],portlocks:['Verrous des ports','lockd'],hail:['Contacter cible','atc'],transform:['Configuration','vtol',['DÉPLOYÉE','REPLIÉE']],miningmodule1:['Module 1','mod'],miningmodule2:['Module 2','mod'],miningmodule3:['Module 3','mod'],
    salvagemode:['Mode salvage','mod',['ACTIF','INACTIF']],salvagesizeUp:['Écart +','up'],salvagesizeDown:['Écart −','dn'],salvageleft:['Tête gauche','dia'],salvageright:['Tête droite','dia'],salvagefocus:['Raclage','dia'],salvagefracture:['Fracture','mis'],salvagedisintegrate:['Désintégrer','scan'],
    salute:['Salut','emo'],wave:['Signe','emo'],greet:['Bonjour','emo'],agree:['Accord','emo'],clap:['Applaudir','emo'],laugh:['Rire','emo'],point:['Pointer','emo'],come:['Venir','emo']};
  const GRIDS={vol:[4,['doors','doorlocks','lights','lightamp','gear','master','landing','startup','decoy','noise','decoupled','vtol']],
    plus:[6,['gsafe','esp','limiter','gravity','proximity','gimbal','autoland','cargo','dock','portlocks','hail','brake','scan','ping','camera','starmap','mobiglas','transform']],
    minage:[4,['miningmode','miningmodule1','miningmodule2','miningmodule3','jettison','scan','ping','lights']],
    salvage:[3,['salvagemode','salvagefocus','salvagefracture','salvagedisintegrate','scan','lights']],
    pied:[5,['helmet','helmetstow','wipe','flashlight','inventory','mobiglas','starmap','salute','wave','greet','agree','clap','laugh','point','come']]};
  const NAMES={vol:'VOL',combat:'COMBAT',composants:'COMPOSANTS',missions:'MISSIONS',minage:'MINAGE',salvage:'SALVAGE',plus:'PILOTAGE',pied:'À PIED',vaisseau:'MON VAISSEAU'};
  const SHIP=['vol','combat','composants','missions','minage','salvage','plus'],FOOT=['pied','vaisseau','missions'];

  function tile(id){
    if(id==='decoy'||id==='noise')return counter(id);
    const [label,icon,words,warn]=T[id];const b=el('button','c-tile');b.dataset.action=id;
    const st=el('span','st');add(b,add(el('span','top'),ic(icon),el('span','lb',label)),st);if(id==='jettison')holdable(b,id);else if(id==='ping'||id==='brake')chargeable(b,id);else b.onclick=()=>press(id,b);
    on(()=>{
      let v=d.states?.[id],mark='',known=typeof v==='boolean';
      if(words&&!known){const i=act(id)?.indicator;if(i&&typeof i.active==='boolean'){v=i.active;known=true;mark=i.source==='ESTIMATED'?' ≈':'';}}
      const ok=bound(id),moving=(d.moving||[]).includes(id);
      cls(b,'c-tile'+(known&&v?(warn?' wa':' on'):'')+(ok?'':' un')+(b.classList.contains('sent')?' sent':''));
      text(st,charging?.id===id?'MAINTENU '+((Date.now()-charging.from)/1000).toFixed(1).replace('.',',')+' s':(d.ignored||[]).includes(id)?'SANS EFFET EN JEU':moving?'EN COURS…':words&&known?(v?words[0]:words[1])+mark:!ok&&connected?'À LIER':words?'ÉTAT ?':['jettison','ping','brake'].includes(id)?'MAINTENIR':'');
      b.title=ok?(act(id)?.official?'Commande officielle Star Citizen':key(id)):'Aucune touche : appuie pour la configurer';
    });return b;
  }
  const nav=()=>d.states?.master===true;
  // Buttons that this ship cannot use are left out: side heads exist on the Vulture only, VTOL and configurations on some ships.
  const vulture=()=>/vulture/i.test(d.ship?.cls||'');
  function grid(){
    let [n,ids]=GRIDS[page];
    if(page==='vol'){if(nav())ids=ids.map(i=>({decoy:'starmap',noise:'camera'}[i]||i));if(d.hasVtol===false)ids=ids.map(i=>i==='vtol'?'autoland':i);}
    if(page==='plus'&&d.ship&&d.states?.transform==null)ids=ids.filter(i=>i!=='transform').concat(d.hasVtol===false?['lights']:['vtol']);
    if(page==='salvage'&&vulture()){n=5;ids=['salvagemode','salvagefocus','salvageleft','salvageright','scan','salvagefracture','salvagedisintegrate','salvagesizeUp','salvagesizeDown','lights'];}
    return [n,ids];
  }
  const threat=()=>(d.alerts||[]).some(a=>a.kind==='missile')||['minor','major'].includes(d.ship?.lamps?.misl);
  function counter(id){
    const decoy=id==='decoy';const b=el('button','c-tile');b.dataset.action=id;const st=el('span','st');const k=el('span','');
    const sub=el('span','sb');add(sub,ic(decoy?'ir':'em',22),el('span','',decoy?'Missiles IR':'Missiles EM'),k);
    add(b,add(el('span','top'),ic(id,44),el('span','lb',decoy?'Leurre':'Brouilleur'),sub),st);if(decoy)chargeable(b,id);else b.onclick=()=>press(id,b);
    on(()=>{const n=d.ship?.[decoy?'decoys':'noises'],hot=threat();cls(b,'c-tile'+(hot?' al glow':'')+(bound(id)?'':' un')+(b.classList.contains('sent')?' sent':''));text(st,charging?.id===id?'CHARGE '+((Date.now()-charging.from)/1000).toFixed(1).replace('.',',')+' s':n==null?(bound(id)?'':'À LIER'):n+(n>1?' RESTANTS':' RESTANT'));const kk=key(id);text(k,kk?'· '+kk:'');});return b;
  }
  // The game loads several decoys while its key is held and fires them on release: the key follows the finger.
  let charging=null;
  function chargeable(b,id){
    const p=el('span','progress load');b.append(p);b.oncontextmenu=e=>e.preventDefault();
    b.onpointerdown=e=>{
      if(charging||e.button>0)return;if(!bound(id)){press(id,b);return;}
      const c=charging={id,from:Date.now(),done:false};try{b.setPointerCapture(e.pointerId);}catch{}
      const before=d.ship?.decoys;b.classList.add('loading');const draw=setInterval(()=>{p.style.width=Math.min(100,(Date.now()-c.from)/50)+'%';refresh();},60);
      const started=chain.then(()=>{const r=link.send('charge',id,8000);if(c.done)link.raw({type:'chargeEnd'});c.sent=true;return r;});chain=started.catch(()=>{});
      started.then(()=>setTimeout(()=>{const n=before-d.ship?.decoys;if(id==='decoy'&&n>0)toast(n+(n>1?' leurres lancés':' leurre lancé'));},900)).catch(x=>toast(x.message)).finally(()=>{c.done=true;clearInterval(draw);p.style.width='0';b.classList.remove('loading');if(charging===c)charging=null;refresh();});
    };
    b.onpointerup=b.onpointercancel=b.onlostpointercapture=endCharge;
  }
  function endCharge(){const c=charging;if(!c||c.done)return;c.done=true;if(c.sent)link.raw({type:'chargeEnd'});}
  addEventListener('blur',endCharge);document.addEventListener('visibilitychange',()=>{if(document.hidden)endCharge();});
  const small=(id,label,c='c-b')=>{const b=el('button',c,label);b.dataset.action=id;b.onclick=()=>press(id,b);on(()=>{b.classList.toggle('un',!bound(id));});return b;};
  function bar(label,get,low=.25,crit=.1){const e=el('div','c-bar'),v=el('span','c-n'),i=el('i');add(e,add(el('div'),el('span','c-k',label),v),add(el('div','t'),i));on(()=>{const x=get();text(v,pct(x));i.style.transform=`scaleX(${x??0})`;cls(e,'c-bar'+(x==null?'':x<=crit?' crit':x<=low?' low':''));});return e;}
  function cell(label,get){const e=el('div','c-cell'),b=el('b');add(e,el('span','c-k',label),b);on(()=>{const [v,c]=[].concat(get());text(b,v);cls(e,'c-cell '+(c||''));});return e;}
  function dial(get,unit,value,color='var(--accent)'){const e=el('div','c-dial'),s=svg(300,250);path(s,arc(150,134,118,160,380),'color-mix(in srgb,var(--accent) 12%,#0a1c25)',18);const p=path(s,'',color,18);const n=el('div','c-n');add(e,s,add(el('div','v'),n,el('div','c-k',unit)));let last=-1;on(()=>{const x=Math.max(0,Math.min(1,get()??0));if(Math.abs(x-last)>.002){last=x;p.setAttribute('d',x>.004?arc(150,134,118,160,160+220*x):'');}text(n,value());});return e;}
  const sub=list=>{const e=el('div','c-sub');for(const [k,get] of list){const v=el('span','c-n');add(e,add(el('div'),el('span','c-k',k),v));on(()=>text(v,get()));}return e;};
  function ring(){
    const e=el('div','c-ring'),s=svg(320,336),arcs=el('div'),hull=el('span','c-n');add(e,s);
    const g=document.createElementNS(NS,'g');s.append(g);
    const body=path(s,'M160 82 174 130 178 160 236 206 230 222 180 208 176 236 160 246 144 236 140 208 90 222 84 206 142 160 146 130Z','var(--ok)',3,'rgba(0,0,0,.3)');
    add(e,arcs,add(el('div','hull'),hull,el('span','c-k','Vaisseau')));let count=-1,parts=[];
    // 3D hologram of the ship when the screen can draw it; otherwise the flat outline above stays.
    const holo=window.AsterionHologram?.create(e);if(holo){e.classList.add('holo');body.style.display='none';}
    on(()=>{
      const f=d.ship?.faces||[];
      if(f.length!==count){count=f.length;g.replaceChildren();arcs.replaceChildren();const mid=count===1?[270]:count===2?[270,90]:[270,90,180,0],half=count===1?178:count===2?80:38;
        const pos=count===1?['left:0;width:320px;top:44px;text-align:center']:['left:0;width:320px;top:44px;text-align:center','left:0;width:320px;top:262px;text-align:center','left:44px;top:140px','right:44px;top:140px'];
        parts=f.slice(0,4).map((_,i)=>{const p=document.createElementNS(NS,'path');p.setAttribute('d',arc(160,168,148,mid[i]-half,mid[i]+half));p.setAttribute('fill','none');p.setAttribute('stroke-width',16);g.append(p);const t=el('div','c-n f');t.style.cssText=pos[i];arcs.append(t);return [p,t];});}
      const off=d.states?.shields===false;
      parts.forEach(([p,t],i)=>{const x=f[i],c=off?'#3a5563':x<.25?'var(--bad)':x<.5?'var(--wa)':'var(--accent)';if(p.style.stroke!==c)p.style.stroke=c;p.setAttribute('class',!off&&x<=.1?'blink':'');text(t,Math.round(x*100));});
      holo?.update(d);
      const h=d.ship?.health;body.style.stroke=h==null?'var(--mut)':h<.4?'var(--bad)':h<.9?'var(--wa)':'var(--ok)';text(hull,pct(h));
    });return e;
  }
  const yes=(id,a,b,ca,cb)=>()=>{const v=d.states?.[id];return v==null?['—']:v?[a,ca]:[b,cb];};
  function shipPanel(){
    const p=el('section','c-panel c-left');const combat=page==='combat'&&fitted==='wide';
    const sp=add(dial(()=>d.ship&&d.ship.peak>0?d.ship.speed/d.ship.peak:0,'m/s',()=>d.ship?num(d.ship.speed):'—'),sub([['G',()=>d.ship?.g==null?'—':num(d.ship.g)],['Altitude',()=>dist(d.ship?.altitude)],['Cap',()=>d.ship?Math.round(d.ship.heading)+'°':'—']]));sp.classList.add('c-speed');
    const right=el('div','c-bars');
    if(combat){const v=el('span','c-n');v.style.cssText='font-size:60px;line-height:1.05';on(()=>text(v,d.ship?num(d.ship.speed):'—'));add(right,add(el('div'),el('div','c-k','Vitesse m/s'),v));}
    add(right,bar('Hydrogène',()=>d.ship?.hydrogen),bar('Quantum',()=>d.ship?.quantumFuel),bar('Boost',()=>d.ship?.boost,.3,.1));
    const ammo=el('div','c-cells c-tight');add(ammo,cell('Leurres',()=>d.ship?.decoys),cell('Brouill.',()=>d.ship?.noises),cell('Armes',()=>{const w=d.ship?.weapons;if(!w)return '—';const n=w.filter(x=>x.state==='ready').length;return [n+'/'+w.length,n<w.length?'wa':''];}));
    if(!combat)add(right,ammo);
    const strip=el('div','c-cells');
    const mode=cell('Mode',()=>[d.states?.master==null?'—':d.states.master?'NAV':'SCM','ac']),doors=cell('Portes',yes('doors','Ouvertes','Fermées','wa','ok')),locks=cell('Verrous',yes('doorlocks','Verrouillé','Ouverts','ok','wa')),gear=cell('Train',yes('gear','Sorti','Rentré','wa','ok'));
    add(strip,mode,gear,doors,locks);if(!combat)add(strip,cell('Lumières',yes('lights','Allumées','Éteintes')),cell('Sol à',()=>d.ship?.landed?['Posé','ok']:d.ship?.altitude==null?'—':dist(d.ship.radar)));
    add(p,add(el('div','c-full'),sp,ring(),right));
    if(combat)add(p,add(el('div','c-cells'),cell('G',()=>d.ship?.g==null?'—':num(d.ship.g)),cell('Altitude',()=>dist(d.ship?.altitude)),cell('Lumières',yes('lights','Allumées','Éteintes')),cell('CrimeStat',()=>[d.crime,d.crime>0?'wa':'ok'])));
    const lamps=el('div','c-lamps');for(const id of ['pwr','wpn','thr','shld','cool','qdrv','radr','prox','hit','misl']){const l=el('div','',id.toUpperCase());on(()=>{const v=d.ship?.lamps?.[id]||'unknown';cls(l,v+(v==='major'?' blink':''));});lamps.append(l);}
    return add(p,strip,lamps);
  }
  function footPanel(){
    const p=el('section','c-panel c-left c-foot');const g=el('div','c-full');g.style.gridTemplateColumns='210px 300px minmax(0,1fr)';g.style.gap='24px';
    // Player hologram, with the injuries Game.log reports (tier 1 to 3 per limb).
    const pilot=el('div','c-pilot'),tags=el('div','c-inj');pilot.append(tags);const holo=window.AsterionHologram?.create(pilot,'body');
    const LIMB={head:'Tête',torso:'Torse',leftArm:'Bras G.',rightArm:'Bras D.',leftLeg:'Jambe G.',rightLeg:'Jambe D.'};let injKey='';
    on(()=>{holo?.update(d);const inj=d.kit?.injuries||{},k=JSON.stringify(inj);if(k!==injKey){injKey=k;tags.replaceChildren(...Object.entries(inj).map(([part,t])=>el('span','t'+t,'T'+t+' '+(LIMB[part]||part))));}});
    g.append(pilot);
const w=el('div','c-warn');on(()=>{const e=air();cls(w,'c-warn'+(e.level?' '+e.level:''));text(w,e.text);});
    add(g,add(dial(()=>d.body?.health,'Santé %',()=>d.body?.health==null?'—':Math.round(d.body.health*100),'var(--ok)'),sub([['Pouls',()=>d.body?.pulse?d.body.pulse+' bpm':'—'],['Corps',()=>d.body?.temperature==null?'—':num(d.body.temperature)+' °C']])),
      add(el('div','c-bars'),bar('Oxygène',()=>d.body?.oxygen,.3,.2),bar('Faim',()=>d.body?.hunger,.25,.1),bar('Soif',()=>d.body?.thirst,.25,.1),w));
    const s=el('div','c-cells');s.style.gridTemplateColumns='1.65fr .95fr .9fr 1fr 1fr .95fr';add(s,cell('Temp. ambiante',()=>d.body?.outside==null?'—':[num(d.body.outside)+' °C',d.body.outside<-20||d.body.outside>45?'wa':'']),cell('Pression',()=>d.body?num(d.body.pressure)+' atm':'—'),cell('Gravité',()=>d.body?num(d.body.gravity)+' G':'—'),cell('Radiation',()=>d.body?.radiation==null?'—':d.body.radiation>0?[num(d.body.radiation),'wa']:'Aucune'),cell('Armistice',()=>d.armistice==null?'—':d.armistice?['Oui','ok']:'Non'),cell('CrimeStat',()=>[d.crime,d.crime>0?'wa':'ok']));
    const kit=el('div','c-cells');kit.style.gridTemplateColumns='1fr 1.3fr 1fr 1.3fr';const list=a=>a?.length?a.join(' · '):'—';
    add(kit,cell('En main',()=>d.kit?.hand||'—'),cell('Armes',()=>list(d.kit?.primary)),cell('Arme de poing',()=>d.kit?.sidearm||'—'),cell('Outils',()=>list(d.kit?.utility)));
    return add(p,g,s,kit);
  }
  const HELP={Off:['Star Citizen n’est pas lancé','Lance le jeu : le cockpit se remplira tout seul.'],Waiting:['J’attends les données du jeu',null],NoPassphrase:['Télémétrie pas encore activée','Déjà fait ? Ferme bien les options du jeu pour qu’il enregistre, ou relance-le.'],NoFolder:['Dossier de Star Citizen introuvable','Sur le PC, ouvre Asterion près de l’horloge > Parcourir…, choisis ton dossier StarCitizen (celui qui contient LIVE), puis Appliquer.'],Rejected:['Passphrase refusée par le jeu','Elle a changé ou le profil n’est pas à jour. Ouvre puis ferme les options du jeu, ou clique sur « Regenerate » dans les options de télémétrie.'],Stale:['Plus de données du jeu','Le jeu charge ou ne répond plus. Les anciennes valeurs sont masquées exprès.'],Live:['Connecté','En attente de ton personnage.']};
  function helpPanel(){
    const p=el('section','c-panel c-left'),h=el('div','c-help'),b=el('b'),t=el('div'),o=el('ol');for(const s of ['Dans le jeu : Options > Comms, FOIP, VR & Head Tracking, tout en bas.','Mets « Game Telemetry » sur Yes.','Mets « Game Telemetry Actions » sur Yes pour les boutons.'])o.append(el('li','',s));
    add(h,b,t,o,el('small','','Les boutons à touche clavier marchent quand même. La passphrase est lue toute seule dans ton profil du jeu et reste sur ce PC.'));
    on(()=>{const x=connected?HELP[d.link]||HELP.Waiting:['Companion déconnecté',''+(window.AsterionTablet?'Vérifie qu’Asterion est lancé sur ton PC et que la tablette est sur le même Wi-Fi.':'Lance SC-Xeneon-Companion sur ce PC.')+''];text(b,x[0]);text(t,x[1]||'');hide(t,!x[1]);hide(o,!connected||!['Waiting','NoPassphrase'].includes(d.link));});
    return add(p,h);
  }
  const PW=[['weapons','Armes','weap'],['engines','Moteurs','eng'],['shields','Boucliers','sh'],['coolers','Refroid.','cool']];
  const gap=()=>{const g=el('div','c-b s');g.style.visibility='hidden';return g;};
  // Real on/off state of a group, as the game sends it; a tap switches it. Pip counts are not sent by the game, so none is shown.
  function onoff(id,label){const b=small(id,'','c-sw');b.setAttribute('aria-label',label+' : allumer ou éteindre');on(()=>{const v=d.states?.[id];text(b,v==null?'—':v?'ALLUMÉ':'ÉTEINT');b.classList.toggle('on',v===true);b.classList.toggle('off',v===false);});return b;}
  const RO={Radar:['ping','radr','radr'],Quantum:['map','qdrv',null],Survie:['heal',null,'life'],'Générateur':['pwr','pwr','pwr']};
  function readout(label){const [,lamp,pow]=RO[label],v=el('b','st'),box=el('div','c-rd');box.dataset.readout=label;
    on(()=>{const x=sysState(lamp,pow);cls(v,'st '+({ok:'lit',lit:'lit',travel:'lit',minor:'off',major:'bad',off:'off'}[x]||''));text(v,{ok:label==='Quantum'?'OK':'ALLUMÉ',travel:'ACTIF',lit:'ALLUMÉ',minor:'ALERTE',major:'PANNE',off:'ÉTEINT'}[x]||'—');});
    return add(box,el('span','c-k',label),v);}
  function powerPanel(){
    const strip=fitted!=='wide';
    const p=el('div','c-pow'),row=el('div','c-cols');
    for(const [id,label,icon] of PW){
      const cool=id==='coolers',plus=small(id+'Up','+'),minus=small(id+'Down','−');plus.setAttribute('aria-label',label+' plus');minus.setAttribute('aria-label',label+' moins');
      let top;if(cool){top=el('div','c-sw');on(()=>{const v=d.states?.coolers;text(top,v==null?'—':v?'ALLUMÉ':'ÉTEINT');top.classList.toggle('lit',v===true);top.classList.toggle('off',v===false);});}else top=onoff(id,label);
      row.append(add(el('div','c-col'),add(el('div','c-pt'),ic(icon,34),el('span','',label)),top,...(strip?[add(el('div','c-pm'),minus,plus)]:[plus,minus]),cool?gap():small(id+'Max','MAX','c-b s')));
    }
    // The game has no command for these: their state only, always in full view, and not shaped like a button.
    const ro=el('div','c-ros');for(const label of Object.keys(RO))ro.append(readout(label));
    return add(p,add(el('div','hd'),el('span','c-h','Puissance')),row,ro,small('balance','ÉQUILIBRER','c-b s'));
  }
  const WORD={ok:'OK',minor:'À VÉRIFIER',major:'CRITIQUE',off:'ÉTEINT',unknown:'—',lit:'ALLUMÉ',travel:'EN VOYAGE'};
  function sysState(lamp,pow){const on_=pow?d.powered?.[pow]:null;let v=lamp?d.ship?.lamps?.[lamp]||'unknown':on_==null?'unknown':on_?'lit':'off';return on_===false&&v!=='major'?'off':v;}
  function sysRow(label,icon,lamp,pow,sw){
    const r=el('div','r'),e=el('em'),n=el('small');add(r,ic(icon,28),add(el('div','nm'),el('span','',label),n),e);
    if(sw&&page==='composants'){const b=small(sw,'','c-b s sw');r.append(b);on(()=>{const v=d.states?.[sw];hide(b,v==null);text(b,v?'COUPER':'ALLUMER');b.setAttribute('aria-label',(v?'Couper : ':'Allumer : ')+label);});}
    on(()=>{let v=sysState(lamp,pow);if(sw&&d.states?.[sw]===false&&v!=='major')v='off';const note=lamp&&(v==='minor'||v==='major'||v==='travel')?d.ship?.notes?.[lamp]:v==='off'&&!sw?'S’allume sur les écrans du vaisseau, dans le jeu':'';cls(r,'r '+v);text(e,WORD[v]);text(n,note||'');hide(n,!note);});return r;}
  const SYS=[['Générateur','pwr','pwr','pwr'],['Boucliers','sh','shld',null,'shields'],['Armes','weap','wpn',null,'weapons'],['Moteurs','eng','thr',null,'engines'],['Refroidissement','cool','cool','cool'],['Radar','ping','radr','radr'],['Moteur quantum','map','qdrv',null],['Survie','heal',null,'life']];
  function gunTitle(){const h=el('div','c-h');on(()=>text(h,'Mes armes'+(d.ship?.group?' · '+d.ship.group:'')));return h;}
  // The game sends each weapon's model, not where it is mounted: identical ones are counted together.
  function gunList(max){const list=el('div','c-sys');list.style.flex='1 1 0';let sig='';
    on(()=>{const g=d.ship?.weapons||[],k=JSON.stringify(g);if(k===sig)return;sig=k;list.replaceChildren();if(!g.length)list.append(add(el('div','r unknown'),el('span','','Aucune arme signalée')));
      const by=new Map();for(const x of g){const m=by.get(x.name)||{n:0,ready:0,blocked:0,off:0};m.n++;m[x.state]++;by.set(x.name,m);}
      for(const [name,m] of [...by].slice(0,max)){const c=m.off?'major':m.blocked?'minor':'ok',r=el('div','r '+c),one=m.n===1;r.style.maxHeight='62px';
        add(r,el('span','',name+(one?'':' ×'+m.n)),el('em','',m.off?(one?'SANS ÉNERGIE':m.off+' SANS ÉNERGIE'):m.blocked?(one?'BLOQUÉE':m.blocked+' BLOQUÉE'+(m.blocked>1?'S':'')):one?'PRÊTE':'PRÊTES'));list.append(r);}
      if(by.size>max)list.append(el('div','c-k',`+ ${by.size-max} autres modèles`));});return list;}
  function combatBody(){
    const b=el('div','c-body');const s=el('div','c-sys');s.style.cssText='flex:1 1 0;min-width:380px';s.append(el('div','c-h','Mes systèmes'));for(const x of SYS)s.append(sysRow(...x));
    const w=el('div','c-sys');w.style.cssText='width:420px;flex-shrink:0';add(w,gunTitle(),gunList(7));
    const t=el('div','c-pad');t.style.gridTemplateColumns='1fr 1fr';add(t,small('attacker','ATTAQUANT','c-b s'),small('hostile','HOSTILE SUIVANT','c-b s'));add(w,t);
    const c=el('div','c-grid');c.style.cssText='flex:0 0 250px';c.classList.add('c-cm');if(nav())add(c,tile('master'),tile('shieldsMax'));else add(c,tile('decoy'),tile('noise'),tile('panic'));
    return add(b,s,powerPanel(),w,c);
  }
  function partsBody(){
    const b=el('div','c-body'),s=el('div','c-sys');s.style.flex='1.15 1 0';s.append(el('div','c-h','Mes composants'));for(const x of [...SYS,['Gravité à bord','grav',null,'grav']])s.append(sysRow(...x));
    const w=el('div','c-sys');w.style.flex='1 1 0';add(w,gunTitle(),gunList(7));
    return add(b,s,w);
  }
  function missionsBody(){
    const b=el('div','c-body'),l=el('div','c-card'),r=el('div','c-sys');l.style.flex='1.1 1 0';r.style.flex='1 1 0';
    const t=el('b','t'),g=el('span','c-k'),o=el('div','o'),c=el('span','c-n'),bar_=el('div','c-bar'),i=el('i'),left=el('span','c-k');
    add(l,el('div','c-h','Mission suivie'),t,g,o,add(bar_,add(el('div'),el('span','c-k','Objectifs'),c),add(el('div','t'),i)),left);
    on(()=>{const m=d.contract;text(t,m?m.title:'Aucune mission suivie');text(g,m?.giver||'');text(o,m?m.objective||'':'Épingle une mission dans le mobiGlas : elle s’affichera ici en direct.');hide(bar_,!m);if(m){text(c,`${m.done}/${m.total}`);i.style.transform=`scaleX(${m.total?m.done/m.total:0})`;}const s=m?.endsAt?Math.max(0,(m.endsAt-Date.now())/1000):null;hide(left,s==null);if(s!=null)text(left,'Temps restant : '+clock(s));});
    const list=el('div','c-mis');add(r,el('div','c-h','Cette session'),list);let sig='';
    on(()=>{const m=d.missions||[],k=JSON.stringify(m);if(k===sig)return;sig=k;list.replaceChildren();if(!m.length)list.append(el('p','c-tip','Les missions acceptées depuis le lancement du jeu apparaîtront ici.'));for(const x of m){const e=el('div','m '+x.state);add(e,add(el('div'),el('b','',x.title),el('em','',{active:'EN COURS',done:'TERMINÉE',failed:'ÉCHOUÉE',dropped:'ANNULÉE'}[x.state])),el('span','',x.state==='active'?x.objective:''),el('small','',x.started?'Acceptée à '+x.started:''));list.append(e);}});
    return add(b,l,r);
  }
  function lastShipBody(){
    const b=el('div','c-body'),box=el('div','c-last');const none=el('p','c-tip'),head=el('div','c-stale');
    const left=el('div','c-bars');const s=()=>d.lastShip;add(left,bar('État du vaisseau',()=>s()?.health,.9,.4),bar('Bouclier le plus faible',()=>s()?.faces?.length?Math.min(...s().faces):null,.5,.1),bar('Hydrogène',()=>s()?.hydrogen),bar('Quantum',()=>s()?.quantumFuel));
    const g=el('div','c-sys');for(const [label,icon,get] of [['Alimentation','pwr',x=>x.powered==null?'unknown':x.powered?['ok','ALLUMÉ']:['off','ÉTEINT']],['Portes','doors',x=>x.doorsOpen==null?'unknown':x.doorsOpen?['minor','OUVERTES']:['ok','FERMÉES']],['Verrous','lockd',x=>x.doorsLocked==null?'unknown':x.doorsLocked?['ok','VERROUILLÉ']:['minor','OUVERTS']],['Lumières','lights',x=>x.lights?['lit','ALLUMÉES']:['off','ÉTEINTES']],['Lieu','map',x=>['lit',x.place||'—']],['Composants à voir','tool',x=>{const n=Object.entries(x.lamps||{}).filter(([k,v])=>!['prox','hit','misl'].includes(k)&&['minor','major'].includes(v)).length;return n?['minor',String(n)]:['ok','AUCUN'];}]]){const r=el('div','r'),e=el('em');add(r,ic(icon,28),el('span','',label),e);on(()=>{if(!s())return;const v=[].concat(get(s()));cls(r,'r '+v[0]);text(e,v[1]||'—');});g.append(r);}
    const body=add(el('div','c-two'),left,g);
    on(()=>{const x=s();hide(body,!x);hide(head,!x);hide(none,!!x);if(x){const min=Math.max(0,Math.round((Date.now()-x.at)/60000));text(head,`${x.name} · relevé ${min<1?'à l’instant':'il y a '+min+' min'}, quand tu as quitté les commandes`);}else text(none,'Aucun vaisseau relevé pour l’instant. Prends les commandes une fois : ses dernières valeurs resteront ici.');});
    return add(b,add(box,head,body,none,el('p','c-tip','Ce n’est pas du direct : Star Citizen n’envoie plus rien sur ton vaisseau dès que tu quittes le siège. Si on l’attaque pendant ton absence, tu ne le verras pas ici.')));
  }
  // What matters close to a rock, a wreck or the ground.
  function approach(){const c=el('div','c-cells c-app');add(c,cell('Sol à',()=>d.ship?.landed?['Posé','ok']:d.ship?.altitude==null?'—':dist(d.ship.radar)),cell('Montée / descente',()=>{const v=d.ship?.climb,low=d.ship?.altitude!=null&&d.ship.radar<300;return v==null?'—':[(v>0?'+':'')+num(v)+' m/s',low&&v<-15?'wa':''];}),cell('Vitesse',()=>d.ship?num(d.ship.speed)+' m/s':'—'),cell('Gravité locale',()=>d.body?num(d.body.gravity)+' G':'—'),cell('Dehors',()=>d.ship?.air==null?'—':d.ship.air>.001?'Atmosphère':'Vide'));return c;}
  function quantumBar(){const q=el('div','c-qt'),name=el('b'),eta=el('b','c-n'),m=el('b','c-n'),k=el('span','c-k');add(q,add(el('div','c-cell'),k,name),add(el('div','c-cell'),el('span','c-k','Arrivée dans'),eta),add(el('div','c-cell'),el('span','c-k','Distance restante'),m));
    on(()=>{const x=d.ship?.quantum,go=x?.state==='Traveling',al=x?.state==='Aligning'&&x.destination,cd=x?.state==='Cooldown';hide(q,!(go||al||cd));q.parentNode?.classList.toggle('short',!!(go||al||cd));if(!go&&!al&&!cd)return;text(k,cd?'Moteur quantum':go?'Voyage vers':'Alignement '+pct(x.calibration));text(name,cd?'Refroidissement':x.destination||'Destination inconnue');text(eta,clock(x.eta));text(m,dist(x.meters));});return q;}
  function holdable(b,id){const p=el('span','progress');b.append(p);b.onpointerdown=e=>{const a=act(id);if(!bound(id)){noBinding();return;}link.hold(e,a,b,p);};b.onpointerup=b.onpointercancel=b.onlostpointercapture=()=>link.cancelHold();b.oncontextmenu=e=>e.preventDefault();}
  function danger(id,label,icon){const b=el('button','c-dz');b.dataset.action=id;const l=el('span','lb',label);l.style.whiteSpace='pre-line';add(b,ic(icon,46),l,el('span','c-k','Maintenir'));holdable(b,id);
    if(id==='eject')on(()=>b.classList.toggle('glow',(d.alerts||[]).some(a=>a.kind==='hull')));return b;}
  // Surroundings of the player on foot. Two limits per value, so that a reading around the limit does not flicker.
  let hot=false,cold=false,rad=false,envKey='',envSince=0,envShown='';
  function air(){
    const b=d.body,t=b?.outside,r=b?.radiation;if(b){hot=t!=null&&t>=(hot?42:45);cold=t!=null&&t<=(cold?-17:-20);rad=r!=null&&r>0;}const high=b?.drunk||0;
    const dose=high>=3?'SURDOSE':high===2?'INTOXIQUÉ':'';const more=[dose,hot||cold?(hot?'CHALEUR ':'FROID ')+Math.round(t)+' °C':'',rad?'RADIATIONS':''].filter(Boolean),ok=b?.breathable;
    return{level:ok===false||high>=3?'crit':more.length?'bad':'',key:[ok,hot,cold,rad,dose].join(),text:[ok==null?'AIR : INCONNU':ok?'AIR RESPIRABLE':'AIR NON RESPIRABLE',...more].join(' · '),
      flash:high>=3?'SURDOSE : SOIGNE-TOI VITE':ok===false?['ATTENTION : AIR NON RESPIRABLE',...more].join(' · '):[ok?'AIR RESPIRABLE, MAIS ATTENTION':'ATTENTION',hot?'TEMPÉRATURE ÉLEVÉE ('+Math.round(t)+' °C)':cold?'FROID INTENSE ('+Math.round(t)+' °C)':'',rad?'RADIATIONS DÉTECTÉES':''].filter(Boolean).join(' : ').replace(' : RAD',' + RAD')};
  }
  function watchAir(){
    if(!d.body||d.ship){envShown='';envKey='';if(note?.env)note=null;return;}
    const e=air(),now=Date.now();if(e.key!==envKey){envKey=e.key;envSince=now;}
    if(now-envSince<1500||envShown===e.key)return;envShown=e.key;if(e.level)notify(e.flash,e.level,8000);else if(note?.env)note=null;if(note&&e.level)note.env=true;
  }
  // Short message in the top band: never over a button, a tap closes it.
  let note=null;function notify(message,level,ms,tap){note={message,level,until:Date.now()+ms,tap};}
  let keysTold=false,updateOpen=false,keysOpen=false;
  function watchKeys(){if(keysTold||state?.simulation||!d.body&&!d.ship||!state?.keys?.ready||!state.keys.missing)return;keysTold=true;notify('DERNIÈRE ÉTAPE : CHARGER LES TOUCHES · APPUIE ICI','bad',20000,()=>{keysOpen=true;refresh();});}
  function keysBox(parent){const box=el('div','c-alert keys');box.setAttribute('role','dialog');const tx=el('div','tx'),o=el('ol');
    for(const t of ['Dans le jeu : Options > Keybindings > Advanced Controls Customization > Control Profiles','Choisis « Asterion », coche le clavier, puis charge. À refaire quand Asterion a ajouté des touches'])o.append(el('li','',t));
    add(tx,el('b','','Profil de touches à charger dans le jeu'),o,el('span','dt','Tes touches actuelles sont gardées dedans, et une copie est sauvegardée. Si « Asterion » n’est pas dans la liste, relance le jeu.'));
    const c=el('button','c-act p','COMPRIS');c.onclick=()=>{keysOpen=false;refresh();};add(box,tx,c);on(()=>hide(box,!keysOpen));parent.append(box);}
  const install=()=>{updateOpen=true;refresh();link.send('installUpdate').catch(e=>toast(e.message));};
  function updateBox(parent){const box=el('div','c-alert keys');box.setAttribute('role','dialog');const tx=el('div','tx'),h=el('b'),t=el('span','dt');add(tx,h,t);
    const go=el('button','c-act p','METTRE À JOUR'),later=el('button','c-act','PLUS TARD');go.onclick=install;later.onclick=()=>{updateOpen=false;refresh();};add(box,tx,go,later);
    on(()=>{const u=state?.update||{};if(!u.available&&!u.step)updateOpen=false;hide(box,!updateOpen);text(h,u.step==='download'?'Téléchargement : '+u.percent+' %':u.step==='install'?'Installation…':'Asterion '+(u.latest||'')+' est disponible');
      text(t,u.step?'Le cockpit va se couper un instant, puis revenir tout seul.':u.error?u.error:'Tu as la '+(u.current||'')+'. Asterion télécharge la nouvelle version, l’installe et redémarre. Tes réglages sont gardés.');hide(go,!!u.step);hide(later,!!u.step);});parent.append(box);}
  // In NAV the ship cannot drop decoys: the missile is only announced, for five seconds. Back in SCM, the banner returns with the decoys.
  let navMissile=0;
  function navQuiet(){const m=(d.alerts||[]).some(a=>a.kind==='missile');if(!m||!nav()){navMissile=0;return false;}if(!navMissile)navMissile=Date.now();return Date.now()-navMissile>=5000;}
  function alertBox(parent){
    let sig='';on(()=>{
      const quiet=navQuiet(),a=(d.alerts||[]).find(x=>(page!=='combat'||x.kind==='body')&&!(quiet&&x.kind==='missile'));const k=a?(a.kind==='missile'?nav():'')+a.id+a.title+a.detail.replace(/\d+/g,''):'';
      const old=parent.querySelector(':scope > .c-alert:not(.keys)');if(k===sig){if(a&&old){const s=old.querySelector('.dt');if(s)text(s,a.detail);}return;}
      sig=k;extra=[];const from=live.length;old?.remove();if(!a)return;
      const box=el('div','c-alert '+a.kind);box.setAttribute('role','alert');const tx=el('div','tx');add(tx,el('b','blink',a.title));
      const go=(label,fn,p)=>{const b=el('button','c-act'+(p?' p':''),label);b.onclick=fn;return b;};
      const close=label=>go(label,()=>link.send('dismissAlert',a.id).catch(e=>toast(e.message)));const fight=(label,p,to='combat')=>go(label,()=>{if(a.kind==='system')link.send('dismissAlert',a.id).catch(()=>{});choose(to);},p);
      if(a.kind==='missile'&&nav()){box.classList.add('slim');tx.append(el('div','c-cs','Pas de leurre en mode NAV'));const hush=()=>{navMissile=1;refresh();};
        add(box,tx,go('PASSER EN MODE COMBAT',()=>{link.send('action','master').catch(e=>toast(e.message));hush();choose('combat');},1),go('FERMER',hush));}
      else if(a.kind==='missile'){tx.append(add(el('div','c-cs'),ic('cs',26),el('span','','Missile CS : aucun leurre sûr, esquive')),add(el('div','row'),fight('PASSER EN COMBAT'),close('FERMER')));
        for(const id of ['decoy','noise']){const b=tile(id);box.append(b);}box.prepend(tx);live.splice(from).forEach(f=>{f();extra.push(f);});}
      else{tx.append(el('span','dt',a.detail));box.append(tx);if(a.kind==='attack')box.append(fight('COMBAT',1),close('JE RESTE EN VOL'));else if(a.kind==='system')box.append(fight('VOIR MES COMPOSANTS',1,'composants'),close('FERMER'));else box.append(close('FERMER'));}
      parent.append(box);
    });
  }
  let extra=[];
  let setOpen=false,painting=false,journalAt='';
  function settings(open){setOpen=open;painting=false;journalAt='';built='';refresh();}
  // No key in the game for this order: the key profile explains how to add it.
  function noBinding(){if(state?.keys?.missing){keysOpen=true;refresh();}else toast('Aucune touche dans le jeu pour cette commande');}
  const THEMES=[['nebula','RSI','#00C8FA','#061019','#063044'],['tactical','Anvil','#B3C961','#07100D','#29351B'],['amber','Drake','#F4A449','#150D06','#42270C'],['solar','MISC','#E4CF39','#111205','#34330A'],['violet','Violet','#C669F0','#10061B','#321343'],['graphite','Graphite','#7FC8FF','#0C0F13','#151A20'],['minimal','Minimal','#A8C7E6','#0D1117','#141A20']];
  const hex=(h,s,l)=>{const a=s*Math.min(l,1-l),f=n=>{const k=(n+h/30)%12;return Math.round(255*(l-a*Math.max(-1,Math.min(k-3,9-k,1)))).toString(16).padStart(2,'0');};return'#'+f(0)+f(8)+f(4);};
  const hsl=c=>{const [r,g,b]=[1,3,5].map(i=>parseInt(c.slice(i,i+2),16)/255),M=Math.max(r,g,b),m=Math.min(r,g,b),d=M-m,l=(M+m)/2;return[d?(M===r?((g-b)/d+6)%6:M===g?(b-r)/d+2:(r-g)/d+4)*60:200,d?d/(1-Math.abs(2*l-1)):0,l];};
  // Drawn here rather than with the system colour window, which iCUE cannot open.
  function strip(label,get,paint,moved,done){
    const bar=el('div','s-bar'),knob=el('i');bar.append(knob);bar.setAttribute('role','slider');bar.setAttribute('aria-label',label);bar.tabIndex=0;let held=false;
    const place=()=>{const v=get();knob.style.left=v*100+'%';bar.setAttribute('aria-valuenow',Math.round(v*100));bar.style.background=paint();};
    const at=e=>{const b=bar.getBoundingClientRect();moved(Math.max(0,Math.min(1,(e.clientX-b.left)/b.width)));};
    bar.onpointerdown=e=>{e.preventDefault();held=true;painting=true;bar.setPointerCapture(e.pointerId);at(e);};bar.onpointermove=e=>{if(held)at(e);};bar.onpointerup=bar.onpointercancel=()=>{if(!held)return;held=false;done();};
    bar.onkeydown=e=>{const d={ArrowLeft:-.02,ArrowRight:.02}[e.key];if(d){painting=true;moved(Math.max(0,Math.min(1,get()+d)));done();}};
    on(place);return add(el('div','s-strip'),el('span','c-k',label),bar);
  }
  function settingsPage(){
    const main=el('main','c-main c-panel s-page'),ok=p=>p.catch(e=>toast(e.message)),sec=(area,title,...kids)=>{const x=el('section','s-sec');x.style.gridArea=area;return add(x,el('div','c-h',title),...kids);};
    const choice=(label,sub,get,go,sw)=>{const b=el('button','s-opt'+(sw?' sw':'')),t=add(el('span'),el('b','',label));if(sub)t.append(el('small','',sub));add(b,el('i'),t);b.onclick=()=>ok(go());on(()=>{const v=!!get();b.classList.toggle('on',v);b.setAttribute('aria-pressed',v);});return b;};
    // Colours: the whole screen changes under the finger, so it is its own preview.
    const a=()=>state?.appearance||{};let [h,s]=hsl(/^#[0-9a-f]{6}$/i.test(a().accent||'')?a().accent:'#00c8fa'),bg=hsl(/^#[0-9a-f]{6}$/i.test(a().background||'')?a().background:'#061019')[2]/.1;bg=Math.min(1,bg);
    const own=()=>({accent:hex(h,Math.min(1,s),.62),background:hex(h,s*.6,.015+.085*bg),panel:hex(h,s*.7,.05+.13*bg)});
    const show=()=>{const o=own(),r=document.documentElement.style;r.setProperty('--accent',o.accent);r.setProperty('--bg',o.background);r.setProperty('--panel',o.panel);refresh();};
    const save=()=>ok(link.send('look',JSON.stringify(own())).finally(()=>{setTimeout(()=>{painting=false;},400);}));
    const grid=el('div','s-themes');
    for(const [id,name,c,b,p] of [...THEMES,['custom','Ma couleur']]){const t=el('button','s-theme');const w=el('span','w');for(let i=0;i<3;i++)w.append(el('i'));add(t,w,el('b','',name));
      t.onclick=()=>{painting=false;if(id==='custom'){painting=true;show();save();}else ok(link.send('theme',id).then(()=>{const i=document.documentElement.style;[h,s]=hsl(c);bg=Math.min(1,hsl(b)[2]/.1);i.setProperty('--accent',c);i.setProperty('--bg',b);i.setProperty('--panel',p);refresh();}));};
      on(()=>{const o=id==='custom'?own():{accent:c,background:b,panel:p};t.style.setProperty('--c',o.accent);t.style.setProperty('--b',o.background);t.style.setProperty('--p',o.panel);const v=(a().theme||'nebula')===id;t.classList.toggle('on',v);t.setAttribute('aria-pressed',v);});grid.append(t);}
    const near=el('div','s-note');on(()=>{const x=a().theme==='custom'||painting;text(near,x&&s>.35&&(h<48||h>338)?'Proche des couleurs d’alerte (rouge, orange) : les alertes se verront moins.':'Les alertes restent toujours vertes, orange et rouges.');});
    const colours=sec('a','Couleurs',grid,strip('Teinte',()=>h/360,()=>'linear-gradient(90deg,'+[0,60,120,180,240,300,360].map(x=>hex(x%360,.9,.55)).join()+')',v=>{h=v*359.9;show();},save),strip('Intensité',()=>Math.min(1,s),()=>`linear-gradient(90deg,${hex(h,0,.62)},${hex(h,1,.62)})`,v=>{s=v;show();},save),strip('Fond',()=>bg,()=>`linear-gradient(90deg,${hex(h,s*.7,.03)},${hex(h,s*.7,.26)})`,v=>{bg=v;show();},save),near,
      choice('Suivre la marque du vaisseau','Drake en orange, Anvil en vert… selon le vaisseau où tu montes',()=>a().manufacturerColors,()=>link.send('manufacturerColors',a().manufacturerColors?'0':'1'),1));
    const auto=sec('b','Automatique',choice('Changer de page tout seul','Vol, combat, quantum, à pied : la page suit ce que tu fais',()=>state?.autoContext,()=>link.send('autoPage',state?.autoContext?'0':'1'),1));
    if(!window.AsterionTablet){const err=el('div','s-note bad');on(()=>{hide(err,!state?.autoShow?.error);text(err,state?.autoShow?.error||'');});add(auto,choice('Afficher avec Star Citizen','Le cockpit s’ouvre par-dessus iCUE quand le jeu se lance. Tu retrouves ta page iCUE quand il se ferme',()=>state?.autoShow?.on,()=>link.send('autoShow',state?.autoShow?.on?'0':'1'),1),err);}
    add(auto,el('div','c-k s-gap','Quand on m’attaque'));for(const [id,l,x] of [['ask','Me proposer la page Combat'],['auto','Ouvrir la page Combat'],['alerts','Juste l’alerte, sans changer de page']])add(auto,choice(l,x,()=>(state?.combatMode||'ask')===id,()=>link.send('combatMode',id)));
    const keys=el('b'),kb=el('button','c-b','COMMENT FAIRE');kb.onclick=()=>{settings(false);keysOpen=true;refresh();};on(()=>{const n=state?.keys?.missing||0;text(keys,n?n+(n>1?' touches à charger dans le jeu':' touche à charger dans le jeu'):'Toutes chargées');keys.className=n?'wa':'ok';hide(kb,!n);});
    const game=sec('c','Touches et tablette',add(el('div','s-line'),el('span','c-k','Touches du jeu'),keys),kb);
    if(!window.AsterionTablet){const tb=el('b'),tc=el('button','c-b','CONNECTER UNE TABLETTE');tc.onclick=()=>ok(link.send('openTablet').then(()=>toast('La page s’ouvre sur ton écran principal')));on(()=>{const t=state?.tablets;text(tb,t?.on&&t.known?t.known+(t.known>1?' connues':' connue'):'Aucune');});add(game,add(el('div','s-line'),el('span','c-k','Tablette'),tb),tc);}
    const ver=el('b'),vb=el('button','c-b');vb.onclick=()=>{if(state?.update?.available){settings(false);install();}else ok(link.send('checkUpdate').then(()=>toast('Recherche en cours…')));};on(()=>{const u=state?.update||{};text(ver,(u.current||'')+(u.available?'':u.checkedRemote&&!u.error?' · à jour':''));text(vb,u.available?'INSTALLER LA '+u.latest:'RECHERCHER UNE MISE À JOUR');vb.classList.toggle('go',!!u.available);});
    const hint='Un fichier avec tout ce qu’il faut pour trouver le problème. Sans mot de passe ni clé.';
    const made=el('div','s-note'),where=el('div','s-path'),jb=el('button','c-b','CRÉER LE JOURNAL'),jo=el('button','c-b','OUVRIR LE DOSSIER');
    on(()=>{made.className='s-note'+(journalAt?' ok':'');text(made,journalAt?'Journal créé sur le PC, dans :':hint);text(where,journalAt);hide(where,!journalAt);hide(jo,!journalAt);});
    jb.onclick=()=>{jb.disabled=true;link.send('journal','',15000).then(r=>{journalAt=r.info||'';refresh();}).catch(e=>toast(e.message)).finally(()=>{jb.disabled=false;});};jo.onclick=()=>ok(link.send('openJournal').then(()=>toast('Le dossier s’ouvre sur ton écran principal')));
    const about=sec('d','Asterion Edge',add(el('div','s-line'),el('span','c-k','Version'),ver),vb,add(el('div','s-line'),el('span','c-k','Un souci ?')),made,where,add(el('div','s-two'),jb,jo));
    if(state?.simulation){const demo=el('div','s-demo');for(const [id,l] of [['BOARD_SHIP','Vol'],['MISSILE','Missile'],['ATTACK','Attaque'],['DAMAGE','Panne'],['COMBAT','Combat'],['QUANTUM','Quantum'],['ON_FOOT','À pied']]){const b=el('button','c-b',l);b.onclick=()=>ok(link.send('simulate',id).then(()=>settings(false)));demo.append(b);}add(about,el('div','c-k','Démo'),demo);}
    const back=el('button','c-tab s-back','← RETOUR AU COCKPIT');back.onclick=()=>settings(false);
    return add(main,add(el('div','s-head'),el('div','c-h','Réglages'),back),add(el('div','s-cols'),colours,auto,game,about));
  }
  function choose(p){page=p;manual=true;built='';refresh();}
  function build(){
    live=[];extra=[];root.dataset.page=page;root.replaceChildren();
    const data=!!(d.ship||d.body),foot=!!d.body&&!d.ship;
    const power=add(el('div','c-onoff'),ic('pwr',30),el('span'));on(()=>{const v=d.powered?.pwr;hide(power,!d.ship||v==null);if(v==null)return;const eng=d.states?.engines;cls(power,'c-onoff'+(v?eng===false?' half':' on':''));text(power.lastChild,v?eng===false?'MOTEURS COUPÉS':'ALLUMÉ':'ÉTEINT');});
    const head=el('header','c-head'),name=el('b'),role=el('span','c-k'),mid=el('div','c-mid');
    add(head,add(el('div','c-id'),ic(foot?'helm':'ship',46),add(el('div'),name,role)),power,mid);
    on(()=>{text(name,d.ship?.name||(d.body?(d.body.eva?'En sortie spatiale':'À pied'):state?.ship||'Asterion Edge'));text(role,d.link==='Simulation'?'Démo · rien n’est envoyé':d.ship?({Pilot:'Pilote',Gunner:'Tireur',Crew:'Équipage'}[d.role]||'À bord')+(d.ship.quantum?.state==='Traveling'?' · Voyage quantum':d.ship.landed?' · Posé':' · En vol'):d.body?'En surface':'En attente');});
    const ct=el('span','c-k'),cn=el('b'),normal=add(el('div'),ct,cn),banner=el('div','c-banner blink'),fl=el('button','c-note');fl.onclick=()=>{const t=note?.tap;note=null;if(t)t();refresh();};add(mid,normal,banner,fl);
    on(()=>{const c=d.contract,a=page==='combat'?(d.alerts||[]).find(x=>x.kind==='missile'||x.kind==='hull'||x.kind==='attack'):null;if(note&&Date.now()>note.until)note=null;const n=a?null:note;hide(banner,!a);hide(fl,!n);hide(normal,!!a||!!n);if(a)text(banner,a.title);if(n){text(fl,n.message+(n.tap?'':'   ✕'));cls(fl,'c-note '+n.level);}text(ct,c?`Contrat suivi · ${c.done}/${c.total}`:'Contrat suivi');text(cn,c?(c.objective||c.title):'Aucun');});
    const infos=el('div','c-infos');add(head,infos);for(const [k,get] of [['Lieu',()=>d.place],['Juridiction',()=>d.jurisdiction],['aUEC',()=>d.uec==null?null:num(d.uec)]]){const b=el('b');add(infos,add(el('div','c-info'),el('span','c-k',k),b));on(()=>text(b,get()));}
    // iCUE also counts generated frames, so its value is never far below the game's own: otherwise it measures something else.
    const gameFps=()=>icueFps!=null&&(d.fps==null||icueFps>=d.fps*.8)?Math.round(icueFps):d.fps;
    for(const [k,get] of [['FPS jeu',gameFps],['FPS serveur',()=>d.serverFps],['Ping',()=>d.ping==null?null:d.ping+' ms'+(d.loss>=1?' · '+num(d.loss)+' % perdus':'')]]){const b=el('b');const c=add(el('div','c-info'),el('span','c-k',k),b);add(infos,c);on(()=>{text(b,get()??'—');c.title=d.link==='Live'&&!d.debug?'Active « Game Telemetry Debug Info » dans les options du jeu':'';});}
    const lk=el('div','c-link'),lt=el('span');add(lk,el('i'),lt);on(()=>{const ok=connected&&['Live','Simulation'].includes(d.link);cls(lk,'c-link'+(ok?' on':connected?' wait':''));text(lt,!connected?'COMPANION':d.link==='Live'?(d.officialActions?'JEU':'JEU · LECTURE'):d.link==='Simulation'?'DÉMO':'JEU ?');});
    const ver=el('span','c-ver');on(()=>{const v=state?.update?.current;text(ver,v?'v'+v:'');});const lkv=add(el('div','c-lkv'),lk,ver);
    const up=el('button','c-up');up.onclick=()=>{updateOpen=true;refresh();};on(()=>{const u=state?.update;hide(up,!connected||!u?.available);text(up,u?.step==='download'?'MISE À JOUR '+u.percent+' %':u?.step==='install'?'INSTALLATION…':'MISE À JOUR');});
    const set=el('button','c-tab');set.style.cssText='width:60px;padding:0;display:grid;place-items:center;flex-shrink:0';set.setAttribute('aria-label','Réglages');set.append(ic('set',28));if(setOpen)set.classList.add('on');set.onclick=()=>settings(!setOpen);
    if(link.own){const out=el('button','c-tab','iCUE');out.style.flexShrink='0';out.setAttribute('aria-label','Revenir à iCUE');out.onclick=()=>link.raw({type:'hideOverlay'});add(head,up,lkv,out,set);}else add(head,up,lkv,set);
    if(setOpen){add(root,head,settingsPage(),el('div','c-toast'));return;}

    const main=el('main','c-main'),right=el('section','c-panel c-right');
    const tabs=el('div','c-tabs');for(const id of foot?FOOT:data?SHIP:[...SHIP,'pied']){const b=el('button','c-tab'+(id===page?' on':''),NAMES[id]);b.setAttribute('aria-pressed',id===page);b.onclick=()=>choose(id);tabs.append(b);}
    const auto=el('button','c-tab','AUTO');auto.style.marginLeft='auto';auto.onclick=()=>link.send('autoPage',state?.autoContext?'0':'1').then(()=>{manual=false;suggested='';refresh();}).catch(e=>toast(e.message));on(()=>{cls(auto,'c-tab'+(state?.autoContext&&!manual?' on':''));auto.title=state?.autoContext?'La page suit ce que tu fais':'Page fixe';});tabs.append(auto);
    add(right,tabs);if(page==='vol')right.append(quantumBar());
    const bodies={combat:combatBody,composants:partsBody,missions:missionsBody,vaisseau:lastShipBody};
    if(bodies[page])right.append(bodies[page]());
    else{const [n,ids]=grid();const g=el('div','c-grid');g.style.gridTemplateColumns=`repeat(${n},minmax(0,1fr))`;for(const id of ids)g.append(tile(id));const b=add(el('div','c-body'),g);
      if(['vol','minage','salvage'].includes(page))b.append(powerPanel());if(['minage','salvage','plus'].includes(page)&&d.ship)right.append(approach());right.append(b);}
    alertBox(right);keysBox(right);updateBox(right);
    add(main,!data?helpPanel():foot?footPanel():shipPanel(),right);
    if(!foot)add(main,add(el('aside','c-rail'),danger('eject','Éjection','eject'),danger('destruct','Auto\ndestruct.','skull')));
    add(root,head,main,el('div','c-toast'));
  }
  function refresh(){
    if(root.hidden)return;
    const follow=state?.autoContext!==false;
    if(d.page!==suggested){suggested=d.page;if(d.page&&follow){page=d.page;manual=false;}}
    // Never leave a ship page open on foot, or the reverse.
    if(d.body&&!d.ship&&!FOOT.includes(page))page='pied';else if(d.ship&&!SHIP.includes(page))page=d.page||'vol';
    const k=[page,!!(d.ship||d.body),!!d.ship,nav(),fitted,d.hasVtol,d.states?.transform==null,vulture(),setOpen,!!state?.simulation].join();
    if(k!==built&&!link.holding()&&!charging){built=k;build();}
    watchAir();watchKeys();
    for(const f of live.slice())f();for(const f of extra)f();
  }
  // Wide and low: the XENEON EDGE stage. Anything closer to a screen or a tablet gets its own arrangement of the same parts.
  let fitted='';
  function fit(){
    const w=innerWidth,h=innerHeight;if(!w||!h)return;const r=w/h,wide=r>=2.3;let z,key='wide';
    if(wide){z=Math.min(h/720,w/2400);root.style.height='720px';root.style.width=Math.round(w/z)+'px';root.style.transform=`translateY(${Math.max(0,(h-720*z)/2)}px) scale(${z})`;}
    else{const port=r<1,W=port?1000:1600;z=w/W;const H=Math.round(h/z);key=port?'port':'land';if(H<(port?1480:930))key+=' low';root.style.width=W+'px';root.style.height=H+'px';root.style.transform=`scale(${z})`;}
    root.dataset.fit=wide?'wide':'tab '+key;if(key!==fitted){fitted=key;built='';refresh();}
  }
  addEventListener('resize',fit);fit();
  return{painting:()=>painting,data(v){d=v;refresh();},state(s,c){state=s;connected=c;if(!c)d={link:'Off'};refresh();},show(v){root.hidden=!v;if(v){built='';refresh();}},toast,released(){refresh();},fps(v){if(v!==icueFps){icueFps=v;refresh();}}};
};
