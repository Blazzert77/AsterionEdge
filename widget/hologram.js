'use strict';
// 3D holograms of the current ship and of the player on foot.
// Models are the player's own files, read by the Companion from %LocalAppData%\AsterionEdge\hologrammes (GET /hologram/<class>,
// personnage.glb for the player). Asterion ships none: without a local file it draws its own simple model.
// The game sends no pitch or roll. The attitude is worked out from heading, speed and climb: an impression, not a copy.
window.AsterionHologram=(()=>{
  const A=window.AsterionThree;
  const webgl=(()=>{try{const c=document.createElement('canvas');return !!(c.getContext('webgl2')||c.getContext('webgl'));}catch{return false;}})();
  if(!A||!webgl)return null;
  const {THREE,GLTFLoader,MeshoptDecoder}=A;
  const served=document.documentElement.dataset.tablet==='1'||['127.0.0.1','localhost'].includes(location.hostname);
  const base=served?'':'http://127.0.0.1:32147/';
  const still=matchMedia('(prefers-reduced-motion: reduce)');
  const loader=new GLTFLoader();loader.setMeshoptDecoder(MeshoptDecoder);
  const D=Math.PI/180,clamp=(x,a,b)=>Math.max(a,Math.min(b,x)),wrap=d=>((d%360)+540)%360-180;
  const store={get:k=>{try{return localStorage.getItem(k);}catch{return null;}},set:(k,v)=>{try{v==null?localStorage.removeItem(k):localStorage.setItem(k,v);}catch{}}};

  // ---- Materials -------------------------------------------------------------------------------------------------
  const NOISE=`float h3(vec3 p){return fract(sin(dot(p,vec3(12.9898,78.233,37.719)))*43758.5453);}
float n3(vec3 p){vec3 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
 return mix(mix(mix(h3(i),h3(i+vec3(1,0,0)),f.x),mix(h3(i+vec3(0,1,0)),h3(i+vec3(1,1,0)),f.x),f.y),
            mix(mix(h3(i+vec3(0,0,1)),h3(i+vec3(1,0,1)),f.x),mix(h3(i+vec3(0,1,1)),h3(i+vec3(1,1,1)),f.x),f.y),f.z);}`;
  const VERT=`varying vec3 vN;varying vec3 vV;varying vec3 vP;
void main(){vP=position;vN=normalize(normalMatrix*normal);vec4 mv=modelViewMatrix*vec4(position,1.0);vV=normalize(-mv.xyz);gl_Position=projectionMatrix*mv;}`;
  // Ship-space position: the same spot of the hull keeps the same pattern whatever the attitude or the file's own units.
  const HOLO_VERT=`uniform mat4 uToShip;varying vec3 vN;varying vec3 vV;varying vec3 vP;
void main(){vec4 wp=modelMatrix*vec4(position,1.0);vP=(uToShip*wp).xyz;vN=normalize(normalMatrix*normal);vec4 mv=viewMatrix*wp;vV=normalize(-mv.xyz);gl_Position=projectionMatrix*mv;}`;
  function holoMaterial(scale){
    return new THREE.ShaderMaterial({
      uniforms:{uColor:{value:new THREE.Color('#4cb3ff')},uTime:{value:0},uOpacity:{value:1},uDissolve:{value:0},uFlash:{value:0},uDamage:{value:0},uScale:{value:scale},uToShip:{value:new THREE.Matrix4()},uBody:{value:0},uInjA:{value:new THREE.Vector3()},uInjB:{value:new THREE.Vector3()}},
      vertexShader:HOLO_VERT,
      fragmentShader:`uniform vec3 uColor;uniform float uTime,uOpacity,uDissolve,uFlash,uDamage,uScale,uBody;uniform vec3 uInjA,uInjB;varying vec3 vN;varying vec3 vV;varying vec3 vP;${NOISE}
void main(){
 vec3 q=vP*uScale;
 float nz=n3(q*7.0);
 if(nz<uDissolve)discard;
 float edge=uDissolve>0.0?smoothstep(uDissolve+0.09,uDissolve,nz):0.0;
 float fr=pow(1.0-abs(dot(normalize(vN),normalize(vV))),2.0);
 float scan=0.78+0.22*sin(q.y*90.0-uTime*3.0);
 vec3 c=mix(uColor,vec3(1.0),uFlash*0.55)+edge*vec3(1.0,0.55,0.2)*1.6;
 float a=clamp((0.08+fr*0.9)*scan*uOpacity+edge,0.0,1.0);
 // Damage: the game gives one figure for the whole hull. Burnt patches spread over the model as it drops,
 // always on the same spots for a given ship, until the whole hull is red.
 if(uDamage>0.005){
  float pn=0.62*n3(q*3.2+vec3(4.1,1.3,7.7))+0.38*n3(q*9.0+vec3(2.9,8.2,0.6));
  float th=0.78-uDamage*0.62;
  float burnt=smoothstep(th,th+0.05,pn);
  float rim=burnt*(1.0-smoothstep(th+0.05,th+0.13,pn));
  float flick=0.86+0.14*sin(uTime*2.6+pn*22.0);
  vec3 red=vec3(1.0,0.22,0.27)*(0.6+fr*1.5+rim*1.3)*flick;
  c=mix(c,red,burnt*0.92);
  a=max(a,clamp(burnt*(0.16+fr*0.5+rim*0.45)*uOpacity,0.0,1.0));
 }
 // On foot: each limb takes the colour of its injury (tier 1 amber, 2 orange, 3 red), found by height and side.
 // Feet at 0, head at 1, facing +Z: the player's left is +X.
 if(uBody>0.5){
  float t=q.y>0.86?uInjA.x:q.y<0.47?(q.x>0.0?uInjB.y:uInjB.z):abs(q.x)>0.13?(q.x>0.0?uInjA.z:uInjB.x):uInjA.y;
  if(t>0.5){
   vec3 tc=t<1.5?vec3(1.0,0.78,0.32):t<2.5?vec3(1.0,0.52,0.2):vec3(1.0,0.22,0.27);
   float beat=0.8+0.2*sin(uTime*(2.0+t*1.6));
   c=mix(c,tc*(0.6+fr*1.4)*beat,0.85);a=max(a,clamp((0.22+fr*0.6)*uOpacity,0.0,1.0));
  }
 }
 gl_FragColor=vec4(c*a,a);}`,
      transparent:true,depthWrite:false,blending:THREE.AdditiveBlending,side:THREE.DoubleSide});
  }
  function shieldMaterial(){
    return new THREE.ShaderMaterial({
      uniforms:{uFaces:{value:new THREE.Vector4(1,1,1,1)},uBurst:{value:new THREE.Vector4()},uOn:{value:1},uTime:{value:0},uColor:{value:new THREE.Color('#4cb3ff')}},
      vertexShader:VERT,
      fragmentShader:`uniform vec4 uFaces,uBurst;uniform float uOn,uTime;uniform vec3 uColor;varying vec3 vN;varying vec3 vV;varying vec3 vP;
void main(){
 vec3 d=normalize(vP);
 vec4 w=vec4(max(d.z,0.0),max(-d.z,0.0),max(d.x,0.0),max(-d.x,0.0))+0.0001; // front, back, left, right
 float s=dot(w,uFaces)/dot(w,vec4(1.0));float b=dot(w,uBurst)/dot(w,vec4(1.0));
 vec3 c=s>0.5?uColor:s>0.25?vec3(1.0,0.72,0.3):vec3(1.0,0.35,0.4);
 c=mix(c,vec3(1.0,0.3,0.35),b);
 float fr=pow(1.0-abs(dot(normalize(vN),normalize(vV))),3.0);
 float hex=0.85+0.15*sin(d.x*40.0+uTime)*sin(d.y*40.0)*sin(d.z*40.0);
 float a=(fr*0.42*s*hex+b*0.6*fr)*uOn+b*0.12;
 gl_FragColor=vec4(c*a,a);}`,
      transparent:true,depthWrite:false,blending:THREE.AdditiveBlending,side:THREE.FrontSide});
  }
  const glow=color=>new THREE.MeshBasicMaterial({color,transparent:true,opacity:.7,blending:THREE.AdditiveBlending,depthWrite:false,side:THREE.DoubleSide});

  // ---- Asterion's own models (used when the player has no file for this ship) ------------------------------------
  function own(ground){
    const g=new THREE.Group();const add=(geo,x=0,y=0,z=0,rx=0,ry=0,rz=0)=>{const m=new THREE.Mesh(geo);m.position.set(x,y,z);m.rotation.set(rx,ry,rz);g.add(m);};
    if(ground==='body'){ // a standing figure, 1.8 tall, facing +Z
      add(new THREE.SphereGeometry(.11,20,14),0,1.66,0);add(new THREE.CylinderGeometry(.045,.05,.08,10),0,1.53,0);
      add(new THREE.CapsuleGeometry(.17,.34,6,14),0,1.23,0);add(new THREE.CapsuleGeometry(.15,.08,6,14),0,.95,0);
      for(const x of [1,-1]){
        add(new THREE.CapsuleGeometry(.05,.27,4,10),x*.25,1.28,0,0,0,x*.18);add(new THREE.CapsuleGeometry(.045,.25,4,10),x*.3,.98,.03,0,0,x*.08);
        add(new THREE.CapsuleGeometry(.07,.36,4,10),x*.1,.62,0);add(new THREE.CapsuleGeometry(.055,.34,4,10),x*.1,.22,0);
        add(new THREE.BoxGeometry(.09,.05,.2),x*.1,.03,.04);
      }
      return g;
    }
    if(ground){
      add(new THREE.BoxGeometry(.9,.32,1.5),0,.1,0);add(new THREE.BoxGeometry(.7,.26,.6),0,.4,-.1);
      for(const [x,z] of [[.5,.5],[-.5,.5],[.5,-.5],[-.5,-.5]])add(new THREE.CylinderGeometry(.22,.22,.18,18),x,-.08,z,0,0,Math.PI/2);
      return g;
    }
    add(new THREE.CylinderGeometry(.13,.2,1.2,10),0,0,0,Math.PI/2);add(new THREE.ConeGeometry(.13,.45,10),0,0,.82,Math.PI/2);
    add(new THREE.SphereGeometry(.12,12,8,0,Math.PI*2,0,Math.PI/2),0,.1,.35);
    const wing=new THREE.Shape([new THREE.Vector2(.14,.25),new THREE.Vector2(.9,-.2),new THREE.Vector2(.9,-.38),new THREE.Vector2(.14,-.42)]);
    const wg=new THREE.ExtrudeGeometry(wing,{depth:.04,bevelEnabled:false});
    add(wg,0,-.02,0,Math.PI/2);const left=new THREE.Mesh(wg);left.rotation.set(Math.PI/2,0,0);left.scale.x=-1;left.position.y=-.02;g.add(left);
    for(const x of [.15,-.15]){add(new THREE.CylinderGeometry(.09,.11,.42,10),x,0,-.62,Math.PI/2);add(new THREE.BoxGeometry(.03,.28,.3),x*1.6,.16,-.5);}
    return g;
  }

  // ---- Loading ---------------------------------------------------------------------------------------------------
  const cache=new Map(); // ship class -> Promise<Object3D|null>, a few at most
  function fetchModel(cls){
    if(cache.has(cls))return cache.get(cls);
    const p=fetch(base+'hologram/'+encodeURIComponent(cls),{cache:'no-store'})
      .then(r=>r.ok?r.arrayBuffer():null)
      .then(buf=>buf&&new Promise((ok,no)=>loader.parse(buf,'',g=>ok(g.scene),no)))
      .catch(e=>{console.warn('Asterion hologram: '+cls+' not shown',e);return null;});
    cache.set(cls,p);
    while(cache.size>3){const [k,old]=cache.entries().next().value;cache.delete(k);old.then(dispose);}
    return p;
  }
  function dispose(o){o?.traverse?.(m=>{m.geometry?.dispose?.();});}
  // Centres a model, scales it to about 1.7 units long and turns its longest side towards +Z (the nose).
  function prepare(src,flip,body){
    const pivot=new THREE.Group(),inner=src.clone(true);
    const box=new THREE.Box3().setFromObject(inner),size=box.getSize(new THREE.Vector3()),centre=box.getCenter(new THREE.Vector3());
    if(body){ // feet on the base, 1.7 tall, ship-space units of its height
      inner.position.set(-centre.x,-box.min.y,-centre.z);const turn=new THREE.Group();turn.add(inner);if(flip)turn.rotation.y=Math.PI;
      const tall=size.y||1,mat=holoMaterial(1/tall);mat.uniforms.uBody.value=1;
      inner.traverse(m=>{if(m.isMesh||m.isSkinnedMesh){if(!m.geometry.attributes.normal)m.geometry.computeVertexNormals();m.material=mat;m.frustumCulled=false;}});
      pivot.add(turn);pivot.scale.setScalar(1.7/tall);pivot.position.y=-.72;pivot.userData={mat,size:size.clone().multiplyScalar(1.7/tall),body:true};
      return pivot;
    }
    inner.position.sub(centre);const turn=new THREE.Group();turn.add(inner);
    if(size.x>size.z*1.15)turn.rotation.y=Math.PI/2;
    if(flip)turn.rotation.y+=Math.PI;
    const big=Math.max(size.x,size.y,size.z)||1,mat=holoMaterial(1/big);
    inner.traverse(m=>{if(m.isMesh||m.isSkinnedMesh){if(!m.geometry.attributes.normal)m.geometry.computeVertexNormals();m.material=mat;m.frustumCulled=false;}});
    pivot.add(turn);pivot.scale.setScalar(1.7/big);pivot.userData={mat,size:size.clone().multiplyScalar(1.7/big),turned:turn.rotation.y};
    return pivot;
  }

  // ---- One hologram on screen ------------------------------------------------------------------------------------
  function create(host,mode='ship'){
    const foot=mode==='body';
    const canvas=document.createElement('canvas');canvas.className='c-holo';canvas.setAttribute('aria-hidden','true');host.prepend(canvas);
    const renderer=new THREE.WebGLRenderer({canvas,alpha:true,antialias:true,powerPreference:'low-power'});
    renderer.setPixelRatio(Math.min(devicePixelRatio||1,2));renderer.setClearColor(0,0);
    const scene=new THREE.Scene(),camera=new THREE.PerspectiveCamera(32,1,.1,50);if(foot){camera.position.set(.9,.5,3.6);camera.lookAt(0,.2,0);}else{camera.position.set(2.4,1.35,3.0);camera.lookAt(0,-.22,0);}
    const rig=new THREE.Group();scene.add(rig); // attitude
    const holder=new THREE.Group();rig.add(holder); // the model

    // Base: compass rings that turn with the heading, and a pulse for threats.
    const deck=new THREE.Group();deck.position.y=-.72;deck.scale.setScalar(foot?.5:.78);scene.add(deck);
    const ring1=new THREE.Mesh(new THREE.RingGeometry(1.08,1.11,96),glow('#4cb3ff'));ring1.rotation.x=-Math.PI/2;deck.add(ring1);
    const ring2=new THREE.Mesh(new THREE.RingGeometry(.7,.715,96),glow('#4cb3ff'));ring2.rotation.x=-Math.PI/2;ring2.material.opacity=.35;deck.add(ring2);
    const alarm=new THREE.Mesh(new THREE.RingGeometry(1.14,1.22,96),glow('#ff5a67'));alarm.rotation.x=-Math.PI/2;alarm.material.opacity=0;deck.add(alarm);
    const compass=new THREE.Group();deck.add(compass);
    {const pts=[];for(let i=0;i<72;i++){const a=i*5*D,r0=i%18===0?.94:i%2?1.02:.99;pts.push(Math.sin(a)*r0,0,Math.cos(a)*r0,Math.sin(a)*1.07,0,Math.cos(a)*1.07);}
      const geo=new THREE.BufferGeometry();geo.setAttribute('position',new THREE.Float32BufferAttribute(pts,3));
      compass.add(new THREE.LineSegments(geo,new THREE.LineBasicMaterial({color:'#4cb3ff',transparent:true,opacity:.55,blending:THREE.AdditiveBlending,depthWrite:false})));
      const north=new THREE.Mesh(new THREE.ConeGeometry(.04,.1,3),glow('#ffb84d'));north.rotation.x=Math.PI/2;north.position.set(0,0,1.14);compass.add(north);}

    // Shield bubble, quantum rings, particles.
    const shieldMat=shieldMaterial(),shield=new THREE.Mesh(new THREE.SphereGeometry(1,48,32),shieldMat);rig.add(shield);shield.visible=!foot;
    const quantum=new THREE.Group();rig.add(quantum);
    const qRings=[.98,1.1,1.22].map((r,i)=>{const m=new THREE.Mesh(new THREE.TorusGeometry(r,.008,6,128),glow('#8f7dff'));m.rotation.set(i*.9+.3,i*1.3,0);m.material.opacity=0;quantum.add(m);return m;});
    const N=260,pPos=new Float32Array(N*3),pVel=new Float32Array(N*3),pLife=new Float32Array(N),pGeo=new THREE.BufferGeometry();
    pGeo.setAttribute('position',new THREE.BufferAttribute(pPos,3));
    const pMat=new THREE.PointsMaterial({color:'#ff7a5a',size:.035,transparent:true,opacity:.95,blending:THREE.AdditiveBlending,depthWrite:false});
    const sparks=new THREE.Points(pGeo,pMat);sparks.frustumCulled=false;rig.add(sparks);let nextSpark=0;
    function burst(dir,count,speed,color,spread=1){pMat.color.set(color);for(let k=0;k<count;k++){const i=nextSpark=(nextSpark+1)%N;
      const v=new THREE.Vector3(Math.random()-.5,Math.random()-.5,Math.random()-.5).multiplyScalar(spread).add(dir).normalize();
      pPos.set([v.x*.9,v.y*.6,v.z*.9],i*3);v.multiplyScalar(speed*(.4+Math.random()));pVel.set([v.x,v.y,v.z],i*3);pLife[i]=1;}}

    const s={cls:null,model:null,ownModel:null,ground:null,heading:null,at:0,rate:0,roll:0,pitch:0,yaw:0,target:{roll:0,pitch:0,yaw:0},
      color:new THREE.Color('#4cb3ff'),want:new THREE.Color('#4cb3ff'),health:null,flash:0,faces:[1,1,1,1],armed:[false,false,false,false],burst:[0,0,0,0],
      shieldsOn:1,damage:0,shown:0,injA:[0,0,0],injB:[0,0,0],pulse:0,qState:'Idle',q:0,dissolve:0,dying:false,threat:0,visible:false,accentAt:0,accent:'#4cb3ff',flip:false};

    function setModel(obj){
      if(s.model)holder.remove(s.model);s.model=obj;holder.add(obj);
      const sz=obj.userData.size||new THREE.Vector3(1.4,.5,1.7);shield.scale.set(Math.max(sz.x,.6)*.66,Math.max(sz.y,.35)*.9,Math.max(sz.z,.6)*.66);
      s.dissolve=0;s.dying=false;
    }
    function useOwn(){const o=prepare(own(foot?'body':s.ground),false,foot);s.ownModel=o;setModel(o);}
    function choose(cls,ground){
      if(cls===s.cls&&ground===s.ground)return;s.cls=cls;s.ground=ground;s.flip=store.get('asterion.holo.flip.'+cls)==='1';
      useOwn();
      if(!cls)return;
      fetchModel(cls.toLowerCase()).then(src=>{if(src&&s.cls===cls)setModel(prepare(src,s.flip,foot));});
    }
    // Long press on the hologram: turn the model round when its nose points the wrong way. Remembered per ship.
    let press=null;
    canvas.addEventListener('pointerdown',()=>{clearTimeout(press);press=setTimeout(()=>{if(!s.cls)return;s.flip=!s.flip;store.set('asterion.holo.flip.'+s.cls,s.flip?'1':null);const c=s.cls;s.cls=null;choose(c,s.ground);},800);});
    for(const ev of ['pointerup','pointerleave','pointercancel'])canvas.addEventListener(ev,()=>clearTimeout(press));

    function accent(){const now=performance.now();if(now-s.accentAt>2000){s.accentAt=now;const v=getComputedStyle(host).getPropertyValue('--accent').trim();if(/^(#[0-9a-f]{3,8}|rgb)/i.test(v))s.accent=v;}return s.accent;}

    // Called with each cockpit message.
    function update(d){
      if(foot){
        const b=d?.body;s.visible=!!b&&!d.ship;canvas.style.visibility=s.visible?'visible':'hidden';if(!s.visible)return;
        choose('personnage',false);
        const inj=d.kit?.injuries||{},n=k=>inj[k]||0;s.injA=[n('head'),n('torso'),n('leftArm')];s.injB=[n('rightArm'),n('leftLeg'),n('rightLeg')];
        const h=b.health;if(h!=null&&s.health!=null&&h<s.health-.004)s.flash=1;
        if(h===0&&s.health>0&&!s.dying){s.dying=true;burst(new THREE.Vector3(0,.5,0),N,1,'#ff8a4d',2);}
        if(h!=null&&h>0&&s.dying){s.dying=false;s.dissolve=0;}
        s.health=h;s.pulse=b.pulse||0;s.want.set(accent());s.damage=0;s.faces=[0,0,0,0];s.shieldsOn=0;s.qState='Idle';
        s.threat=0;return;
      }
      const ship=d?.ship;s.visible=!!ship;canvas.style.visibility=ship?'visible':'hidden';if(!ship||ship===s.last)return;s.last=ship; // once per message from the game
      choose(ship.cls||ship.name||'',!!ship.ground);
      const now=performance.now(),speed=Math.abs(ship.speed||0);
      if(s.heading!=null&&now>s.at){const dt=(now-s.at)/1000;if(dt<3){const r=wrap(ship.heading-s.heading)/dt;s.rate+=(clamp(r,-120,120)-s.rate)*.35;}else s.rate=0;}
      s.heading=ship.heading;s.at=now;
      const flying=!ship.landed&&!ship.ground&&speed>3,fade=clamp(speed/60,0,1);
      s.target.roll=flying?clamp(s.rate*1.4,-42,42)*fade*D:0;
      s.target.yaw=flying?clamp(-s.rate*.25,-14,14)*fade*D:0;
      s.target.pitch=flying?-clamp(Math.atan2(ship.climb||0,Math.max(speed,1))/D,-30,30)*D:0;
      compass.rotation.y=(ship.heading||0)*D;
      // Hull: burnt patches that spread with damage, a flash and a shake on each hit, and the ship comes apart at zero.
      const h=ship.health;
      if(h!=null&&s.health!=null&&h<s.health-.004)s.flash=1;
      if(h===0&&s.health>0&&!s.dying){s.dying=true;burst(new THREE.Vector3(0,.3,0),N,1.4,'#ff8a4d',2.2);}
      if(h!=null&&h>0&&s.dying){s.dying=false;s.dissolve=0;}
      s.health=h;
      s.want.set(accent());s.damage=h==null?0:clamp(1-h,0,1);
      // Shields: order of the game's faces is front, back, left, right (one face: all of it; two: front and back).
      const f=ship.faces||[],n=f.length,faces=n===0?[0,0,0,0]:n===1?[f[0],f[0],f[0],f[0]]:n===2?[f[0],f[1],(f[0]+f[1])/2,(f[0]+f[1])/2]:[f[0],f[1],f[2],f[3]];
      s.shieldsOn=d.states?.shields===false||n===0?0:1;
      const dirs=[[0,0,1],[0,0,-1],[1,0,0],[-1,0,0]];
      faces.forEach((x,i)=>{if(x>.3)s.armed[i]=true;else if(s.armed[i]&&x<=.05&&s.shieldsOn){s.armed[i]=false;s.burst[i]=1;burst(new THREE.Vector3(...dirs[i]),70,1.1,'#ff5a67',.9);}});
      s.faces=faces;
      s.qState=ship.quantum?.state||'Idle';
      s.threat=(d.alerts||[]).some(a=>a.kind==='missile')||['minor','major'].includes(ship.lamps?.misl)?1:0;
    }

    // ---- Drawing, about 30 frames a second, nothing while hidden ---------------------------------------------------
    let raf=0,last=0,t=0,w=0,hgt=0;
    function size(){const W=host.clientWidth||320,H=host.clientHeight||336;if(W!==w||H!==hgt){w=W;hgt=H;renderer.setSize(W,H,false);camera.aspect=W/H;camera.updateProjectionMatrix();}}
    function frame(now){
      raf=requestAnimationFrame(frame);
      if(!host.isConnected){destroy();return;}
      if(document.hidden||!s.visible||now-last<33)return;
      const dt=Math.min(.1,(now-last)/1000);last=now;t+=dt;const calm=still.matches,k=calm?1:1-Math.exp(-dt*4);size();
      s.roll+=(s.target.roll-s.roll)*k;s.pitch+=(s.target.pitch-s.pitch)*k;s.yaw+=(s.target.yaw-s.yaw)*k;
      if(foot)rig.rotation.set(0,calm?0:Math.sin(t*.3)*.35,0);else rig.rotation.set(s.pitch,s.yaw+(calm?0:Math.sin(t*.25)*.06),s.roll,'YXZ');rig.position.y=calm?0:Math.sin(t*1.1)*.025;const shake=calm?0:s.flash*.04;rig.position.x=Math.sin(t*57)*shake;rig.position.z=Math.cos(t*43)*shake;
      s.color.lerp(s.want,calm?1:.08);s.flash=Math.max(0,s.flash-dt*2.5);
      if(s.dying)s.dissolve=Math.min(1.05,s.dissolve+dt/2.4);
      const mat=s.model?.userData.mat;if(mat){const u=mat.uniforms;s.model.updateMatrixWorld(true);u.uToShip.value.copy(s.model.matrixWorld).invert();u.uTime.value=t;u.uColor.value.copy(s.color);u.uFlash.value=s.flash;u.uDissolve.value=s.dissolve;s.shown+=(s.damage-s.shown)*(calm?1:Math.min(1,dt*3));u.uDamage.value=s.shown;u.uInjA.value.set(...s.injA);u.uInjB.value.set(...s.injB);if(foot&&!calm&&s.pulse>0){const beat=Math.pow(Math.max(0,Math.sin(t*Math.PI*s.pulse/60)),12);u.uOpacity.value+=beat*.25;}u.uOpacity.value=.9+(calm?0:Math.sin(t*7)*.04);}
      const su=shieldMat.uniforms;su.uTime.value=t;su.uColor.value.set(accent());su.uOn.value+=(s.shieldsOn-su.uOn.value)*k;
      for(let i=0;i<4;i++){s.burst[i]=Math.max(0,s.burst[i]-dt*1.3);}
      su.uFaces.value.set(...s.faces.map(x=>s.dying?0:x));su.uBurst.value.set(...s.burst);
      // Quantum: rings gather while aligning and spin fast while travelling.
      const qw=s.qState==='Traveling'?1:s.qState==='Aligning'?.55:0;s.q+=(qw-s.q)*k;
      qRings.forEach((r,i)=>{r.material.opacity=s.q*.45;if(!calm){r.rotation.z+=dt*(.4+s.q*3)*(i%2?-1:1);r.rotation.x+=dt*.2*s.q;}});
      if(s.qState==='Traveling'&&!calm&&Math.random()<.7)burst(new THREE.Vector3(0,0,1),3,-2.2,'#a99bff',.15);
      // Threat pulse on the base ring.
      alarm.material.opacity=s.threat?(calm?.6:.35+.35*Math.sin(t*9)):Math.max(0,alarm.material.opacity-dt*2);
      // Sparks.
      for(let i=0;i<N;i++){if(pLife[i]<=0){pPos[i*3+1]=99;continue;}pLife[i]-=dt*.8;for(let j=0;j<3;j++)pPos[i*3+j]+=pVel[i*3+j]*dt;}
      pGeo.attributes.position.needsUpdate=true;pMat.opacity=.9;
      renderer.render(scene,camera);
    }
    raf=requestAnimationFrame(frame);
    function destroy(){cancelAnimationFrame(raf);renderer.dispose();scene.traverse(o=>{o.geometry?.dispose?.();});canvas.remove();}
    return {update,destroy,canvas};
  }
  return {create};
})();
