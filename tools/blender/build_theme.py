"""M5 - Tema «fantasy» (medieval fantasy, volutamente poco simmetrico) e pezzi degli scacchi.
Uso, dalla cartella del progetto:
    Blender/blender.exe -b -P tools/blender/build_theme.py
Scrive:
  data/themes/fantasy/theme.json e data/themes/fantasy/models/*.obj   (caselle, Torre, mostro, segnalino, terreno, decorazioni)
  data/themes/semplice/models/pieces/*.obj                             (pezzi degli scacchi, usati da tutti i temi)
  docs/tema_fantasy_anteprima.png e docs/pezzi_anteprima.png           (anteprime per controllare il risultato)
Formato OBJ: solo v / f, più «usemtl <nome>». Un nome che comincia con # è un colore fisso; «base» prende il colore
che il gioco dà all'oggetto (casella, gilda, giocatore). Unità: una casella = 1 x 1; Blender Z in alto -> Unity Y in alto.
Ogni modello ha un seme fisso: rieseguire lo script dà gli stessi file. Per cambiare forma, modifica la funzione e riesegui."""
import bpy, bmesh, json, math, pathlib, random
from mathutils import Matrix, Vector

ROOT = pathlib.Path(__file__).resolve().parents[2]
THEME = ROOT / "data" / "themes" / "fantasy"
PIECES = ROOT / "data" / "themes" / "semplice" / "models" / "pieces"

STONE, STONE_D, STONE_L = "#8d8a80", "#6c6961", "#a8a498"
MOSS, GRASS, LEAF, LEAF_D = "#5f7f3a", "#7aa044", "#3f6b33", "#2c4f27"
WOOD, WOOD_D, DIRT, GOLD, BONE, SKIN, DARK = "#6b4a2b", "#4a321e", "#5a4632", "#c9a23a", "#d9d2b8", "#d8b08a", "#22201e"


class Model:
    def __init__(self, seed):
        self.bm = bmesh.new(); self.mats = []; self.r = random.Random(seed)

    def _tag(self, verts, mat):
        if mat not in self.mats: self.mats.append(mat)
        i = self.mats.index(mat)
        for f in {f for v in verts for f in v.link_faces}: f.material_index = i

    def box(self, size, loc, mat, rot=0.0, tilt=(0.0, 0.0), jitter=0.0):
        """Parallelepipedo centrato in loc."""
        m = (Matrix.Translation(loc) @ Matrix.Rotation(rot, 4, 'Z') @ Matrix.Rotation(tilt[0], 4, 'X')
             @ Matrix.Rotation(tilt[1], 4, 'Y') @ Matrix.Diagonal((size[0], size[1], size[2], 1)))
        vs = bmesh.ops.create_cube(self.bm, size=1.0, matrix=m)["verts"]
        for v in vs: v.co += Vector([self.r.uniform(-jitter, jitter) for _ in range(3)])
        self._tag(vs, mat)

    def cone(self, r1, r2, h, loc, mat, segs=8, tilt=(0.0, 0.0), rot=0.0):
        """Tronco di cono con la base in loc."""
        m = (Matrix.Translation(loc) @ Matrix.Rotation(rot, 4, 'Z') @ Matrix.Rotation(tilt[0], 4, 'X')
             @ Matrix.Rotation(tilt[1], 4, 'Y') @ Matrix.Translation((0, 0, h / 2)))
        vs = bmesh.ops.create_cone(self.bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r1, radius2=max(r2, 0.0005), depth=h, matrix=m)["verts"]
        self._tag(vs, mat)

    def rock(self, radius, loc, mat, squash=(1.0, 1.0, 0.7), n=14, dome=True):
        """Sasso irregolare: inviluppo convesso di punti casuali. dome: appoggiato su loc."""
        r = self.r; vs = []
        for _ in range(n):
            d = Vector((r.gauss(0, 1), r.gauss(0, 1), r.gauss(0, 1))).normalized()
            if dome: d.z = abs(d.z)
            k = radius * r.uniform(0.72, 1.0)
            vs.append(self.bm.verts.new((loc[0] + d.x * k * squash[0], loc[1] + d.y * k * squash[1], loc[2] + d.z * k * squash[2])))
        if dome:
            for i in range(5):
                a = i * math.tau / 5 + r.uniform(-0.3, 0.3); k = radius * r.uniform(0.8, 1.0)
                vs.append(self.bm.verts.new((loc[0] + math.cos(a) * k * squash[0], loc[1] + math.sin(a) * k * squash[1], loc[2])))
        res = bmesh.ops.convex_hull(self.bm, input=vs)
        dead = list({g for g in res["geom_interior"] + res["geom_unused"] if isinstance(g, bmesh.types.BMVert)})
        if dead: bmesh.ops.delete(self.bm, geom=dead, context='VERTS')
        self._tag([v for v in vs if v.is_valid], mat)

    def lathe(self, prof, mat, loc=(0, 0, 0), segs=14, wob=0.0):
        """Solido di rotazione attorno a Z. prof: [(raggio, quota), ...] dal basso; wob: irregolarità del raggio."""
        r = self.r; rings = []; ph = [1 + r.uniform(-wob, wob) for _ in range(segs)]
        for (rad, z) in prof:
            rings.append([self.bm.verts.new((loc[0] + max(rad, 0.0005) * ph[k] * math.cos(k * math.tau / segs),
                                             loc[1] + max(rad, 0.0005) * ph[k] * math.sin(k * math.tau / segs), loc[2] + z)) for k in range(segs)])
        for a, b in zip(rings, rings[1:]):
            for k in range(segs): self.bm.faces.new((a[k], a[(k + 1) % segs], b[(k + 1) % segs], b[k]))
        self.bm.faces.new(rings[0]); self.bm.faces.new(rings[-1])
        self._tag([v for ring in rings for v in ring], mat)

    def ball(self, rad, loc, mat, segs=10, squash=1.0):
        self.lathe([(rad * math.sin(t * math.pi / 6), rad * squash * (1 - math.cos(t * math.pi / 6))) for t in range(7)], mat, (loc[0], loc[1], loc[2] - rad * squash), segs)

    def prism(self, pts, z0, z1, mat):
        """Poligono (x, y) estruso da z0 a z1."""
        lo = [self.bm.verts.new((x, y, z0)) for x, y in pts]; hi = [self.bm.verts.new((x, y, z1)) for x, y in pts]; n = len(pts)
        for k in range(n): self.bm.faces.new((lo[k], lo[(k + 1) % n], hi[(k + 1) % n], hi[k]))
        self.bm.faces.new(lo); self.bm.faces.new(hi)
        self._tag(lo + hi, mat)

    def blob(self, rad, cx, cy, n=7, lo=0.7):
        """Contorno irregolare attorno a (cx, cy)."""
        r = self.r; a0 = r.uniform(0, math.tau)
        return [(cx + math.cos(a0 + k * math.tau / n) * rad * r.uniform(lo, 1.0), cy + math.sin(a0 + k * math.tau / n) * rad * r.uniform(lo, 1.0)) for k in range(n)]

    def tufts(self, n, z, spread=0.4, where=None):
        """Ciuffi d'erba: coni sottili, raggruppati su un lato."""
        r = self.r; cx, cy = where or (r.uniform(-0.3, 0.3), r.choice((-0.36, 0.36)))
        for _ in range(n):
            x = max(-0.44, min(0.44, cx + r.uniform(-spread, spread) * 0.4)); y = max(-0.44, min(0.44, cy + r.uniform(-0.08, 0.08)))
            self.cone(0.018, 0, r.uniform(0.05, 0.1), (x, y, z), GRASS, 4, (r.uniform(-0.3, 0.3), r.uniform(-0.3, 0.3)))

    def finish(self):
        bmesh.ops.recalc_face_normals(self.bm, faces=self.bm.faces[:])
        bmesh.ops.triangulate(self.bm, faces=self.bm.faces[:])
        return self


def export(m, path):
    bm = m.bm; bm.verts.index_update(); path.parent.mkdir(parents=True, exist_ok=True)
    out = ["# generato da tools/blender/build_theme.py - non modificare a mano, modifica lo script"]
    # Z in alto -> Y in alto (lo scambio ribalta il verso: è quello che vuole Unity). Ogni triangolo ha i suoi vertici:
    # così il gioco lo disegna a facce piatte, senza smussare gli spigoli.
    faces = [[f for f in bm.faces if f.material_index == i] for i in range(len(m.mats))]
    out += [f"v {v.co.x:.4f} {v.co.z:.4f} {v.co.y:.4f}" for fs in faces for f in fs for v in reversed(f.verts)]   # verso invertito: stesso orientamento dei modelli dei Guildmaster
    n = 0
    for name, fs in zip(m.mats, faces):
        out.append("usemtl " + name)
        for f in fs: out.append(f"f {n + 1} {n + 2} {n + 3}"); n += 3
    path.write_text("\n".join(out) + "\n", encoding="utf-8")


# ---------------------------------------------------------------- caselle ----------------------------------------------------------------
def floor(seed, paved=False):
    m = Model(seed); r = m.r
    m.box((0.96, 0.96, 0.1), (0, 0, 0.05), "base")
    if paved: m.lathe([(0.43, 0.1), (0.41, 0.118), (0.0005, 0.118)], STONE_L, segs=9, wob=0.06)   # piazzola della Torre
    else:
        for _ in range(r.randint(3, 5)):                                                             # lastre irregolari, mai al centro esatto
            m.prism(m.blob(r.uniform(0.09, 0.17), r.uniform(-0.3, 0.3), r.uniform(-0.3, 0.3), r.randint(5, 7)), 0.1, 0.1 + r.uniform(0.006, 0.014), r.choice((STONE, STONE_L, STONE_D)))
        m.tufts(r.randint(0, 4), 0.1)
        if r.random() < 0.5: m.rock(0.035, (r.uniform(-0.4, 0.4), r.uniform(-0.4, 0.4), 0.1), STONE_D, n=8)
    return m.finish()


def wall(seed):
    """Muro in rovina: corsi di blocchi sfalsati, cima rotta, muschio. Alto 0.9."""
    m = Model(seed); r = m.r; z = 0.0
    for course in range(5):
        h = 0.18; nx = r.choice((2, 3)); cuts = sorted(r.uniform(-0.2, 0.2) for _ in range(nx - 1)); xs = [-0.47] + cuts + [0.47]
        ycut = r.uniform(-0.12, 0.12)
        for i in range(nx):
            for (y0, y1) in ((-0.47, ycut), (ycut, 0.47)):
                if course == 4 and r.random() < 0.45: continue                                       # cima rotta: mancano blocchi
                hh = h * (r.uniform(0.55, 1.0) if course == 4 else 1.0)
                m.box((xs[i + 1] - xs[i] - 0.015, y1 - y0 - 0.015, hh - 0.012), ((xs[i] + xs[i + 1]) / 2, (y0 + y1) / 2, z + hh / 2), r.choice(("base", "base", STONE, STONE_D)),
                      rot=r.uniform(-0.035, 0.035), jitter=0.006)
                if course >= 3 and r.random() < 0.3: m.rock(0.07, ((xs[i] + xs[i + 1]) / 2, (y0 + y1) / 2, z + hh - 0.01), MOSS, (1.3, 1.3, 0.25), 9)
        z += h
    m.rock(0.09, (r.choice((-0.42, 0.42)), r.uniform(-0.3, 0.3), 0), STONE_D, n=9)                  # un blocco caduto ai piedi
    return m.finish()


def plateau(m, top=0.3):
    r = m.r; pts = []
    for k in range(10):
        a = k * math.tau / 10 + r.uniform(-0.12, 0.12); lim = 0.47 / max(abs(math.cos(a)), abs(math.sin(a)))
        pts.append((math.cos(a) * lim * r.uniform(0.86, 1.0), math.sin(a) * lim * r.uniform(0.86, 1.0)))
    m.prism([(x * 1.0, y * 1.0) for x, y in pts], 0, top * 0.55, STONE_D)                           # zoccolo di roccia
    m.prism([(x * 0.93, y * 0.93) for x, y in pts], top * 0.55, top, "base")                        # ripiano su cui sta l'unità
    return pts


def highground(seed):
    m = Model(seed); r = m.r; plateau(m)
    for _ in range(r.randint(1, 3)):
        a = r.uniform(0, math.tau); m.rock(r.uniform(0.05, 0.08), (math.cos(a) * 0.36, math.sin(a) * 0.36, 0.3), STONE, n=9)
    m.tufts(r.randint(1, 4), 0.3, where=(r.uniform(-0.25, 0.25), r.choice((-0.33, 0.33))))
    return m.finish()


def jungle(seed):
    m = Model(seed); r = m.r
    m.box((0.96, 0.96, 0.1), (0, 0, 0.05), "base")
    for (x, y) in r.sample([(-0.33, -0.33), (0.33, -0.33), (-0.33, 0.33), (0.33, 0.33), (0, 0.38), (-0.38, 0)], 4):   # cespugli ai bordi: il centro resta libero
        m.rock(r.uniform(0.1, 0.16), (x, y, 0.1), r.choice((LEAF, LEAF_D)), (1, 1, r.uniform(0.7, 1.1)), 12)
    m.tufts(5, 0.1)
    return m.finish()


def lair(seed):
    """Casella del mostro: ripiano con un cerchio di pietre storte, una mancante."""
    m = Model(seed); r = m.r; plateau(m)
    for k in range(6):
        if k == 4: continue
        a = k * math.tau / 6 + r.uniform(-0.15, 0.15)
        m.box((0.07, 0.05, r.uniform(0.12, 0.22)), (math.cos(a) * 0.37, math.sin(a) * 0.37, 0.36), r.choice((BONE, STONE_L)), rot=a, tilt=(r.uniform(-0.25, 0.25), r.uniform(-0.25, 0.25)), jitter=0.008)
    return m.finish()


# ---------------------------------------------------------------- oggetti ----------------------------------------------------------------
def tower(seed):
    """Torre di pietra con tetto storto, torretta laterale e stendardo. «base» = colore del giocatore."""
    m = Model(seed); r = m.r
    m.lathe([(0.37, 0), (0.38, 0.06), (0.31, 0.12), (0.27, 0.78), (0.33, 0.84), (0.33, 0.9), (0.0005, 0.9)], STONE, segs=10, wob=0.04)
    for k in range(7):
        if k == 2: continue                                                                           # merlo mancante
        a = k * math.tau / 7; m.box((0.1, 0.07, r.uniform(0.07, 0.11)), (math.cos(a) * 0.29, math.sin(a) * 0.29, 0.94), STONE_L, rot=a + math.pi / 2, jitter=0.006)
    m.cone(0.24, 0, 0.42, (0.02, -0.01, 0.9), "base", 8, (0.09, -0.06))                             # tetto, un po' inclinato
    m.lathe([(0.12, 0), (0.105, 0.5), (0.13, 0.55), (0.0005, 0.55)], STONE_D, (0.27, -0.14, 0), 8, 0.05)   # torretta laterale
    m.cone(0.14, 0, 0.24, (0.27, -0.14, 0.55), "base", 7, (-0.1, 0.05))
    m.box((0.13, 0.04, 0.2), (0, -0.335, 0.11), WOOD_D); m.box((0.035, 0.03, 0.1), (-0.1, -0.29, 0.52), DARK, rot=-0.3)   # porta e feritoia
    m.cone(0.012, 0.01, 0.62, (-0.2, 0.16, 0.86), WOOD, 5); m.box((0.2, 0.012, 0.13), (-0.1, 0.16, 1.4), "base", tilt=(0, 0.12))   # stendardo
    return m.finish()


def monster(seed):
    """Bestia tozza con un corno spezzato. «base» = colore dei mostri del tema."""
    m = Model(seed)
    m.rock(0.2, (0, 0.02, 0), "base", (1.0, 1.25, 1.2), 18)
    m.rock(0.13, (0.02, -0.17, 0.2), "base", (1.0, 1.1, 1.0), 14)
    m.cone(0.04, 0, 0.2, (-0.08, -0.2, 0.3), BONE, 6, (0.5, -0.6)); m.cone(0.04, 0.02, 0.09, (0.1, -0.2, 0.3), BONE, 6, (0.5, 0.6))
    m.box((0.03, 0.02, 0.03), (-0.045, -0.292, 0.25), GOLD); m.box((0.03, 0.02, 0.03), (0.06, -0.292, 0.255), GOLD)
    for k, y in enumerate((-0.02, 0.08, 0.17)): m.cone(0.035, 0, 0.1 - k * 0.02, (0.01 * k, y, 0.2 - k * 0.03), STONE_D, 5, (-0.4, 0.1))
    m.cone(0.05, 0, 0.22, (0.03, 0.2, 0.06), "base", 6, (-1.25, 0.2))
    for (x, y) in ((-0.13, -0.1), (0.13, -0.08), (-0.12, 0.12), (0.14, 0.13)): m.rock(0.06, (x, y, 0), DARK, n=8)
    return m.finish()


def token(seed):
    """Segnalino generico: figura incappucciata con scudo e lancia. «base» = colore della gilda."""
    m = Model(seed)
    m.lathe([(0.2, 0), (0.21, 0.03), (0.15, 0.07), (0.11, 0.36), (0.14, 0.41), (0.1, 0.48), (0.0005, 0.48)], "base", segs=10, wob=0.03)
    m.ball(0.08, (0, -0.01, 0.6), SKIN, 8); m.cone(0.1, 0, 0.17, (0, 0.02, 0.53), "base", 7, (0.25, 0))
    m.lathe([(0.1, 0), (0.1, 0.02), (0.0005, 0.03)], WOOD, (0, 0, 0), 8); m.box((0.02, 0.14, 0.2), (-0.15, -0.03, 0.3), WOOD, tilt=(0, 0.15)); m.box((0.012, 0.05, 0.05), (-0.163, -0.03, 0.3), GOLD)
    m.cone(0.01, 0.01, 0.66, (0.15, -0.02, 0.03), WOOD_D, 5, (0, 0.06)); m.cone(0.025, 0, 0.09, (0.19, -0.02, 0.68), STONE_L, 4, (0, 0.06))
    return m.finish()


FOOT = [(0.22, 0), (0.22, 0.04), (0.15, 0.08)]
def piece(name):
    """Pezzi degli scacchi: quasi tutti «base» (colore della gilda), dettagli dorati."""
    m = Model(sum(map(ord, name)))   # seme stabile (hash() cambia a ogni esecuzione)
    if name == "pawn":
        m.lathe([(0.19, 0), (0.19, 0.04), (0.12, 0.08), (0.075, 0.27), (0.12, 0.3), (0.06, 0.34)], "base"); m.ball(0.085, (0, 0, 0.5), "base")
    elif name == "rook":
        m.lathe(FOOT + [(0.13, 0.42), (0.18, 0.46), (0.18, 0.56), (0.0005, 0.56)], "base")
        for k in range(6):
            if k != 1: m.box((0.09, 0.06, 0.08), (math.cos(k * math.tau / 6) * 0.14, math.sin(k * math.tau / 6) * 0.14, 0.6), "base", rot=k * math.tau / 6 + math.pi / 2)
    elif name == "bishop":
        m.lathe(FOOT + [(0.085, 0.42), (0.14, 0.46), (0.09, 0.5), (0.115, 0.6), (0.07, 0.72), (0.0005, 0.8)], "base"); m.ball(0.03, (0, 0, 0.855), GOLD, 8)
        m.box((0.012, 0.14, 0.1), (0.07, 0, 0.66), GOLD, tilt=(0, 0.5))
    elif name == "queen":
        m.lathe(FOOT + [(0.085, 0.5), (0.15, 0.55), (0.095, 0.6), (0.16, 0.74), (0.11, 0.74), (0.0005, 0.7)], "base")
        for k in range(7): m.cone(0.028, 0, 0.07, (math.cos(k * math.tau / 7) * 0.135, math.sin(k * math.tau / 7) * 0.135, 0.74), GOLD, 5)
        m.ball(0.04, (0, 0, 0.8), GOLD, 8)
    elif name == "king":
        m.lathe([(0.24, 0), (0.24, 0.04), (0.16, 0.08), (0.095, 0.55), (0.16, 0.6), (0.105, 0.65), (0.15, 0.78), (0.0005, 0.78)], "base")
        m.box((0.035, 0.035, 0.18), (0, 0, 0.87), GOLD); m.box((0.12, 0.035, 0.04), (0, 0, 0.89), GOLD)
    elif name == "knight":
        m.lathe(FOOT + [(0.13, 0.16), (0.0005, 0.16)], "base")
        m.box((0.13, 0.2, 0.36), (0, 0.03, 0.32), "base", tilt=(0.3, 0)); m.box((0.11, 0.3, 0.13), (0, -0.09, 0.52), "base", tilt=(-0.35, 0))   # collo e muso
        m.cone(0.03, 0, 0.09, (-0.035, 0.03, 0.57), "base", 4); m.cone(0.03, 0, 0.09, (0.035, 0.03, 0.57), "base", 4)                       # orecchie
        for k in range(4): m.box((0.03, 0.05, 0.08), (0, 0.13 - k * 0.012, 0.25 + k * 0.08), GOLD, tilt=(0.3, 0))                             # criniera
        m.box((0.115, 0.02, 0.025), (0, -0.2, 0.47), DARK, tilt=(-0.35, 0))
    return m.finish()


def ground(seed):
    """Terreno sotto la board, raggio 1: il gioco lo allarga quanto serve. Contorno irregolare, chiazze di terra."""
    m = Model(seed); r = m.r
    m.prism(m.blob(1.0, 0, 0, 26, 0.86), -0.05, 0.0, "#4f6b38")
    for _ in range(9):
        a = r.uniform(0, math.tau); d = r.uniform(0.62, 0.86); m.prism(m.blob(r.uniform(0.04, 0.09), math.cos(a) * d, math.sin(a) * d, 7), 0, 0.002, r.choice((DIRT, "#5d7a3f", "#465f33")))
    return m.finish()


def decor(kind):
    m = Model(sum(map(ord, kind))); r = m.r
    if kind == "pine":
        m.cone(0.07, 0.04, 0.35, (0, 0, 0), WOOD, 6, (0.05, -0.04))
        for k, (rad, z) in enumerate(((0.36, 0.25), (0.28, 0.55), (0.19, 0.85))): m.cone(rad, 0, 0.5, (0.02 * k, -0.015 * k, z), (LEAF, LEAF_D, LEAF)[k], 7, (0.05, -0.04), k * 0.4)
    elif kind == "oak":
        m.cone(0.09, 0.06, 0.5, (0, 0, 0), WOOD_D, 6, (-0.08, 0.05))
        for (x, y, z, rad) in ((0, 0, 0.5, 0.34), (0.22, 0.08, 0.62, 0.24), (-0.18, -0.12, 0.7, 0.22), (0.02, 0.1, 0.85, 0.2)): m.rock(rad, (x, y, z), r.choice((LEAF, LEAF_D, "#4d7a3a")), (1, 1, 0.8), 14, dome=False)
    elif kind == "rocks":
        for (x, y, rad) in ((0, 0, 0.28), (0.3, 0.12, 0.17), (-0.2, 0.22, 0.12), (0.12, -0.25, 0.09)): m.rock(rad, (x, y, 0), r.choice((STONE, STONE_D, STONE_L)), (1, 1, r.uniform(0.6, 1.1)), 13)
        m.rock(0.12, (0.02, 0.02, 0.2), MOSS, (1.4, 1.4, 0.2), 9)
    elif kind == "pillar":
        m.lathe([(0.17, 0), (0.17, 0.07), (0.12, 0.1), (0.11, 0.62), (0.0005, 0.7)], STONE_L, segs=9, wob=0.05)                  # colonna spezzata
        m.box((0.2, 0.34, 0.2), (0.34, 0.1, 0.09), STONE, rot=0.5, tilt=(0.2, 0.1), jitter=0.02); m.rock(0.07, (-0.25, -0.1, 0), STONE_D, n=8)
    elif kind == "brazier":
        m.cone(0.02, 0.02, 0.5, (0, 0, 0), DARK, 5, (0.04, 0.03)); m.lathe([(0.03, 0.48), (0.13, 0.56), (0.11, 0.6), (0.0005, 0.58)], DARK, segs=7)
        m.cone(0.08, 0, 0.2, (0.01, 0, 0.58), "#e2792b", 5, (0.1, 0.05)); m.cone(0.04, 0, 0.13, (-0.02, 0.02, 0.6), GOLD, 4, (-0.15, 0))
        m.rock(0.06, (0.12, -0.1, 0), STONE_D, n=8)
    return m.finish()


# ---------------------------------------------------------------- file ----------------------------------------------------------------
MODELS = {  # chiave del tema -> (file, modello). «codice#2», «codice#3»: varianti scelte casella per casella
    ".": ("floor_1", floor(1)), ".#2": ("floor_2", floor(2)), ".#3": ("floor_3", floor(3)), ".#4": ("floor_4", floor(4)),
    "W": ("wall_1", wall(11)), "W#2": ("wall_2", wall(12)), "W#3": ("wall_3", wall(13)),
    "H": ("high_1", highground(21)), "H#2": ("high_2", highground(22)), "H#3": ("high_3", highground(23)),
    "J": ("jungle_1", jungle(31)), "J#2": ("jungle_2", jungle(32)),
    "M": ("lair", lair(41)), "T1": ("tower_base", floor(51, True)), "T2": ("tower_base", None),
    "tower": ("tower", tower(61)), "monster": ("monster", monster(62)), "token": ("token", token(63)), "ground": ("ground", ground(64)),
    "decor": ("decor_pine", decor("pine")), "decor#2": ("decor_oak", decor("oak")), "decor#3": ("decor_rocks", decor("rocks")),
    "decor#4": ("decor_pillar", decor("pillar")), "decor#5": ("decor_brazier", decor("brazier")),
}
COLORS = {".": "#93a166", "alt": "#84935b", "W": "#7b776e", "H": "#9c7d57", "J": "#55803f", "M": "#75598c", "T1": "#a9a08c", "T2": "#a9a08c"}
PIECE_NAMES = ["pawn", "rook", "knight", "bishop", "queen", "king"]
PIECE_MODELS = {n: piece(n) for n in PIECE_NAMES}

for key, (fname, model) in MODELS.items():
    if model is not None: export(model, THEME / "models" / (fname + ".obj"))
for n, model in PIECE_MODELS.items(): export(model, PIECES / (n + ".obj"))
simple = json.loads((ROOT / "data" / "themes" / "semplice" / "theme.json").read_text(encoding="utf-8"))
(THEME / "theme.json").write_text(json.dumps({
    "name": "fantasy", "description": "Medieval fantasy: pietra, muschio e legno, forme volutamente irregolari. Modelli generati da tools/blender/build_theme.py.",
    "colors": COLORS, "heights": simple["heights"], "guildColors": simple["guildColors"],
    "models": {k: f"models/{f}.obj" for k, (f, _) in MODELS.items()}}, ensure_ascii=False, indent=1), encoding="utf-8")
print("modelli scritti:", len(MODELS) - 1 + len(PIECE_MODELS))

# ---------------------------------------------------------------- anteprime ----------------------------------------------------------------
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene; mats = {}
def material(hexcol):
    if hexcol not in mats:
        mt = bpy.data.materials.new(hexcol); h = hexcol.lstrip("#")
        mt.diffuse_color = tuple((int(h[i:i + 2], 16) / 255) ** 2.2 for i in (0, 2, 4)) + (1,); mats[hexcol] = mt
    return mats[hexcol]
def place(model, base, loc, rot=0.0, scale=1.0):
    me = bpy.data.meshes.new("m"); model.bm.to_mesh(me)
    for name in model.mats: me.materials.append(material(base if name == "base" else name))
    ob = bpy.data.objects.new("o", me); ob.location = loc; ob.rotation_euler = (0, 0, rot); ob.scale = (scale, scale, 1 if scale > 3 else scale)
    scene.collection.objects.link(ob)
def render(path, cam_loc, cam_rot, res=(1600, 1000)):
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.location = cam_loc; cam.rotation_euler = cam_rot; cam.data.lens = 38
    scene.collection.objects.link(cam); scene.camera = cam
    scene.render.engine = 'BLENDER_WORKBENCH'; sh = scene.display.shading; sh.light = 'STUDIO'; sh.color_type = 'MATERIAL'; sh.show_shadows = True; sh.show_cavity = True
    scene.render.resolution_x, scene.render.resolution_y = res; scene.render.filepath = str(path); scene.render.film_transparent = False
    if scene.world is None: scene.world = bpy.data.worlds.new("w")
    scene.world.color = (0.05, 0.06, 0.08)
    bpy.ops.render.render(write_still=True)
    for ob in list(scene.collection.objects): bpy.data.objects.remove(ob)

# 1) la mappa 8x8 col tema, come la monta il gioco: variante e rotazione dipendono dalla casella
cells = json.loads((ROOT / "data" / "maps" / "mappa_8x8.json").read_text(encoding="utf-8"))["cells"]; H = len(cells); W = len(cells[0]); rr = random.Random(7)
guild = simple["guildColors"]
for y, row in enumerate(cells):
    for x, code in enumerate(row):
        if code == "": continue
        variants = [k for k in MODELS if k == code or k.startswith(code + "#")]; key = variants[(x * 7 + y * 13) % len(variants)]
        model = MODELS[key][1] or MODELS["T1"][1]; loc = (x - (W - 1) / 2, y - (H - 1) / 2, 0); h = simple["heights"][code]
        place(model, COLORS["alt"] if code == "." and (x + y) % 2 == 0 else COLORS[code], loc, ((x * 3 + y * 5) % 4) * math.pi / 2)
        if code in ("T1", "T2"): place(MODELS["tower"][1], guild["Red" if code == "T1" else "Blue"], (loc[0], loc[1], h))
        if code == "M": place(MODELS["monster"][1], COLORS["M"], (loc[0], loc[1], h), rr.uniform(0, 6))
        if code == "." and rr.random() < 0.16:
            n = rr.choice(PIECE_NAMES + ["token"]); place(PIECE_MODELS.get(n) or MODELS["token"][1], rr.choice(list(guild.values())), (loc[0], loc[1], h))
place(MODELS["ground"][1], "#000000", (0, 0, -0.01), 0, 9.5)
for i in range(16):
    a = rr.uniform(0, math.tau); d = rr.uniform(5.2, 7.5); k = rr.choice([k for k in MODELS if k.startswith("decor")])
    place(MODELS[k][1], guild["Yellow"], (math.cos(a) * d * 1.05, math.sin(a) * d * 0.9, 0), rr.uniform(0, 6), rr.uniform(0.8, 1.5))
t = math.radians(62); d = 13.5
render(ROOT / "docs" / "tema_fantasy_anteprima.png", (0, -d * math.cos(t), d * math.sin(t)), (math.pi / 2 - t, 0, 0))

# 2) pezzi, segnalino, Torre, mostro e decorazioni in fila
line = [(PIECE_MODELS[n], guild["Red"]) for n in PIECE_NAMES] + [(MODELS["token"][1], guild["Green"]), (MODELS["tower"][1], guild["Blue"]), (MODELS["monster"][1], COLORS["M"])] \
     + [(MODELS[k][1], guild["Yellow"]) for k in MODELS if k.startswith("decor")] + [(MODELS[k][1], COLORS[k[0]]) for k in ("W", "W#2", "H", "J", "M", ".")]
for i, (model, col) in enumerate(line): place(model, col, ((i % 10 - 4.5) * 1.2, -(i // 10) * 1.8, 0))
place(MODELS["ground"][1], "#000000", (0, -0.8, -0.01), 0, 8)
render(ROOT / "docs" / "pezzi_anteprima.png", (0, -8.6, 5.2), (math.radians(60), 0, 0), (1800, 800))
print("anteprime scritte")
