'use strict';
// Loads the cockpit. Inside iCUE, the files of the running Companion are used rather than those packed in the widget: they are
// always at the same version, so updating Asterion never asks for the widget to be imported again. Without Companion, the packed files are used.
(()=>{
  const served=document.documentElement.dataset.tablet==='1'||['127.0.0.1','localhost'].includes(location.hostname);
  const companion='http://127.0.0.1:32147/',scripts=['tablet.js','three.bundle.js','hologram.js','cockpit.js','app.js'];
  const load=(base,file)=>new Promise((ok,no)=>{const s=document.createElement('script');const late=base&&setTimeout(()=>{s.remove();no();},2500);s.onload=()=>{clearTimeout(late);ok();};s.onerror=()=>{clearTimeout(late);s.remove();no();};s.src=base+file;document.body.append(s);});
  const styles=base=>{for(const l of document.querySelectorAll('link[rel=stylesheet]')){const own=l.getAttribute('href'),n=l.cloneNode();n.href=base+own;n.onload=()=>l.remove();n.onerror=()=>n.remove();l.after(n);}};
  (async()=>{
    let base=served?'':companion;
    for(const file of scripts){
      try{await load(base,file);if(base&&file===scripts[0])styles(base);}
      catch{if(!base)return;base='';await load('',file).catch(()=>{});}
    }
  })();
})();
