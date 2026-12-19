'use strict';
(() => {
  const $=id=>document.getElementById(id);
  const VERSION='0.4.3';
  const DEV='';
  const pages={Home:['COCKPIT','⌂'],Combat:['COMBAT','◎'],Systems:['SYSTÈMES','⚙'],FPS:['À PIED','♙'],Settings:['RÉGLAGES','≡'],Bindings:['COMMANDES','≡'],Indicators:['VOYANTS','◉']};
  const actionLabels={
    master:'SCM / NAV',brake:'Frein spatial',gear:'Train',vtol:'VTOL',cruise:'Régulateur',decoupled:'Découplé',limiter:'Limiteur',gsafe:'G-Safe',esp:'ESP',landing:'Demander ATC',autoland:'Atterrissage auto',lights:'Éclairage',
    lock:'Verrouiller cible',hostile:'Hostile suivante',attacker:'Attaquant suivant',missile:'Mode missile',arm:'Armer missile',decoy:'Leurre',noise:'Noise',group:'Groupe armes',
    engines:'Moteurs',shields:'Boucliers',weapons:'Armes',coolers:'Refroidisseurs',power:'Alimentation',pw:'Priorité armes',pt:'Priorité moteurs',ps:'Priorité boucliers',balance:'Équilibrer énergie',
    friendly:'Alliée suivante',subtarget:'Sous-composant',pin:'Épingler cible',scan:'Scan',ping:'Ping',helmet:'Casque',flashlight:'Lampe',wipe:'Visière',mobiglas:'mobiGlas',inventory:'Inventaire',interact:'Interaction',heal:'Soin',
    starmap:'Carte stellaire',doorlocks:'Verrous des portes',portlocks:'Verrous des ports',doors:'Ouvrir / fermer les portes',camera:'Caméra externe',headtrack:'Head tracking',mfd:'MFD suivant',eject:'Éjection',destruct:'Autodestruction',
    sf:'Bouclier avant',sr:'Bouclier arrière',sl:'Bouclier gauche',sright:'Bouclier droit',stop:'Bouclier haut',sbottom:'Bouclier bas',sreset:'Équilibrer boucliers',salute:'Salut',wave:'Faire signe',respect:'Respect'
  };
  const iconPaths={
    ship:'M12 1 15 8 15 13 21 19 16 18 14 22 12 19 10 22 8 18 3 19 9 13 9 8Z M12 5V16',
    weapons:'M6 4V15M12 3V15M18 4V15M5 19H7M11 19H13M17 19H19',
    engines:'M5 9 12 2 19 9 15 9 12 20 9 9Z M8 6H16',
    shields:'M12 2 21 6 19 15 12 22 5 15 3 6Z M12 6V17',
    coolers:'M12 3C20 3 20 12 12 12C12 4 3 4 3 12C3 20 12 20 12 12C4 12 4 21 12 21C20 21 20 12 12 12Z',
    power:'M12 2V11 M7 5A9 9 0 1 0 17 5',
    up:'M5 14 12 7 19 14 M5 19 12 12 19 19',down:'M5 5 12 12 19 5 M5 10 12 17 19 10',
    gear:'M9 2H15M12 2V14M9 8H15M12 13 5 21H19Z M8 18H16',
    vtol:'M3 15 7 8 12 13 17 8 21 15 M4 5H8M16 5H20',
    landing:'M5 4H9V20H5Z M15 4H19V20H15Z M11 8H13V16H11',
    master:'M3 12 8 7 13 12 8 17Z M15 12H23 M19 8V16',
    brake:'M4 9 12 3 20 9 12 15Z M5 15 12 21 19 15',
    lock:'M4 9V4H9M15 4H20V9M20 15V20H15M9 20H4V15 M8 8 16 16M16 8 8 16',
    hostile:'M12 2 22 12 12 22 2 12Z M12 8 16 12 12 16 8 12Z',
    subtarget:'M8 4 1 12 8 20M16 4 23 12 16 20M12 6 18 12 12 18 6 12Z',
    pin:'M3 8V3H8M16 3H21V8M21 16V21H16M8 21H3V16 M16 12A4 4 0 1 0 8 12A4 4 0 1 0 16 12',
    camera:'M3 7H8L10 4H15L17 7H21V20H3Z M16 13A4 4 0 1 0 8 13A4 4 0 1 0 16 13',
    ping:'M2 9Q12 -2 22 9M5 12Q12 4 19 12M8 15Q12 10 16 15M11 19H13',
    lights:'M3 10 8 7V17L3 14Z M10 9H14V15H10 M17 6 20 3M17 12H23M17 18 20 21',
    mobiglas:'M3 7H21V17H3Z M6 4H18M6 20H18M7 10H17V14H7Z',
    starmap:'M12 2 14 9 21 12 14 14 12 22 10 14 2 12 10 9Z M20 2V6M18 4H22',
    headtrack:'M3 12A9 9 0 1 0 21 12A9 9 0 1 0 3 12 M4 10H20M12 10V21 M8 14H16',
    helmet:'M4 13V10A8 8 0 0 1 20 10V16L16 21H8L4 16Z M5 10H19L17 15H7Z',
    inventory:'M12 3 17 6 12 9 7 6Z M6 11 11 14 6 17 1 14Z M18 11 23 14 18 17 13 14Z M6 17V21M18 17V21',
    doors:'M4 3H20V21H4Z M12 3V21 M9 11V14M15 11V14',
    missile:'M5 19 17 5 21 3 19 8 8 20Z M10 12 4 11 2 15 7 16 M12 14 13 21 17 19 16 10',
    eject:'M5 18 10 6 16 6 13 15 19 18 M11 2H17 M4 22H20 M4 9 2 13M20 3 22 7',
    destruct:'M4 10A8 8 0 0 1 20 10V15L16 17V21H8V17L4 15Z M7 10H10V13H7Z M14 10H17V13H14Z M12 16V19',
    tool:'M4 20 17 7M14 3 21 10M3 16 8 21',
    emote:'M12 2A3 3 0 1 0 12 8A3 3 0 1 0 12 2 M12 8V17M5 11 12 13 20 5M12 17 7 23M12 17 17 23',
    reload:'M4 9A8 8 0 1 1 5 18 M4 3V9H10',
    heal:'M9 3H15V9H21V15H15V21H9V15H3V9H9Z',
    mfd:'M2 6H10V18H2Z M14 6H22V18H14Z M5 9H7M17 9H19',
    wave:'M3 12Q6 5 9 12T15 12T21 12',
    generic:'M12 3 21 12 12 21 3 12Z M9 12H15'
  };
  const iconAlias={doorlocks:'doors',portlocks:'doors',pw:'weapons',pt:'engines',ps:'shields',balance:'power',startup:'ship',autoland:'gear',flashlight:'lights',wipe:'helmet',helmetstow:'helmet',freecam:'camera',decoy:'shields',noise:'wave',scan:'ping',friendly:'hostile',attacker:'hostile',cycleall:'hostile',subreset:'subtarget',pin2:'pin',arm:'missile',primary:'weapons',secondary:'missile',sidearm:'missile',melee:'tool',reload2:'reload',lower:'down',zeroUp:'pin',zeroDown:'pin',cruise:'ping',decoupled:'hostile',gsafe:'ship',esp:'lock',limiter:'engines',proximity:'ping',lightamp:'heal',mfdprev:'mfd',sf:'shields',sr:'shields',sl:'shields',sright:'shields',stop:'shields',sbottom:'shields',sreset:'ship'};
  function icon(id){const key=id.endsWith('Up')?'up':id.endsWith('Down')?'down':iconAlias[id]||id;return `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="${iconPaths[key]||iconPaths.generic}"/></svg>`;}
  const systemGroups={
    'PILOTAGE':['brake','limiter','gsafe','esp','autoland','cruise','decoupled','master','gear','vtol','landing'],
    'ÉNERGIE':['power','engines','weapons','shields','coolers','coolersUp','coolersDown','pw','pt','ps','balance'],
    'RÉPARTITION':['weaponsUp','weaponsDown','weaponsMin','weaponsMax','enginesUp','enginesDown','enginesMin','enginesMax','shieldsUp','shieldsDown','shieldsMin','shieldsMax','balance'],
    'PERSONNEL':['mobiglas','inventory','flashlight','helmet','helmetstow','wipe','interact','heal','primary','secondary','sidearm','reload','firemode','freecam','salute','wave','respect'],
    'SYSTÈMES':['doorlocks','portlocks','doorsOpen','doorsClose','doorunlock','doorlock','lights','doors','camera','headtrack','mfd','mobiglas','starmap','scan','ping','eject','destruct']
  };
  const combatGroups={
    'CIBLAGE':['lock','hostile','attacker','friendly','subtarget','pin'],
    'ARMES':['weapons','group','missile','arm'],
    'DÉFENSE':['decoy','noise'],
    'CAPTEURS':['scan','ping']
  };
  let bindingFilter='';
  let page='Home',state=null,ws=null,port=(['127.0.0.1','localhost'].includes(location.hostname)&&location.port?Number(location.port):32147),retry=null,backoff=800,connected=false,lastContext='',hold=null,ping=null,lastMessage=0,renderKey='',renderDeferred=false;
  const pending=new Map(),tablet=window.AsterionTablet;let refusedKey=false;
  $('versionBadge').textContent='v'+VERSION+(DEV?' · '+DEV:'');
  const toast=text=>{$('toast').textContent=text;cockpit?.toast(text);};let cockpit=null;
  function raw(value){if(ws?.readyState===WebSocket.OPEN)ws.send(JSON.stringify(value));}
  function send(type,id='',limit=4500){
    if(!connected){toast('Companion déconnecté.');return Promise.reject(Error('Companion déconnecté'));}
    const requestId=crypto.randomUUID?crypto.randomUUID():String(Date.now()+Math.random());
    return new Promise((resolve,reject)=>{const timeout=setTimeout(()=>{pending.delete(requestId);reject(Error('Délai dépassé'));},limit);pending.set(requestId,{resolve,reject,timeout});raw({type,id,requestId});});
  }
  function disconnect(){connected=false;document.body.classList.remove('game-running');cancelHold();clearInterval(ping);$('connection').textContent='DÉCONNECTÉ';$('game').textContent='ARRÊTÉ';$('footerStatus').textContent='AUTO-LINK · en attente du Companion';for(const p of pending.values()){clearTimeout(p.timeout);p.reject(Error('Déconnecté'));}pending.clear();renderKey='';cockpit?.state(state,false);render();}
  function connect(){
    clearTimeout(retry);if(ws){ws.onclose=null;ws.close();}disconnect();$('connection').textContent='CONNEXION…';
    const socket=new WebSocket(tablet?`ws://${location.host}/events`:`ws://127.0.0.1:${port}/events`);ws=socket;
    socket.onopen=()=>lastMessage=Date.now();
    socket.onmessage=e=>{if(socket!==ws)return;lastMessage=Date.now();let msg;try{msg=JSON.parse(e.data);}catch{return;}
      if(msg.type==='state'&&Number(msg.state?.protocol)>=2){if(follow(msg.state.update?.current))return;const first=!connected;connected=true;backoff=800;state=msg.state;applyAppearance();if(first){clearInterval(ping);ping=setInterval(()=>{if(Date.now()-lastMessage>12000){ws.close();return;}raw({type:'ping'});},4000);toast('Companion connecté automatiquement.');}
        
        lastContext=state.context;if(!availablePages().includes(page))page='Home';update();
      } else if(msg.type==='challenge'&&tablet){raw({type:'auth',key:tablet.id,proof:tablet.proof(String(msg.nonce)),name:tablet.name});
      } else if(msg.type==='cockpit'){cockpit?.data(msg.cockpit);
      } else if(msg.type==='ack'){const p=pending.get(msg.requestId);if(p){clearTimeout(p.timeout);pending.delete(msg.requestId);msg.ok?p.resolve(msg):p.reject(Error(msg.error||'Commande refusée'));}}
    };
    socket.onerror=()=>socket.close();socket.onclose=e=>{if(socket!==ws)return;disconnect();if(tablet&&e.code===1008){tablet.refused();return;}toast('Companion indisponible · nouvelle tentative automatique.');retry=setTimeout(connect,backoff);backoff=Math.min(backoff*1.6,10000);};
  }
  function availablePages(){return ['Home','Combat','Systems','Settings','Bindings','Indicators'];}
  function nav(){const el=$('nav');el.replaceChildren();availablePages().forEach(p=>{const [label,g]=pages[p];const b=document.createElement('button');b.textContent=label;b.dataset.glyph=g;b.className=p===page?'active':'';b.onclick=()=>{page=p;renderKey='';render();};el.append(b);});}
  function ctxLabel(v){return({UNKNOWN:'INCONNU',ON_FOOT:'À PIED',FLIGHT:'VOL',GROUND_VEHICLE:'VÉHICULE',MINING:'MINAGE',SALVAGE:'SALVAGE'})[v]||v||'INCONNU';}
  function applyAppearance(){
    const root=document.documentElement,appearance=state?.appearance||{};
    root.dataset.theme=appearance.theme||state?.theme||'nebula';
    root.dataset.density=appearance.density||'comfortable';
    root.dataset.animations=appearance.animations===false?'off':'on';
    const color=(v,f)=>/^#[0-9a-f]{6}$/i.test(v||'')?v:f;
    root.style.setProperty('--accent',color(appearance.accent||state?.accent,'#00c8fa'));
    root.style.setProperty('--accent2',color(appearance.accent2,'#2b8cff'));
    root.style.setProperty('--bg',color(appearance.background,'#061019'));
    root.style.setProperty('--panel',appearance.manufacturerColors&&state?.ship?'color-mix(in srgb, '+color(appearance.accent,'#00c8fa')+' 22%, #05121a)':color(appearance.panel,'#063044'));
    root.style.setProperty('--panel-opacity',`${Math.max(60,Math.min(100,appearance.panelOpacity??92))}%`);
    root.style.setProperty('--radius',`${Math.max(0,Math.min(20,appearance.radius??2))}px`);
    root.style.setProperty('--font-scale',String(Math.max(.85,Math.min(1.2,(appearance.fontScale??100)/100))));
    root.style.setProperty('--glow-alpha',String(Math.max(0,Math.min(1,(appearance.glow??32)/100))));

  }
  function update(){
    applyAppearance();document.body.classList.toggle('game-running',!!state.running);$('connection').textContent='CONNECTÉ';$('game').textContent=state.running?'EN COURS':'ARRÊTÉ';$('branchBuild').textContent=state.running?`${state.branch} ${shortBuild(state.build)}`:'—';$('logState').textContent=state.logFound?'TROUVÉ':'ABSENT';$('footerStatus').textContent=state.running?`${state.branch} · ${state.build} · ${state.shard||'shard en attente'}`:'STAR CITIZEN ARRÊTÉ';cockpit?.state(state,true);render();
  }
  // After an update, the page loads the files of the new Companion. One try per version: window.name survives a reload.
  function follow(current){const mark='asterion '+current;if(!current||current===VERSION||DEV||window.name===mark)return false;window.name=mark;location.reload();return true;}
  const shortBuild=v=>!v||v==='Unavailable'?'—':String(v).split('-')[0].slice(0,14);
  function render(){const main=page==='Home';if($('cockpit').hidden!==main){$('cockpit').hidden=main;cockpit?.show(main);}if(main){renderKey='';return;}if(['Settings','Bindings','Indicators'].includes(page)&&renderKey&&$('content').childElementCount&&document.activeElement?.matches('input,select')){updateHeader();return;}const key=JSON.stringify([page,connected,state?.running,state?.context,state?.actions,state?.indicators,state?.feed,state?.location,state?.shard,state?.build,state?.ship,state?.appearance,state?.update,state?.economy]);if(key===renderKey)return;if(hold){renderDeferred=true;updateHeader();return;}renderDeferred=false;renderKey=key;cancelHold();nav();updateHeader();const c=$('content');c.replaceChildren();if(page==='Combat')groupPage(c,'COMBAT & CIBLAGE','Les commandes utiles au combat, regroupées sans doublons.',combatGroups);else if(page==='Systems')groupPage(c,'SYSTÈMES DU VAISSEAU','Pilotage avancé, énergie, boucliers et systèmes secondaires.',systemGroups);else if(page==='Bindings')bindingsPage(c);else if(page==='Indicators')indicatorsPage(c);else settings(c);}
  function pageHead(title,sub,context=true){const h=document.createElement('div');h.className='page-head';const left=document.createElement('div');left.innerHTML=`<div class="kicker">ASTERION / ${ctxLabel(state?.context)}</div><h1>${title}</h1><p>${sub}</p>`;h.append(left);if(false){const s=document.createElement('div');s.className='context-switch';for(const [id,label] of [['AUTO','AUTO'],['ON_FOOT','À PIED'],['FLIGHT','VOL']]){const b=document.createElement('button');b.textContent=label;b.className=contextSelected(id)?'selected':'';b.onclick=()=>send('context',id).catch(e=>toast(e.message));s.append(b);}h.append(s);}const back=document.createElement('button');back.className='back-button';back.textContent='RETOUR COCKPIT';back.onclick=()=>{page='Home';renderKey='';render();};h.append(back);return h;}
  function contextSelected(id){if(!state)return false;if(id==='AUTO')return state.contextSource!=='MANUAL'&&state.contextSource!=='SIMULATION';return state.context===id;}
  function updateHeader(){
    document.body.classList.toggle('linked',connected);document.body.dataset.mode=state?.context==='ON_FOOT'?'foot':'ship';
    const foot=state?.context==='ON_FOOT';$('shipIcon').innerHTML=icon(foot?'helmet':'ship');
    $('shipName').textContent=foot?'À pied':state?.ship||'Vaisseau non identifié';
    $('shipDetail').textContent=state?.simulation?'SIMULATION · AUCUNE SAISIE':connected?`${ctxLabel(state?.context)} · ${state?.contextSource==='SHIP CHANNEL'?'À BORD ≈':contextSelected('AUTO')?'AUTO':'MANUEL'}`:'ASTERION / EN ATTENTE';
    $('missionName').textContent=state?.economy?.mission||'Aucun contrat observé';
    $('locationName').textContent=state?.location||'Non observée';$('shardName').textContent=state?.shard||'—';
    const ticker=$('eventTicker');ticker.replaceChildren();const events=[...(state?.feed||[])].reverse().slice(0,3);if(!events.length)ticker.innerHTML='<span class="empty">◆ ASTERION EDGE · En attente des événements de session</span>';for(const e of events){const row=document.createElement('span');row.className='ticker-item';row.innerHTML=`<b>◆ ${escapeHtml(e.source||'SESSION')}</b>${escapeHtml(e.text)}<time>${escapeHtml(e.time)}</time>`;ticker.append(row);}
  }
  function groupPage(c,title,sub,groups){c.append(pageHead(title,sub));const wrap=document.createElement('section');wrap.className='page-card group-grid';for(const [name,ids] of Object.entries(groups)){const g=document.createElement('div');g.className='group';const gt=document.createElement('div');gt.className='group-title';gt.textContent=name;const grid=document.createElement('div');grid.className='command-grid';const list=ids.map(id=>(state?.actions||[]).find(a=>a.id===id)).filter(Boolean);for(const a of list)grid.append(actionButton(a,'command-card'));if(!list.length){const e=document.createElement('div');e.className='empty';e.textContent='Aucune commande disponible.';grid.append(e);}g.append(gt,grid);wrap.append(g);}c.append(wrap);}
  function actionButton(a,cls){const b=document.createElement('button');b.dataset.action=a.id;b.title=(actionLabels[a.id]||a.label)+' · '+(a.bound?bindingLabel(a.input):'À configurer dans Réglages → Commandes');b.className=cls+(a.dangerous?' danger':'');b.disabled=!connected||(!state?.simulation&&(!a.bound||!state?.running));const binding=state?.simulation?'SIM':a.bound?bindingLabel(a.input):a.source;if(cls==='quick-action'||cls.includes('mfd-action')||cls.includes('shield-action')||cls.includes('danger-tall')){b.innerHTML=`<span class="action-glyph">${icon(a.id)}</span><b>${escapeHtml(actionLabels[a.id]||a.label)}</b><small>${''}${escapeHtml(a.dangerous?'MAINTENIR':state?.simulation?'SIMULATION':!a.bound?'À CONFIGURER':binding)}</small>`;}else{b.innerHTML=`<b>${escapeHtml(actionLabels[a.id]||a.label)}</b><small>${''}${escapeHtml(a.dangerous?'MAINTENIR':state?.simulation?'SIMULATION':!a.bound?'À CONFIGURER':binding)}</small>`;}decorateAction(b,a);if(!a.dangerous)b.onclick=()=>execute(a,b);else{const p=document.createElement('span');p.className='progress';b.append(p);b.onpointerdown=e=>startHold(e,a,b,p);b.onpointerup=b.onpointercancel=b.onlostpointercapture=cancelHold;b.oncontextmenu=e=>e.preventDefault();}return b;}
  function startHold(e,a,b,p){if(e.button!==0||b.disabled)return;e.preventDefault();cancelHold();b.setPointerCapture(e.pointerId);const h={button:b,progress:p,id:a.id,start:performance.now(),pulse:null,raf:null};hold=h;b.classList.add('holding');send('holdBegin',a.id).then(()=>{if(hold!==h)return;h.start=performance.now();h.pulse=setInterval(()=>raw({type:'holdPulse'}),150);const frame=()=>{if(hold!==h)return;const elapsed=performance.now()-h.start;p.style.width=Math.min(100,elapsed/(state?.holdDuration||1800)*100)+'%';if(elapsed>=(state?.holdDuration||1800)+80){clearInterval(h.pulse);hold=null;b.classList.remove('holding');p.style.width='0';execute(a,b);flushRender();}else h.raf=requestAnimationFrame(frame);};h.raf=requestAnimationFrame(frame);}).catch(err=>{cancelHold();toast(err.message);});}
  function cancelHold(){if(!hold)return;clearInterval(hold.pulse);cancelAnimationFrame(hold.raf);hold.button.classList.remove('holding');hold.progress.style.width='0';hold=null;raw({type:'holdCancel'});flushRender();cockpit?.released();}
  function flushRender(){if(renderDeferred)setTimeout(()=>{if(!hold&&renderDeferred)render();},0);}
  function execute(a,b){send('action',a.id).then(()=>{toast(state?.simulation?`Simulation : ${actionLabels[a.id]||a.label}`:`Commande envoyée : ${actionLabels[a.id]||a.label}`);b.classList.add('sent');setTimeout(()=>b.classList.remove('sent'),260);cockpit?.released();}).catch(e=>toast(e.message));}
  const bindingLabel=input=>String(input||'').replace(/^(kb1|mo1)_/i,'').replaceAll('_',' ').toUpperCase().replace('MOUSE4','SOURIS 4').replace('MOUSE5','SOURIS 5');
  function settings(c){c.append(pageHead('PERSONNALISATION','Réglez réellement l’apparence du cockpit : couleurs, densité, typographie, angles et effets.',false));const a=state?.appearance||{};const layout=document.createElement('section');layout.className='settings-layout';const left=document.createElement('div');left.className='settings-column';const presets=card('PRÉSETS','Choisissez une base puis ajustez chaque détail.');const pr=document.createElement('div');pr.className='preset-row';for(const [id,label] of [['nebula','RSI · Cyan'],['tactical','Anvil · Olive'],['amber','Drake · Ambre'],['solar','MISC · Or'],['violet','Violet'],['graphite','Graphite'],['minimal','Minimal']]){const b=document.createElement('button');b.className='preset-btn '+((a.theme||'nebula')===id?'selected':'');b.textContent=label;b.onclick=()=>send('theme',id).then(()=>toast('Preset appliqué.')).catch(e=>toast(e.message));pr.append(b);}presets.append(pr);const colors=card('COULEURS','Palette complète, pas seulement une couleur d’accent.');const cg=document.createElement('div');cg.className='color-grid';for(const [key,label,fallback,type] of [['accent','Accent principal','#00c8fa','accent'],['accent2','Accent secondaire','#2b8cff','accent2'],['background','Fond','#061019','background'],['panel','Panneaux','#063044','panel']]){const box=document.createElement('label');box.className='color-field';box.textContent=label;const input=document.createElement('input');input.type='color';input.value=/^#[0-9a-f]{6}$/i.test(a[key]||'')?a[key]:fallback;input.onchange=()=>send(type,input.value).then(()=>toast(`${label} enregistré.`)).catch(e=>toast(e.message));box.append(input);cg.append(box);}colors.append(cg);const controls=card('AFFICHAGE','Ajustez la lisibilité au XENEON EDGE et à votre distance de jeu.');const cl=document.createElement('div');cl.className='control-list';cl.append(slider('Opacité panneaux',a.panelOpacity??92,60,100,'%','panelOpacity'),slider('Taille du texte',a.fontScale??100,85,120,'%','fontScale'),slider('Angles',a.radius??2,0,20,'px','radius'),slider('Intensité glow',a.glow??32,0,100,'%','glow'));const density=document.createElement('div');density.className='control';density.innerHTML='<label>Densité <span></span></label>';const sel=document.createElement('select');for(const [v,l] of [['compact','Compacte'],['comfortable','Confortable'],['large','Grande']]){const o=document.createElement('option');o.value=v;o.textContent=l;o.selected=(a.density||'comfortable')===v;sel.append(o);}sel.onchange=()=>send('density',sel.value).then(()=>toast('Densité enregistrée.')).catch(e=>toast(e.message));density.append(sel);cl.append(density);controls.append(cl);const toggles=document.createElement('div');toggles.className='toggle-row';toggles.append(toggle('Couleurs constructeur',a.manufacturerColors??state?.manufacturerColors,'manufacturerColors'),toggle('Animations',a.animations!==false,'animations'));controls.append(toggles);const behave=card('COMPORTEMENT','Les alertes changent l’affichage, jamais le vaisseau : toutes les commandes partent de ton doigt.');const bh=document.createElement('div');bh.className='behaviour';const cm=document.createElement('select');cm.setAttribute('aria-label','Passage en combat');for(const [v,l] of [['ask','Combat : auto si j’engage, pop-up si on m’attaque'],['auto','Combat : toujours automatique'],['alerts','Combat : alertes seulement']]){const o=document.createElement('option');o.value=v;o.textContent=l;o.selected=(state?.combatMode||'ask')===v;cm.append(o);}cm.onchange=()=>send('combatMode',cm.value).then(()=>toast('Passage en combat enregistré.')).catch(e=>toast(e.message));bh.append(cm,toggle('Page automatique',state?.autoContext!==false,'autoPage'));behave.append(bh);if(!tablet){const tb=document.createElement('button');tb.textContent='CONNECTER UNE TABLETTE';tb.onclick=()=>send('openTablet').then(()=>toast('La page s’ouvre sur le PC.')).catch(e=>toast(e.message));bh.append(tb);}if(state?.simulation){const sm=document.createElement('div');sm.className='preset-row';for(const [id,l] of [['BOARD_SHIP','Vol'],['MISSILE','Missile'],['ATTACK','Attaque'],['DAMAGE','Composant'],['COMBAT','Combat'],['QUANTUM','Quantum'],['ON_FOOT','À pied']]){const b=document.createElement('button');b.className='preset-btn';b.textContent='Démo · '+l;b.onclick=()=>send('simulate',id).then(()=>{page='Home';render();}).catch(e=>toast(e.message));sm.append(b);}behave.append(sm);}left.append(behave,presets,colors,controls);const preview=card('APERÇU','Les changements sont appliqués instantanément et sauvegardés par le Companion.','preview-card');const demo=document.createElement('div');demo.className='preview-demo';demo.innerHTML='<span></span><span></span><span></span>';preview.append(demo);const vr=document.createElement('div');vr.className='version-row';vr.innerHTML=`<span>Version interface</span><strong>v${VERSION}</strong>`;preview.append(vr);const update=document.createElement('button');update.className='update-button';update.textContent=state?.update?.available?`MISE À JOUR v${state.update.latest} DISPONIBLE`:'AUCUNE MISE À JOUR PUBLIQUE';update.disabled=!state?.update?.available;update.onclick=()=>send('openUpdate').catch(e=>toast(e.message));preview.append(update);const tools=document.createElement('div');tools.className='settings-tools';for(const [label,go] of [['ÉTATS & VOYANTS','Indicators'],['COMMANDES & RACCOURCIS','Bindings'],['TOUS LES SYSTÈMES','Systems'],['COMBAT','Combat'],['RETOUR COCKPIT','Home']]){const b=document.createElement('button');b.textContent=label;b.onclick=()=>{page=go;renderKey='';render();};tools.append(b);}preview.append(tools);layout.append(left,preview);c.append(layout);}
  function card(title,sub,extra=''){const el=document.createElement('article');el.className='setting-card '+extra;el.innerHTML=`<h3>${title}</h3><p>${sub}</p>`;return el;}
  function slider(label,value,min,max,suffix,type){const box=document.createElement('div');box.className='control';const lab=document.createElement('label');const v=document.createElement('span');v.textContent=`${value}${suffix}`;lab.append(document.createTextNode(label),v);const input=document.createElement('input');input.type='range';input.min=min;input.max=max;input.value=value;input.oninput=()=>v.textContent=`${input.value}${suffix}`;input.onchange=()=>send(type,input.value).then(()=>toast(`${label} enregistré.`)).catch(e=>toast(e.message));box.append(lab,input);return box;}
  function toggle(label,on,type){const b=document.createElement('button');b.className='toggle '+(on?'on':'');b.textContent=`${label} : ${on?'ON':'OFF'}`;b.onclick=()=>send(type,on?'0':'1').then(()=>toast(`${label} mis à jour.`)).catch(e=>toast(e.message));return b;}
  function decorateAction(b,a){
    const missing=connected&&!a.bound&&!state?.simulation;
    if(missing){b.classList.add('needs-binding');const small=b.querySelector(':scope > small');if(small)small.textContent='À CONFIGURER';}
    if(!a.indicator||missing)return;
    const def=(state?.indicators||[]).find(d=>d.id===a.id);if(!def)return;
    const v=a.indicator,known=typeof v.active==='boolean';
    b.classList.add('has-indicator',known?(v.active?'indicator-on':'indicator-off'):'indicator-unknown');
    const badge=document.createElement('span');badge.className='indicator-text';
    badge.textContent=known?(v.active?def.on:def.off)+(v.source==='ESTIMATED'?' ≈':' ✓'):(v.touched?'ORDRE · ?':'ÉTAT ?');
    b.title+=' · '+(known?(v.source==='ESTIMATED'?'État estimé d’après les commandes':'État synchronisé manuellement'):'État inconnu : synchroniser dans Réglages → États & voyants');
    b.setAttribute('aria-description',badge.textContent+' ; état non télémétré');b.append(badge);
  }
  function indicatorsPage(c){
    c.append(pageHead('ÉTATS & VOYANTS','Synchronisez ce que vous voyez dans le jeu. Les voyants suivent ensuite les commandes du dashboard.',false));
    c.append(notice('✓ = état renseigné par vous ; ≈ = estimation après commande. Ces voyants ne servent que si la télémétrie du jeu est coupée : sinon le cockpit affiche l’état réel. Une action au clavier ou dans le jeu peut les désynchroniser. Les voyants sont conservés entre boutons, pages et reconnexions, puis remis à inconnu lors d’un changement de contexte ou de session.'));
    const reset=document.createElement('button');reset.className='reset-indicators';reset.textContent='REMETTRE LES ÉTATS À INCONNU';reset.disabled=!connected;reset.onclick=()=>send('resetIndicators').catch(e=>toast(e.message));c.append(reset);
    const g=document.createElement('div');g.className='indicator-grid';for(const d of state?.indicators||[]){
      const row=document.createElement('label');row.className='indicator-row';row.dataset.indicator=d.id;
      const name=document.createElement('strong');name.textContent=actionLabels[d.id]||(state?.actions||[]).find(a=>a.id===d.id)?.label||d.id;
      const select=document.createElement('select');select.setAttribute('aria-label','État '+name.textContent);
      for(const [v,label]of [['unknown','INCONNU'],['on',d.on],['off',d.off]]){const o=document.createElement('option');o.value=v;o.textContent=label;o.selected=v===(d.state.active===true?'on':d.state.active===false?'off':'unknown');select.append(o);}
      select.disabled=!connected;select.onchange=()=>send('indicator',JSON.stringify({id:d.id,value:select.value==='unknown'?null:select.value==='on'})).then(()=>toast('État synchronisé : '+name.textContent)).catch(e=>toast(e.message));row.append(name,select);g.append(row);
    }c.append(g);
    const note=document.createElement('p');note.className='indicator-note';note.textContent=state?.contextHint||'';c.append(note);
  }
  function bindingsPage(c){
    c.append(pageHead('COMMANDES & RACCOURCIS','Associez les commandes à vos raccourcis en jeu. Exemple : kb1_lalt+n. Aucun raccourci n’est inventé.',false));
    c.append(notice('PORTES : déverrouiller ne les ouvre pas. Avec la télémétrie active, aucune touche n’est nécessaire. Sinon, affectez une touche à l’ouverture/fermeture de toutes les portes dans Star Citizen, puis renseignez la même ici (kb1_…) ou exportez votre profil. Aucun raccourci par défaut n’existe pour cette action.'));
    const search=document.createElement('input');search.type='text';search.className='search-input';search.placeholder='Rechercher une commande…';search.setAttribute('aria-label','Rechercher une commande');search.value=bindingFilter;c.append(search);
    const list=document.createElement('div');list.className='binding-list';c.append(list);
    function draw(){list.replaceChildren();for(const a of (state?.actions||[]).filter(a=>(a.label+' '+(actionLabels[a.id]||'')+' '+a.page).toLowerCase().includes(search.value.toLowerCase()))){
      const row=document.createElement('form');row.className='binding-row';row.dataset.binding=a.id;
      const name=document.createElement('strong');name.textContent=actionLabels[a.id]||a.label;const source=document.createElement('span');source.textContent=a.source;
      const lab=document.createElement('label');lab.textContent='Raccourci clavier';const input=document.createElement('input');input.type='text';input.value=a.input||'';input.placeholder='kb1_lalt+n';input.setAttribute('aria-label','Raccourci '+name.textContent);lab.append(input);
      const duration=document.createElement('label');duration.textContent='Durée (ms)';const ms=document.createElement('input');ms.type='number';ms.min=a.minimumPressMs||30;ms.max=a.maximumPressMs||1500;ms.value=a.pressMs||Math.max(90,a.minimumPressMs||30);ms.title='Plage compatible : '+ms.min+'–'+ms.max+' ms';duration.append(ms);
      const save=document.createElement('button');save.type='submit';save.textContent='ENREGISTRER';save.disabled=!connected;const reset=document.createElement('button');reset.type='button';reset.textContent='RÉINITIALISER';reset.disabled=!connected;
      row.onsubmit=e=>{e.preventDefault();send('binding',JSON.stringify({id:a.id,input:input.value.trim(),pressMs:Number(ms.value)})).then(()=>toast('Raccourci enregistré : '+name.textContent)).catch(e=>toast(e.message));};
      reset.onclick=()=>send('binding',JSON.stringify({id:a.id,input:null})).then(()=>{renderKey='';render();toast('Raccourci réinitialisé.');}).catch(e=>toast(e.message));row.append(name,source,lab,duration,save,reset);list.append(row);
    }}search.oninput=()=>{bindingFilter=search.value;draw();};draw();
  }
  function notice(text){const n=document.createElement('div');n.className='notice';n.textContent=text;return n;}
  function escapeHtml(v){return String(v??'').replace(/[&<>'"]/g,ch=>({'&':'&amp;','<':'&lt;','>':'&gt;',"'":'&#39;','"':'&quot;'}[ch]));}
  cockpit=window.AsterionCockpit({send,raw,open:p=>{page=p;renderKey='';render();},configure:id=>{bindingFilter=actionLabels[id]||(state?.actions||[]).find(a=>a.id===id)?.label||'';page='Bindings';renderKey='';render();toast('Aucune touche pour cette commande : règle-la ici, la même que dans le jeu.');},hold:startHold,cancelHold,holding:()=>!!hold});
  $('settingsButton').onclick=()=>{page=page==='Settings'?'Home':'Settings';renderKey='';render();};
  $('retryButton').onclick=()=>{backoff=800;connect();};
  window.addEventListener('blur',cancelHold);document.addEventListener('visibilitychange',()=>{if(document.hidden)cancelHold();});window.addEventListener('pagehide',()=>{cancelHold();clearTimeout(retry);clearInterval(ping);ws?.close();});window.addEventListener('resize',()=>{if(page!=='Home'){renderKey='';render();}});
  const tick=()=>{$('clock').textContent=new Date().toLocaleTimeString('fr-FR',{hour:'2-digit',minute:'2-digit'});};tick();setInterval(tick,1000);
  // FPS measured by iCUE (frame generation included). iCUE injects its plugins late, or never in a browser.
  function icueFps(){
    const f=window.plugins?.Fpsdataprovider;if(!f)return false;let on=false,value=null,proc='';
    const show=()=>cockpit.fps(on&&value>0&&(!proc||/star\s?citizen/i.test(proc))?value:null);
    f.asyncResponse?.connect((id,v)=>{if(id===9001)value=Number(v);else if(id===9002)on=!!v;else if(id===9003)proc=String(v||'');show();});
    f.fpsUpdated?.connect(v=>{value=Number(v);on=true;show();});f.fpsAvailabilityChanged?.connect(v=>{on=!!v;show();});f.processChanged?.connect(v=>{proc=String(v||'');show();});
    f.getCurrentFps?.(9001);f.getFpsAvailable?.(9002);f.getCurrentProcess?.(9003);return true;
  }
  let fpsTries=0;const fpsTimer=setInterval(()=>{if(icueFps()||++fpsTries>40)clearInterval(fpsTimer);},250);
  cockpit.show(true);render();if(tablet&&!tablet.full)tablet.refused();else{connect();tablet?.welcome();}
})();

