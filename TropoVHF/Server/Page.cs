namespace TropoVHF.Server;

/// <summary>Pagina unica del server web (Leaflet dal CDN). Testi in inglese: il server è pensato per OK1CDJ e per chi lo usa fuori dall'Italia.</summary>
static class Page
{
    public const string Html = """
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{{TITLE}}</title>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/leaflet.min.css">
<script src="https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/leaflet.min.js"></script>
<style>
  :root { --bg:#0f1720; --panel:#16212c; --text:#e6edf3; --muted:#9fb3c0; --acc:#4fb3ff; }
  html, body { margin:0; height:100%; background:var(--bg); color:var(--text); font:14px system-ui, -apple-system, Segoe UI, Roboto, sans-serif; }
  #wrap { display:flex; height:100%; }
  #side { width:330px; min-width:280px; background:var(--panel); padding:12px 14px; overflow:auto; box-sizing:border-box; }
  #map { flex:1; }
  h1 { font-size:17px; margin:0 0 4px; }
  .muted { color:var(--muted); font-size:12px; }
  fieldset { border:1px solid #2a3a48; border-radius:8px; margin:10px 0; padding:8px 10px; }
  legend { color:var(--acc); padding:0 4px; }
  label { display:block; margin:4px 0; }
  input[type=text], input[type=number], select { background:#0f1720; color:var(--text); border:1px solid #2a3a48; border-radius:6px; padding:4px 6px; width:100%; box-sizing:border-box; }
  input[type=range] { width:100%; }
  button { background:var(--acc); color:#04121d; border:0; border-radius:6px; padding:6px 10px; font-weight:600; cursor:pointer; margin-top:6px; }
  .row { display:flex; gap:6px; } .row > * { flex:1; }
  #legend span { display:inline-block; width:34px; height:10px; margin-right:1px; }
  #res { white-space:pre-wrap; font-family:ui-monospace, Consolas, monospace; font-size:12px; }
  .leaflet-popup-content { font-size:12px; }
  @media (max-width: 760px) { #wrap { flex-direction:column; } #side { width:100%; max-height:45%; } }
</style>
</head>
<body>
<div id="wrap">
  <div id="side">
    <h1>{{TITLE}}</h1>
    <div class="muted" id="run">loading…</div>
    <fieldset><legend>Forecast</legend>
      <label>Band <select id="freq"></select></label>
      <label>Hour (UTC) <span id="hlab"></span><input type="range" id="hour" min="0" max="0" value="0"></label>
      <label><input type="checkbox" id="lGrid" checked> tropo gain (dB over a normal day)</label>
      <label><input type="checkbox" id="lDuct" checked> ducts (outlined cells)</label>
      <label><input type="checkbox" id="lSonde" checked> soundings ±6 h (tropo collector)</label>
      <label><input type="checkbox" id="lPaths" checked> heard paths, previous hours (PSK Reporter)</label>
      <div id="legend" class="muted"></div>
    </fieldset>
    <fieldset><legend>Point to point</legend>
      <div class="row"><label>From <input type="text" id="la" value="{{HOME}}"></label><label>To <input type="text" id="lb" placeholder="click the map"></label></div>
      <div class="row"><label>Antenna a.s.l. m <input type="number" id="ha" placeholder="auto"></label><label>Antenna a.s.l. m <input type="number" id="hb" placeholder="auto"></label></div>
      <label><input type="checkbox" id="pe"> parabolic equation (slower)</label>
      <button id="go">Compute</button>
      <div id="res" class="muted">Click the map to pick the other end.</div>
    </fieldset>
    <div class="muted">Model: LIVETROPOVHF by IC8TEM (GFS profiles, layers and ducts, ITU-R P.452 and Longley-Rice). Soundings and PSK Reporter paths from the tropo collector by OK1CDJ. PSK Reporter by Philip Gladstone. A forecast, not a guarantee.</div>
  </div>
  <div id="map"></div>
</div>
<script>
const map = L.map('map', { preferCanvas:true }).setView([52, 14], 5);
L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 10, attribution: '&copy; OpenStreetMap contributors' }).addTo(map);
const gGrid = L.layerGroup().addTo(map), gSonde = L.layerGroup().addTo(map), gPaths = L.layerGroup().addTo(map);
let hours = [], st = null;
const steps = [[3,'#2b3a8c'],[6,'#2e74b8'],[9,'#3aaeb2'],[12,'#9fd47e'],[15,'#f6c445'],[18,'#f08a3c'],[99,'#d8344c']];
function col(g){ if (g < 3) return null; for (const [t,c] of steps) if (g < t) return c; return '#d8344c'; }
document.getElementById('legend').innerHTML = steps.map(([t,c],i)=>`<span style="background:${c}" title="${i? steps[i-1][0]:0}–${t<99?t:'+'} dB"></span>`).join('') + '<br>3 · 6 · 9 · 12 · 15 · 18+ dB';
const $ = id => document.getElementById(id);
function tSel(){ return hours.length ? hours[+$('hour').value] : new Date().toISOString(); }
async function j(u){ const r = await fetch(u); return r.json(); }
async function status(){
  st = await j('api/status');
  $('run').textContent = (st.replay ? `replay of ${st.replay} (archived forecasts, ${st.source})` : `GFS run ${st.run && !st.run.startsWith('0001') ? st.run.replace('T',' ').slice(0,16) + ' UTC' : '—'} · ${st.source}`) + (st.replay ? '' : ` · ${st.status}`) + ` · v${st.version}`;
  if (!$('freq').options.length) { st.freqs.forEach(f => $('freq').add(new Option(f >= 1000 ? (f/1000).toFixed(1)+' GHz' : f+' MHz', f))); }
  const qt = new URLSearchParams(location.search).get('t');
  const prev = (!hours.length && qt) ? qt : tSel(); hours = st.hours || [];
  $('hour').max = Math.max(0, hours.length-1);
  let k = hours.findIndex(h => h >= prev); if (k < 0) k = 0; $('hour').value = k; hl();
}
function hl(){ $('hlab').textContent = hours.length ? hours[+$('hour').value].replace('T',' ').slice(5,16) : '—'; }
async function draw(){
  hl(); const t = tSel(), f = $('freq').value;
  gGrid.clearLayers(); gSonde.clearLayers(); gPaths.clearLayers();
  if ($('lGrid').checked || $('lDuct').checked) {
    const g = await j(`api/grid?f=${f}&t=${encodeURIComponent(t)}`);
    for (const c of g.cells) {
      const fill = $('lGrid').checked ? col(c.g) : null, duct = $('lDuct').checked && c.d;
      if (!fill && !duct) continue;
      L.rectangle([[c.la - c.s/2, c.lo - c.s/2], [c.la + c.s/2, c.lo + c.s/2]], { stroke: !!duct, color:'#ffffff', weight: duct ? 1.2 : 0, fillColor: fill || '#000', fillOpacity: fill ? 0.45 : 0, interactive:false }).addTo(gGrid);
    }
  }
  if ($('lSonde').checked) {
    const ss = await j(`api/soundings?t=${encodeURIComponent(t)}`);
    for (const s of (Array.isArray(ss) ? ss : [])) {
      if (s.lat == null || s.lon == null) continue;
      const c = !s.duct ? '#8a99a6' : (s.dm >= 10 ? '#ff4d6d' : '#ffd166');
      L.circleMarker([s.lat, s.lon], { radius: s.duct ? 6 : 4, color:'#000', weight:1, fillColor:c, fillOpacity:0.95 })
        .bindPopup(`<b>${s.name}</b> (${s.src})<br>${s.utc.replace('T',' ').slice(0,16)} UTC<br>` + (s.duct ? `duct ${s.b}–${s.tp} m a.s.l., ΔM ${s.dm}` : 'no duct in 0–3 km')).addTo(gSonde);
    }
  }
  if ($('lPaths').checked) {
    const pp = await j(`api/paths?t=${encodeURIComponent(t)}&f=${f}`);
    for (const p of (Array.isArray(pp) ? pp : []))
      L.polyline([[p.la1,p.lo1],[p.la2,p.lo2]], { color: p.km > 900 ? '#ff4d6d' : '#4fb3ff', weight: 1, opacity: 0.55 })
        .bindTooltip(`${p.a} – ${p.b} · ${p.km} km · ${p.utc.slice(11,16)}`).addTo(gPaths);
  }
}
function loc(lat, lon){ const A='ABCDEFGHIJKLMNOPQRSTUVWX'; lon+=180; lat+=90;
  return A[Math.floor(lon/20)] + A[Math.floor(lat/10)] + Math.floor((lon%20)/2) + Math.floor(lat%10) + A[Math.floor((lon%2)*12)].toLowerCase() + A[Math.floor((lat%1)*24)].toLowerCase(); }
map.on('click', async e => {
  const t = tSel(), f = $('freq').value, l = loc(e.latlng.lat, e.latlng.lng).toUpperCase();
  $('lb').value = l;
  const p = await j(`api/point?lat=${e.latlng.lat}&lon=${e.latlng.lng}&t=${encodeURIComponent(t)}&f=${f}`);
  const txt = p.ok ? `<b>${l}</b> · gain ${p.gainDb} dB<br>Ns ${p.ns}, ΔN(1 km) ${p.dn1km} N/km` + (p.layer ? `<br>layer: ${p.layer} (${p.layerGainDb} dB)` : '') +
    (p.duct ? `<br><b>duct</b> ${p.ductBase}–${p.ductTop} m a.s.l., ΔM ${p.deficitM}${p.surface ? ' (surface)' : ''}` : '<br>no duct') + `<br>boundary layer ${p.blh} m` : `${l}: outside the forecast area`;
  L.popup().setLatLng(e.latlng).setContent(txt + '<br><a href="#" onclick="link();return false">point to point from ' + $('la').value + '</a>').openOn(map);
});
async function link(){
  const a = $('la').value.trim(), b = $('lb').value.trim(); if (!a || !b) return;
  $('res').textContent = 'computing…';
  const q = `api/link?a=${a}&b=${b}&f=${$('freq').value}&t=${encodeURIComponent(tSel())}` + ($('ha').value ? `&asla=${$('ha').value}` : '') + ($('hb').value ? `&aslb=${$('hb').value}` : '') + ($('pe').checked ? '&pe=1' : '');
  const r = await j(q);
  $('res').textContent = !r.ok ? (r.error || 'not computed') :
    `${a.toUpperCase()} → ${b.toUpperCase()}: ${r.km} km, az ${r.az}°\npredicted loss ${r.lossDb} dB (free space ${r.freeSpaceDb})\nwithout layers ${r.baseLossDb} dB → layers ${r.layerGainDb >= 0 ? '+' : ''}${r.layerGainDb} dB\nmechanism: ${r.mechanism}\nantennas ${r.txAsl} / ${r.rxAsl} m a.s.l.` +
    (r.txVsDuct ? `\nvs duct: ${r.txVsDuct} / ${r.rxVsDuct}${r.coupled ? ' (coupled)' : ''}` : '');
}
$('go').onclick = link;
['freq','lGrid','lDuct','lSonde','lPaths'].forEach(id => $(id).onchange = draw);
$('hour').oninput = hl; $('hour').onchange = draw;
status().then(draw); setInterval(() => status().then(draw), 10 * 60 * 1000);
</script>
</body>
</html>
""";
}
