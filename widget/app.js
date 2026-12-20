'use strict';
// Link with the Companion: connection, orders, long presses, colours. Everything on screen is drawn by cockpit.js.
(() => {
  const VERSION='0.4.4';
  const DEV='';
  const actionLabels={
    master:'SCM / NAV',brake:'Frein spatial',gear:'Train',vtol:'VTOL',cruise:'Régulateur',decoupled:'Découplé',limiter:'Limiteur',gsafe:'G-Safe',esp:'ESP',landing:'Demander ATC',autoland:'Atterrissage auto',lights:'Éclairage',
    lock:'Verrouiller cible',hostile:'Hostile suivante',attacker:'Attaquant suivant',missile:'Mode missile',arm:'Armer missile',decoy:'Leurre',noise:'Noise',group:'Groupe armes',
    engines:'Moteurs',shields:'Boucliers',weapons:'Armes',coolers:'Refroidisseurs',power:'Alimentation',pw:'Priorité armes',pt:'Priorité moteurs',ps:'Priorité boucliers',balance:'Équilibrer énergie',
    friendly:'Alliée suivante',subtarget:'Sous-composant',pin:'Épingler cible',scan:'Scan',ping:'Ping',helmet:'Casque',flashlight:'Lampe',wipe:'Visière',mobiglas:'mobiGlas',inventory:'Inventaire',interact:'Interaction',heal:'Soin',
    starmap:'Carte stellaire',doorlocks:'Verrous des portes',portlocks:'Verrous des ports',doors:'Ouvrir / fermer les portes',camera:'Caméra externe',headtrack:'Head tracking',mfd:'MFD suivant',eject:'Éjection',destruct:'Autodestruction',
    sf:'Bouclier avant',sr:'Bouclier arrière',sl:'Bouclier gauche',sright:'Bouclier droit',stop:'Bouclier haut',sbottom:'Bouclier bas',sreset:'Équilibrer boucliers',salute:'Salut',wave:'Faire signe',respect:'Respect'
  };
  let state=null,ws=null,port=(['127.0.0.1','localhost'].includes(location.hostname)&&location.port?Number(location.port):32147),retry=null,backoff=800,connected=false,hold=null,ping=null,lastMessage=0;
  const pending=new Map(),tablet=window.AsterionTablet,own=/[?&]ecran=1/.test(location.search);
  let cockpit=null;const toast=text=>cockpit?.toast(text);
  // A fault of the page ends in the journal of the PC, where it can be read.
  let faults=0;const fault=text=>{if(++faults<=8)raw({type:'pageError',id:VERSION+' '+String(text).slice(0,380)});};
  addEventListener('error',e=>fault((e.message||'error')+' @'+String(e.filename||'').split('/').pop()+':'+e.lineno));addEventListener('unhandledrejection',e=>fault('promise: '+(e.reason?.stack||e.reason)));
  function raw(value){if(ws?.readyState===WebSocket.OPEN)ws.send(JSON.stringify(value));}
  function send(type,id='',limit=4500){
    if(!connected){toast('Companion déconnecté.');return Promise.reject(Error('Companion déconnecté'));}
    const requestId=crypto.randomUUID?crypto.randomUUID():String(Date.now()+Math.random());
    return new Promise((resolve,reject)=>{const timeout=setTimeout(()=>{pending.delete(requestId);reject(Error('Délai dépassé'));},limit);pending.set(requestId,{resolve,reject,timeout});raw({type,id,requestId});});
  }
  function disconnect(){connected=false;cancelHold();clearInterval(ping);for(const p of pending.values()){clearTimeout(p.timeout);p.reject(Error('Déconnecté'));}pending.clear();cockpit?.state(state,false);}
  function connect(){
    clearTimeout(retry);if(ws){ws.onclose=null;ws.close();}disconnect();
    const socket=new WebSocket(tablet?`ws://${location.host}/events`:`ws://127.0.0.1:${port}/events`);ws=socket;
    socket.onopen=()=>lastMessage=Date.now();
    socket.onmessage=e=>{if(socket!==ws)return;lastMessage=Date.now();let msg;try{msg=JSON.parse(e.data);}catch{return;}
      if(msg.type==='state'&&Number(msg.state?.protocol)>=2){if(follow(msg.state.update?.current))return;const first=!connected;connected=true;backoff=800;state=msg.state;
        if(first){clearInterval(ping);ping=setInterval(()=>{if(Date.now()-lastMessage>12000){ws.close();return;}raw({type:'ping'});},4000);raw({type:'hello',id:`${VERSION} · ${innerWidth}x${innerHeight} · ${tablet?tablet.name:own?'plein écran automatique':window.plugins||location.protocol==='file:'?'iCUE':'navigateur'}`});}
        applyAppearance();cockpit?.state(state,true);
      } else if(msg.type==='challenge'&&tablet){raw({type:'auth',key:tablet.id,proof:tablet.proof(String(msg.nonce)),name:tablet.name});
      } else if(msg.type==='cockpit'){cockpit?.data(msg.cockpit);
      } else if(msg.type==='ack'){const p=pending.get(msg.requestId);if(p){clearTimeout(p.timeout);pending.delete(msg.requestId);msg.ok?p.resolve(msg):p.reject(Error(msg.error||'Commande refusée'));}}
    };
    socket.onerror=()=>socket.close();socket.onclose=e=>{if(socket!==ws)return;disconnect();if(tablet&&e.code===1008){tablet.refused();return;}retry=setTimeout(connect,backoff);backoff=Math.min(backoff*1.6,10000);};
  }
  function applyAppearance(){
    if(cockpit?.painting())return;
    const root=document.documentElement,a=state?.appearance||{},color=(v,f)=>/^#[0-9a-f]{6}$/i.test(v||'')?v:f;
    root.style.setProperty('--accent',color(a.accent,'#00c8fa'));root.style.setProperty('--bg',color(a.background,'#061019'));root.style.setProperty('--panel',color(a.panel,'#063044'));root.style.setProperty('--radius','2px');
  }
  // After an update, the page loads the files of the new Companion. One try per version: window.name survives a reload.
  function follow(current){const mark='asterion '+current;if(!current||current===VERSION||DEV||window.name===mark)return false;window.name=mark;location.reload();return true;}
  function startHold(e,a,b,p){if(e.button!==0||b.disabled)return;e.preventDefault();cancelHold();b.setPointerCapture(e.pointerId);const h={button:b,progress:p,id:a.id,start:performance.now(),pulse:null,raf:null};hold=h;b.classList.add('holding');send('holdBegin',a.id).then(()=>{if(hold!==h)return;h.start=performance.now();h.pulse=setInterval(()=>raw({type:'holdPulse'}),150);const frame=()=>{if(hold!==h)return;const elapsed=performance.now()-h.start;p.style.width=Math.min(100,elapsed/(state?.holdDuration||1800)*100)+'%';if(elapsed>=(state?.holdDuration||1800)+80){clearInterval(h.pulse);hold=null;b.classList.remove('holding');p.style.width='0';execute(a,b);}else h.raf=requestAnimationFrame(frame);};h.raf=requestAnimationFrame(frame);}).catch(err=>{cancelHold();toast(err.message);});}
  function cancelHold(){if(!hold)return;clearInterval(hold.pulse);cancelAnimationFrame(hold.raf);hold.button.classList.remove('holding');hold.progress.style.width='0';hold=null;raw({type:'holdCancel'});cockpit?.released();}
  function execute(a,b){send('action',a.id).then(()=>{toast(state?.simulation?`Simulation : ${actionLabels[a.id]||a.label}`:`Commande envoyée : ${actionLabels[a.id]||a.label}`);b.classList.add('sent');setTimeout(()=>b.classList.remove('sent'),260);cockpit?.released();}).catch(e=>toast(e.message));}
  cockpit=window.AsterionCockpit({send,raw,own,hold:startHold,cancelHold,holding:()=>!!hold});
  window.addEventListener('blur',cancelHold);document.addEventListener('visibilitychange',()=>{if(document.hidden)cancelHold();});window.addEventListener('pagehide',()=>{cancelHold();clearTimeout(retry);clearInterval(ping);ws?.close();});
  // FPS measured by iCUE (frame generation included). iCUE injects its plugins late, or never in a browser.
  function icueFps(){
    const f=window.plugins?.Fpsdataprovider;if(!f)return false;let on=false,value=null,proc='';
    const show=()=>cockpit.fps(on&&value>0&&(!proc||/star\s?citizen/i.test(proc))?value:null);
    f.asyncResponse?.connect((id,v)=>{if(id===9001)value=Number(v);else if(id===9002)on=!!v;else if(id===9003)proc=String(v||'');show();});
    f.fpsUpdated?.connect(v=>{value=Number(v);on=true;show();});f.fpsAvailabilityChanged?.connect(v=>{on=!!v;show();});f.processChanged?.connect(v=>{proc=String(v||'');show();});
    f.getCurrentFps?.(9001);f.getFpsAvailable?.(9002);f.getCurrentProcess?.(9003);return true;
  }
  let fpsTries=0;const fpsTimer=setInterval(()=>{if(icueFps()||++fpsTries>40)clearInterval(fpsTimer);},250);
  applyAppearance();cockpit.show(true);if(tablet&&!tablet.full)tablet.refused();else{connect();tablet?.welcome();}
})();
