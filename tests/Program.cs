using Asterion.Core;
using Asterion.Core.Telemetry;
using System.Text.Json;
using System.Xml;

int passed=0; List<string> failed=[];
void Test(string name,Action test){try{test();Console.WriteLine("PASS "+name);passed++;}catch(Exception e){Console.WriteLine("FAIL "+name+": "+e.Message);failed.Add(name);}}
void Assert(bool condition,string reason="Assertion failed"){if(!condition)throw new Exception(reason);}
Test("Bindings: player wrapper, keyboard, unsupported device and explicit unbind",()=>{
 var b=Bindings.Parse("<ActionMaps><ActionProfiles><actionmap name='player'><action name='inventory'><rebind input='kb1_tab'/></action><action name='foo'><rebind input='js1_button1'/></action><action name='bar'><rebind input=''/></action></actionmap></ActionProfiles></ActionMaps>");
 Assert(b.Count==3&&b[0].Status=="BOUND"&&b[1].Status=="UNSUPPORTED INPUT"&&b[2].Status=="UNBOUND");});
Test("Bindings: exported profile and modifier chord",()=>{var b=Bindings.Parse("<ActionMaps><actionmap name='spaceship'><action name='gear'><rebind input='kb1_lalt+n'/></action></actionmap></ActionMaps>");Assert(b.Single().Status=="BOUND");Assert(KeyChord.TryParse(b[0].Input,out var k)&&k.ScanCodes.SequenceEqual(new ushort[]{56,49}));});
Test("Bindings: never guess unsupported input",()=>{foreach(var input in new[]{"n","kb1_mouse1","js1_button2","kb1_lalt+unknown","kb1_n+n","kb1_"})Assert(!KeyChord.TryParse(input,out _));});
Test("Bindings: reject XML external entities",()=>{try{Bindings.Parse("<!DOCTYPE foo [<!ENTITY xxe SYSTEM 'file:///secret'>]><ActionMaps>&xxe;</ActionMaps>");throw new Exception("DTD accepted");}catch(XmlException){}});
Test("Bindings: reject complex activation",()=>Assert(Bindings.Parse("<ActionMaps><actionmap name='x'><action name='y'><rebind input='kb1_n' multiTap='2'/></action></actionmap></ActionMaps>").Single().Status=="UNSUPPORTED ACTIVATION"));
Test("Input: extended keys and mouse side buttons",()=>{Assert(KeyChord.TryParse("kb1_rctrl+up",out var k)&&k.ScanCodes[1]==0x148);Assert(KeyChord.TryParse("kb1_mouse4",out k)&&k.MouseButton==1);});
Test("Game.log: client spawn defaults to on-foot",()=>Assert(GameLog.Parse("<2026-09-09T01:24:02.349Z> [CSessionManager::OnClientSpawned] Spawned!")?.Context==Context.ON_FOOT));
Test("Game.log: mission and reward events",()=>{var a=GameLog.Parse("<SHUDEvent_OnNotification> \"Contract Accepted:  Medium Cargo Haul\" MissionId:[abc]");Assert(a?.Kind=="mission_accepted"&&a.Mission=="Medium Cargo Haul");var r=GameLog.Parse("<SHUDEvent_OnNotification> Awarded 12,500 aUEC");Assert(r?.Kind=="award"&&r.Amount==12500);Assert(GameLog.Parse("<EndMission> MissionId[abc] CompletionType[Complete] Reason[Mission Ended]")?.Kind=="mission_complete");});
Test("Game.log: ignore another vehicle and unstructured text",()=>{Assert(GameLog.Parse("NPC entered RSI_Constellation") is null);Assert(GameLog.Parse("LandingArea current vehicle stowed") is null);});
Test("Game.log: session events from observed signatures",()=>{Assert(GameLog.Parse("[Notice] <Join PU> address[redacted]")?.Kind=="session");Assert(GameLog.Parse("[Notice] <SystemQuit> CSystem::Quit")?.Context==Context.UNKNOWN);});
Test("Game.log: shard and initial location from Join PU",()=>{var e=GameLog.Parse("<Join PU> address[1.2.3.4] port[64090] shard[pub_euw1_123_456] locationId[Stanton4_Orison]");Assert(e?.Shard=="pub_euw1_123_456");Assert(e?.Location=="Stanton4_Orison");var u=GameLog.Parse("<Update Shard Id> New Shard Id: pub_euw1_999_111. Old Shard Id [x]");Assert(u?.Shard=="pub_euw1_999_111");});
Test("Game.log: observed trade cash-flow",()=>{var b=GameLog.Parse("<2026-09-20T00:00:00.000Z> <CEntityComponentCommodityUIProvider::SendCommodityBuyRequest> shopName[Admin] price[12500.000000] resourceGUID[12345678-abcd] quantity[100 cSCU]");Assert(b?.Kind=="trade_buy"&&b.Amount==-12500);var s=GameLog.Parse("<2026-09-20T00:00:01.000Z> <CEntityComponentCommodityUIProvider::SendCommoditySellRequest> shopName[TDD] amount[18000.000000] resourceGUID[12345678-abcd] quantity[1]");Assert(s?.Kind=="trade_sell"&&s.Amount==18000);});
Test("Game.log: custom adapter requires local actor",()=>{var rules=new[]{new LogRule("SeatEntered", "actor=LOCAL",Context.FLIGHT,"RSI Test")};Assert(GameLog.Parse("SeatEntered actor=OTHER",rules)==null);Assert(GameLog.Parse("SeatEntered actor=LOCAL",rules)?.Ship=="RSI Test");});
Test("Game.log: invalid regex contained",()=>Assert(GameLog.Parse("local",[new("[","local",Context.FLIGHT)])==null));
Test("Context: manual override wins; AUTO resumes observed context",()=>{var m=new ContextMachine();m.Apply(new("x","",Context.FLIGHT));m.Force(Context.ON_FOOT);Assert(m.Current==Context.ON_FOOT);m.Force(null);Assert(m.Current==Context.FLIGHT);m.Reset();Assert(m.Current==Context.UNKNOWN);});
Test("Safety: tap cannot commit dangerous action",()=>{long t=0;var gate=new HoldGate(()=>t);gate.Begin("a","eject");t=100;Assert(!gate.Commit("a","eject",1800));});
Test("Safety: heartbeat hold, single use and action identity",()=>{long t=0;var gate=new HoldGate(()=>t);gate.Begin("a","eject");for(int i=0;i<12;i++){t+=150;gate.Pulse("a");}Assert(gate.Commit("a","eject",1800));Assert(!gate.Commit("a","eject",1800));gate.Begin("a","eject");t+=1800;Assert(!gate.Commit("a","power",1800));});
Test("Safety: no pulse / stalled pulse / cancel cannot commit",()=>{long t=0;var g=new HoldGate(()=>t);g.Begin("a","x");t=1800;Assert(!g.Commit("a","x",1800));g.Begin("a","x");t+=700;g.Pulse("a");Assert(!g.Commit("a","x",1800));g.Begin("a","x");g.Cancel("a");Assert(!g.Commit("a","x",1800));});
Test("Tail: initial history ignored, partial append combined, truncate recovered",()=>{
 string dir=Path.Combine(Path.GetTempPath(),"asterion-test-"+Guid.NewGuid());Directory.CreateDirectory(dir);string p=Path.Combine(dir,"Game.log");
 try{File.WriteAllText(p,"old\n");using var tail=new LogTail();tail.SetPath(p);Assert(!tail.Read(true).Any());File.AppendAllText(p,"new");Assert(!tail.Read(true).Any());File.AppendAllText(p," event\n");Assert(tail.Read(true).Single()=="new event");File.WriteAllText(p,"x\n");Assert(tail.Read(true).Single()=="x");}finally{Directory.Delete(dir,true);}});
Test("Tail: empty file followed by UTF-8 split writes",()=>{
 string dir=Path.Combine(Path.GetTempPath(),"asterion-test-"+Guid.NewGuid());Directory.CreateDirectory(dir);string p=Path.Combine(dir,"Game.log");
 try{File.WriteAllBytes(p,[]);using var tail=new LogTail();tail.SetPath(p);tail.Read(true);using(var f=new FileStream(p,FileMode.Append)){f.WriteByte(0xc3);}Assert(!tail.Read(true).Any());using(var f=new FileStream(p,FileMode.Append)){f.Write(new byte[]{0xa9,10});}Assert(tail.Read(true).Single()=="é");}finally{Directory.Delete(dir,true);}});
Test("Bindings: Star Citizen explicit unbind (kb1_ ) is UNBOUND",()=>{var b=Bindings.Parse("<ActionMaps><actionmap name='spaceship_movement'><action name='v_toggle_landing_system'><rebind input='kb1_ '/></action><action name='x'><rebind input='js1_ '/></action></actionmap></ActionMaps>");Assert(b.All(x=>x.Status=="UNBOUND"));Assert(KeyChord.TryParse("kb1_MOUSE5",out var k)&&k.MouseButton==2);});
Test("Tail: Game.log recreated with a new session header is read from the start",()=>{
 string dir=Path.Combine(Path.GetTempPath(),"asterion-test-"+Guid.NewGuid());Directory.CreateDirectory(dir);string p=Path.Combine(dir,"Game.log");
 try{File.WriteAllText(p,"<2026-09-01> Log started A\nold line\n");using var tail=new LogTail();tail.SetPath(p);Assert(!tail.Read(true).Any());File.Delete(p);Assert(!tail.Read(true).Any());File.WriteAllText(p,"<2026-09-02> Log started B\nfirst\n");var lines=tail.Read(true).ToArray();Assert(lines.Length==2&&lines[1]=="first","got "+string.Join("|",lines));
 File.WriteAllText(p,"<2026-09-03> Log started C, a longer header than before\nnext\n");lines=tail.Read(true).ToArray();Assert(lines.Length==2&&lines[1]=="next","rotation: "+string.Join("|",lines));}finally{Directory.Delete(dir,true);}});
Test("Holograms: exact name, shorter names, never a path or a bare maker",()=>{
 string dir=Path.Combine(Path.GetTempPath(),"asterion-test-"+Guid.NewGuid());Directory.CreateDirectory(dir);
 try{File.WriteAllText(Path.Combine(dir,"drak_cutlass_black.glb"),"x");File.WriteAllText(Path.Combine(dir,"drak.glb"),"x");
 Assert(Holograms.Find(dir,"DRAK_Cutlass_Black")?.EndsWith("drak_cutlass_black.glb")==true,"exact");
 Assert(Holograms.Find(dir,"DRAK_Cutlass_Black_PIR")?.EndsWith("drak_cutlass_black.glb")==true,"shorter");
 Assert(Holograms.Find(dir,"DRAK_Vulture")==null,"bare maker");
 File.WriteAllText(Path.Combine(dir,"personnage.glb"),"x");Assert(Holograms.Find(dir,"personnage")?.EndsWith("personnage.glb")==true,"player");
 foreach(var bad in new[]{"../drak_cutlass_black","drak/cutlass","C:\\x","",null})Assert(Holograms.Find(dir,bad)==null,"unsafe "+bad);
 Assert(Holograms.Find(Path.Combine(dir,"missing"),"drak_cutlass_black")==null,"no folder");}finally{Directory.Delete(dir,true);}});
Test("Body: injuries in English and French, healed by a med bed, reset at spawn",()=>{
 var b=new BodyLog();
 Assert(b.Read("<SHUDEvent_OnNotification> Added notification \"Minor Injury Detected - Left Arm - Tier 1\" [12]"),"en");
 Assert(b.Read("<SHUDEvent_OnNotification> Added notification \"Blessure détectée - Torse - Niveau 3\" [13]"),"fr");
 Assert(b.Injuries["leftArm"]==1&&b.Injuries["torso"]==3,"tiers");
 Assert(!b.Read("Added notification \"Injury Detected - Tail - Tier 2\""),"unknown part");
 Assert(b.Read("<MED BED HEAL> Actor: Someone ... Perform surgery event Success head: none torso: healed"),"heal with no handle known");
 Assert(b.Injuries.Count==0,"healed");
 b.Read("Added notification \"Injury Detected - Right Leg - Tier 2\"");Assert(b.Read("<2026> [CSessionManager::OnClientSpawned] Spawned!"),"spawn");Assert(b.Injuries.Count==0,"spawn clears");});
Test("Body: only the player's own items, moved and stored",()=>{
 var b=new BodyLog();
 Assert(!b.Read("<AttachmentReceived> Player[Me] Attachment[a, behr_rifle_ballistic_01, 101] Status[x] Port[weapon_attach_hand_right]"),"no handle yet");
 b.Read("<AccountLoginCharacterStatus_Character> Character: createdAt 1 - updatedAt 2 - geid 3 - accountId 4 - name Me - state STATE_CURRENT Handle[Me]");
 Assert(!b.Read("<AttachmentReceived> Player[Other] Attachment[a, behr_rifle_ballistic_01, 9] Port[wep_stocked_1]"),"other player");
 Assert(b.Read("<AttachmentReceived> Player[Me] Attachment[a, behr_rifle_ballistic_01, 101] Status[x] Port[wep_stocked_2]"),"stocked");
 Assert(b.Read("<AttachmentReceived> Player[Me] Attachment[a, behr_rifle_ballistic_01, 101] Status[x] Port[weapon_attach_hand_right]"),"drawn");
 Assert(b.Items.Count==1&&b.Items.ContainsKey("weapon_attach_hand_right"),"moved, not doubled");
 Assert(!b.Read("<AttachmentReceived> Player[Me] Attachment[a, optic_x, 7] Port[optics_attach]"),"not carried");
 Assert(b.Read("<StoreItem> Request[5] store 'x' [101]")&&b.Items.Count==0,"stored");
 Assert(BodyLog.Pretty("behr_rifle_ballistic_01")=="Behr Rifle Ballistic 01");});
if(args.Length>0)Test("Catalog: unique IDs, required pages, guarded risky actions",()=>{using var j=JsonDocument.Parse(File.ReadAllText(args[0]));var actions=j.RootElement.GetProperty("actions").EnumerateArray().ToArray();Assert(actions.Select(a=>a.GetProperty("id").GetString()).Distinct().Count()==actions.Length);foreach(string id in new[]{"power","eject","destruct"})Assert(actions.Single(a=>a.GetProperty("id").GetString()==id).GetProperty("dangerous").GetBoolean());foreach(string page in new[]{"Flight","Combat","FPS","Power","Targeting"})Assert(actions.Any(a=>a.GetProperty("page").GetString()==page));});
Test("Mouse-device exports: supported side buttons, no invented other inputs",()=>{
 Assert(KeyChord.TryParse("mo1_mouse4",out var a)&&a.MouseButton==1);Assert(KeyChord.TryParse("MO1_MOUSE5",out a)&&a.MouseButton==2);
 Assert(!KeyChord.TryParse("mo1_mouse1",out _));Assert(!KeyChord.TryParse("mo1_f4",out _));
});
Test("Local ship-channel joins/leaves identify boarding, not arbitrary chat channels",()=>{
 const string prefix="<SHUDEvent_OnNotification> Added notification \"";
 var e=GameLog.Parse(prefix+"Vous avez rejoint canal 'Origin M80 : Tester'.");Assert(e?.Context==Context.FLIGHT&&e.Ship=="Origin M80");
 Assert(GameLog.Parse(prefix+"Vous avez quitté  canal 'Origin M80 : Tester'.")?.Context==Context.ON_FOOT);
 Assert(GameLog.Parse(prefix+"Vous avez rejoint canal 'Global : Tester'.")==null);
 Assert(GameLog.Parse("<UpdateNotificationItem> Notification \"Vous avez rejoint canal 'Origin M80 : Tester'.")==null);
 Assert(GameLog.Parse("NPC entered RSI Perseus")==null);
 var m=new ContextMachine();m.Apply(e!);Assert(m.Source=="SHIP CHANNEL");m.Force(Context.ON_FOOT);Assert(m.Current==Context.ON_FOOT&&m.Source=="MANUAL");
});
Test("Indicators: unknown stays unknown; calibrated state persists across unrelated commands",()=>{
 var f=new CommandFeedback();f.Sent("doors");Assert(f.Get("doors").Active==null&&f.Get("doors").Touched);
 f.Calibrate("doors",false);f.Sent("doors");f.Sent("lights");f.Sent("ping");f.Sent("startup");Assert(f.Get("doors").Active==true&&f.Get("doors").Source=="ESTIMATED");
 f.Sent("doors");Assert(f.Get("doors").Active==false);f.Sent("doorlock");Assert(f.Get("doorlocks").Active==true);f.Reset();Assert(f.Get("doorlocks").Active==null);
});
Test("Indicators: every supported toggle is independent and momentary actions do not latch",()=>{
 var f=new CommandFeedback();foreach(var d in CommandFeedback.Definitions){f.Calibrate(d.Id,false);f.Sent(d.Id);Assert(f.Get(d.Id).Active==true,d.Id);}
 f.Sent("eject");Assert(f.Get("eject").Active==null);f.Sent("doorsClose");Assert(f.Get("doors").Active==false);
});
Test("Telemetry: passphrase is read from the game profile and validated",()=>{
 Assert(Passphrase.In("<Attributes><Attr name='X' value='1'/><Attr name='GameTelemetryPassphrase' value='mot de passe-1'/></Attributes>")=="mot de passe-1");
 Assert(Passphrase.In("<Attributes><Attr name='GameTelemetryPassphrase' value=''/></Attributes>")==null);Assert(Passphrase.In("<broken")==null);Assert(Passphrase.Valid("é")==null);Assert(Passphrase.Valid(new string('a',129))==null);
 Assert(Passphrase.In("<!DOCTYPE a [<!ENTITY x SYSTEM 'file:///s'>]><Attributes/>")==null);});
Test("Telemetry: truncated or foreign data is rejected, unknown fields are skipped",()=>{
 foreach(var bad in new byte[][]{[0x1a,0x05,0x01],[0xff,0xff],[0x00],[0x0b]}){try{FrameDecoder.Decode(bad);throw new Exception("accepted");}catch(InvalidDataException){}}
 Assert(FrameDecoder.Decode([0xf8,0x06,0x05,0x0a,0x02,0x08,0x07]).Sequence==7);Assert(FrameDecoder.Decode([]).Vehicle==null);});
Test("Alerts: a shield must have been up before it can fall; switched off is not fallen",()=>{
 long t=0;var c=new CockpitLogic(()=>t);var f=DemoFrames.Make("BOARD_SHIP");f.Vehicle!.ShieldFaces=[0,0,0,0];c.Update(f);Assert(c.Alerts.Count==0,"spawn with empty shields");
 f.Vehicle.ShieldFaces=[1,1,1,1];c.Update(f);f.Vehicle.ShieldFaces=[0,1,1,1];c.Update(f);Assert(c.Alerts.Single().Title=="BOUCLIER AVANT TOMBÉ");
 f.Vehicle.Power!.ShieldGenerators=false;f.Vehicle.ShieldFaces=[0,0,0,0];c.Update(f);Assert(c.Alerts.Count==0,"power off");});
Test("Alerts: short lamp flicker is ignored, missile comes first",()=>{
 long t=0;var c=new CockpitLogic(()=>t);var f=DemoFrames.Make("BOARD_SHIP");c.Update(f);f=DemoFrames.Make("DAMAGE");c.Update(f);t=1000;c.Update(f);Assert(c.Alerts.Count==0);t=1600;c.Update(f);Assert(c.Alerts.Single().Title=="RADAR : À VÉRIFIER");
 f.Vehicle!.Lamps!["misl"]=Lamp.MajorOn;c.Update(f);Assert(c.Alerts[0].Kind=="missile"&&c.Alerts.Count==2);});
Test("Pages: sitting down in gun mode does not open combat, moving into it does",()=>{
 long t=0;var c=new CockpitLogic(()=>t);var f=DemoFrames.Make("COMBAT");c.Update(f);Assert(c.Page=="vol");f.Actor!.Mode=OperatorMode.Flight;c.Update(f);f.Actor.Mode=OperatorMode.Combat;c.Update(f);Assert(c.Page=="combat");
 f.Actor.Mode=OperatorMode.Flight;t=7000;c.Update(f);Assert(c.Page=="combat");t=9000;c.Update(f);Assert(c.Page=="vol");});
Test("Alerts: a lamp already lit at boarding or on the pad raises nothing until it gets worse",()=>{
 long t=0;var c=new CockpitLogic(()=>t);var f=DemoFrames.Make("BOARD_SHIP");f.Vehicle!.Lamps!["shld"]=Lamp.MinorOn;c.Update(f);t=5000;c.Update(f);Assert(c.Alerts.Count==0);
 f.Vehicle.Lamps["shld"]=Lamp.Nominal;c.Update(f);f.Vehicle.Lamps["shld"]=Lamp.MinorOn;c.Update(f);t=7000;c.Update(f);Assert(c.Alerts.Single().Id=="sys-shld");Assert(CockpitLogic.Explain(f.Vehicle,f.Weapons,"shld",false).Contains("générateur"));
 f.Vehicle.Landed=true;c.Update(f);Assert(c.Alerts.Count==0);});
Test("Key profile: keeps every player binding, adds free keys only, never a taken one",()=>{
 const string own="<ActionMaps><ActionProfiles version='1' profileName='default'><options type='keyboard' instance='1' Product='Clavier'/><options type='joystick' instance='1'/><modifiers/><actionmap name='player_choice'><action name='pc_pit_inventory'><rebind input='kb1_tab'/></action></actionmap><actionmap name='spaceship_general'><action name='v_lock'><rebind input='js1_button4'/></action><action name='x'><rebind input='kb1_rctrl+np_1' multiTap='2'/></action></actionmap></ActionProfiles></ActionMaps>";
 var want=Enumerable.Range(0,24).Select(i=>("spaceship_general","act"+i)).ToArray();string xml=KeyProfile.Build(own,want,["kb1_rctrl+np_2"]);var rows=Bindings.Parse(xml);
 Assert(rows.Any(b=>b.Action=="pc_pit_inventory"&&b.Input=="kb1_tab")&&rows.Any(b=>b.Input=="js1_button4")&&xml.Contains("multiTap=\"2\"")&&xml.Contains("Product=\"Clavier\"")&&xml.Contains("joystick"));
 var added=rows.Where(b=>b.Action.StartsWith("act")).ToArray();Assert(added.Length==24&&added.All(b=>b.Status=="BOUND")&&added.Select(b=>b.Input).Distinct().Count()==24);Assert(!added.Any(b=>b.Input is "kb1_rctrl+np_1" or "kb1_rctrl+np_2"));
 Assert(xml.Split("name=\"spaceship_general\"").Length==2);Assert(Bindings.Parse(KeyProfile.Build(null,want,[])).Count==24);
 var catalog=File.ReadAllText(args[0]);Assert(KeyProfile.Wanted.All(id=>catalog.Contains("\"id\": \""+id+"\"")));
 // Earlier betas took the place of two shortcuts of the game: they come back, a key chosen by the player stays.
 string fixedUp=KeyProfile.Build("<ActionMaps><actionmap name='spaceship_mining'><action name='v_toggle_mining_laser_type'><rebind input='kb1_ralt+np_3'/></action></actionmap><actionmap name='spaceship_salvage'><action name='v_salvage_cycle_modifiers_focused'><rebind input='kb1_ralt+np_4'/></action><action name='v_salvage_toggle_beam_spacing_axis'><rebind input='kb1_f5'/></action></actionmap></ActionMaps>",[],[]);
 Assert(fixedUp.Contains("kb1_lalt+mouse1")&&!fixedUp.Contains("np_")&&!fixedUp.Contains("cycle_modifiers")&&fixedUp.Contains("kb1_f5"));
 Assert(KeyProfile.Outdated("<action name=\"v_toggle_mining_laser_type\">\n <rebind input=\"kb1_ralt+np_3\"/>")&&!KeyProfile.Outdated(fixedUp.Replace("\r","")));
 try{KeyProfile.Build("<!DOCTYPE a [<!ENTITY x SYSTEM 'file:///s'>]><ActionMaps/>",want,[]);throw new Exception("DTD accepted");}catch(XmlException){}});
Test("Every button of the cockpit has a key",()=>{
 string root=Path.GetDirectoryName(args[0])!,js=File.ReadAllText(Path.Combine(root,"..","widget","cockpit.js"));string grids=js[js.IndexOf("const GRIDS=")..js.IndexOf("const NAMES=")];
 var ids=System.Text.RegularExpressions.Regex.Matches(grids,"'(\\w+)'").Select(m=>m.Groups[1].Value).Concat(["salvageleft","salvageright","salvagesizeUp","salvagesizeDown","panic","attacker","hostile","weaponsUp","weaponsDown","weaponsMax","enginesUp","enginesDown","enginesMax","shieldsUp","shieldsDown","shieldsMax","coolersUp","coolersDown","balance","weapons","engines","shields","eject","destruct","starmap","camera","autoland","vtol","transform"]).Distinct().ToArray();Assert(ids.Length>55,ids.Length.ToString());
 string defaults=File.ReadAllText(Path.Combine(root,"4.10-default-keyboard.json"));foreach(string id in ids)Assert(defaults.Contains("\"id\": \""+id+"\"")||KeyProfile.Wanted.Contains(id),id);});
Test("Quantum travel is not an engine failure",()=>{
 long now=0;var logic=new CockpitLogic(()=>now);Frame F(QuantumState q,Lamp thr){var f=DemoFrames.Make("BOARD_SHIP");var l=f.Vehicle!.Lamps!;l["thr"]=thr;f.Vehicle.Quantum!.State=q;return f;}
 void Run(QuantumState q,Lamp thr,int ms){for(int i=0;i<ms;i+=500){now+=500;logic.Update(F(q,thr));}}
 Run(QuantumState.Idle,Lamp.Nominal,3000);Run(QuantumState.Traveling,Lamp.MajorOn,9000);Assert(!logic.Alerts.Any(a=>a.Id=="sys-thr"),"travel");
 Run(QuantumState.Cooldown,Lamp.MajorOn,3000);Assert(!logic.Alerts.Any(a=>a.Id=="sys-thr"),"exit");
 Run(QuantumState.Idle,Lamp.Nominal,4000);Run(QuantumState.Idle,Lamp.MajorOn,3000);Assert(logic.Alerts.Any(a=>a.Id=="sys-thr"),"real failure");
 Assert(System.Text.Json.JsonSerializer.Serialize(CockpitView.Build(F(QuantumState.Traveling,Lamp.MajorOn),"Live","vol",[],0,true)).Contains("\"thr\":\"travel\""));});
Test("QR code: same modules as a reference encoder",()=>{
 foreach(var (text,size,hash) in new[]{("http://192.168.1.42:32148/#k=01234567.0123456789abcdef0123456789abcdef",37,"48EAA5A66FEF0468391C4222EF9A10B9C3A571BFFD9B144D6EDC2467C3174241"),(new string('a',200),57,"569E7DEF24D97785E23B1D909CD539012A1E04640E86AFF6259A9B3FD276BFE2")}){
  var m=QrCode.Encode(text);Assert(m.GetLength(0)==size);var b=new System.Text.StringBuilder();foreach(bool x in m)b.Append(x?'1':'0');Assert(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.ASCII.GetBytes(b.ToString())))==hash,b.Length.ToString());}
 try{QrCode.Encode(new string('a',300));throw new Exception("accepted");}catch(ArgumentException){}});
Test("Missions: French and English notifications, objectives and endings",()=>{
 var b=new MissionBook();const string id="11111111-2222-3333-4444-555555555555",ob="aaaaaaaa-2222-3333-4444-555555555555";
 string N(string text,string o)=>$"<2026-12-19T08:40:00.000Z> [Notice] <SHUDEvent_OnNotification> Added notification \"{text}: \" [51] to queue. New queue size: 2, MissionId: [{id}], ObjectiveId: [{o}] [Team]";
 b.Apply(GameLog.Parse(N("Nouvelle mission :  Transport : petite charge",""))!,"09:40");Assert(b.Entries.Single().Title=="Transport : petite charge"&&b.Entries[0].State=="active");
 b.Apply(GameLog.Parse(N("Nouvel objectif : Livrer 3 caisses",ob))!);Assert(b.Entries.Single().Objective.EndsWith("Livrer 3 caisses"));
 b.Apply(GameLog.Parse($"<EndMission> Ending mission for player. MissionId[{id}] Player[x] PlayerId[1] CompletionType[Complete] Reason[y]")!);Assert(b.Entries[0].State=="done");
 Assert(GameLog.Parse(N("Contract Accepted:  Cargo Haul",""))!.MissionId==id);Assert(GameLog.Parse(N("Zone d'armistice",ob).Replace(id,"00000000-0000-0000-0000-000000000000"))?.MissionId==null);});
if(Environment.GetEnvironmentVariable("ASTERION_REAL_LOG") is {} real)
{
 var b=new MissionBook();foreach(var l in File.ReadLines(real)){var e=GameLog.Parse(l);if(e?.MissionId!=null)b.Apply(e);}
 foreach(var m in b.Entries)Console.WriteLine($"   {m.State,-8} {m.Title} | {m.Objective}");
}
Test("Input: numeric keypad",()=>Assert(KeyChord.TryParse("kb1_lalt+np_8",out var k)&&k.ScanCodes.SequenceEqual(new ushort[]{56,72})));
Console.WriteLine($"{passed} passed, {failed.Count} failed");return failed.Count==0?0:1;

