// Guilds.Core — stato di una partita e risoluzione delle azioni (famiglia di preset P01).
// Flusso: dichiarazione → finestra di risposta (pila) → risoluzione con ricontrollo dei bersagli → combattimento → morte → vittoria.
// Ogni comando restituisce null se eseguito, altrimenti il motivo per cui è vietato. Le stesse funzioni Why*/…For
// governano sia la validazione sia le evidenziazioni dell'interfaccia.
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Guilds.Core
{
    public class Rng
    {
        public ulong State;
        public Rng() { }
        public Rng(int seed) { State = (ulong)seed * 2654435761UL + 0x9E3779B97F4A7C15UL; }
        public int Next(int n) { State ^= State << 13; State ^= State >> 7; State ^= State << 17; return (int)(State % (ulong)n); }
        public void Shuffle<T>(IList<T> l) { for (int i = l.Count - 1; i > 0; i--) { int j = Next(i + 1); var t = l[i]; l[i] = l[j]; l[j] = t; } }
    }

    public class Modifier { public string Stat; public int Amount; public int ExpiresTurn; public string Source; } // ExpiresTurn -1 = permanente
    public class Unit
    {
        public int Id, Owner; public string CardId; public Cell Pos; public bool Placed;
        public int Damage, Venom, AbilityUsedTurn; public bool Tapped, HasAttacked, MovedThisTurn, Dead;
        public bool Stealth; public int RepoTurn; // segnalino Stealth; ultimo turno in cui Reposition l'ha stappata
        public List<Modifier> Mods = new List<Modifier>(); public List<string> Items = new List<string>();
        public string Role; public int SummonTurn; // alleati: pezzo degli scacchi scelto all'ingresso, turno d'ingresso
    }
    public class Permanent { public string CardId; public bool Tapped; public int Damage; } // Damage: solo con gli edifici
    public class PlayerState
    {
        public string DeckId;
        public List<string> Deck = new List<string>(), Hand = new List<string>(), Discard = new List<string>();
        public List<Permanent> Resources = new List<Permanent>(); // carte risorsa in gioco: si tappano per pagare
        public Dictionary<Guild, int> Pool = new Dictionary<Guild, int>(); // risorse sciolte (solo effetti e debug): perse a fine turno
        public List<string> SkipMonsters = new List<string>(); // caselle dei mostri che questo giocatore ha scelto di non attaccare
        public int ResourcesPlayedThisTurn, MonsterKills, Granted; // Granted: risorse fuori dal mazzo già ricevute (F2-10)
        public List<string> Drawn = new List<string>(), Played = new List<string>(); // per il resoconto
        public List<string> Exile = new List<string>();           // carte rimosse dal gioco
        public int NextResources, ActionsThisTurn, ExtraTurns;    // risorse promesse per il prossimo turno; azioni giocate nel turno; turni extra da giocare
        public List<string> TappedItems = new List<string>();     // anelli del Guildmaster già tappati in questo turno (sono Unique: basta l'id della carta)
    }
    public class StackItem
    {
        public string Kind; // move | card
        public int Controller, UnitId = -1, TargetId = -1; public string CardId;
        public Cell From, TargetPos, Dest; public bool HasDest;
        public bool Assault; public int Prefer = -1, BuildingOwner = -1, BuildingIndex; public string Role; public List<int> Drop; // Prefer: bersaglio scelto del combattimento (o dell'Assalto)
        public Dictionary<int, Cell> Positions = new Dictionary<int, Cell>(); // posizioni alla dichiarazione (RIC-ANNULLA)
        // carte con più scelte: altri bersagli, seconda casella, valore X (direzione, X, posizione in pila), carta scelta, rigiocata dagli scarti.
        // Per le abilità UnitId è l'unità che la usa (-1 = il Guildmaster).
        public List<int> More = new List<int>(); public Cell Dest2; public bool HasDest2, Flashback; public int X; public string Pick;
    }
    public class LogEntry { public int Turn, Player; public string Kind, Text; public bool Auto, Debug; }
    /// <summary>Scelta che un giocatore deve fare a metà di una risoluzione. Di carte (Kind: discard | pick | tuck | peek) oppure,
    /// se Cells non è vuota, di una casella della board (Kind: prey | heal | token) per conto dell'unità Unit.</summary>
    public class Choice
    {
        public int Player, Count, Unit = -1, Amount; public string Kind, Card;
        public List<string> Cards = new List<string>(); public List<Cell> Cells = new List<Cell>();
    }

    public class Game
    {
        public Preset Preset; public MapDef Map; public int Seed;
        public Dictionary<string, CardDef> Cards = new Dictionary<string, CardDef>(); // copia delle versioni con cui la partita è iniziata
        public List<DeckDef> Decks = new List<DeckDef>();
        public PlayerState[] Players; public List<Unit> Units = new List<Unit>();
        public int Turn, Active, FirstPlayer, Priority, SetupPlayer, Winner = -1; // Winner -2 = entrambi sconfitti
        public Phase Phase; public string WinReason;
        public List<StackItem> Stack = new List<StackItem>();
        public List<LogEntry> Log = new List<LogEntry>();
        public Rng Rng; public bool DebugTouched;
        [JsonIgnore] Board board;
        [JsonIgnore] public Board Board => board ?? (board = new Board(Map));

        // ---------- avvio ----------
        public static Game Start(Preset preset, MapDef map, IEnumerable<CardDef> cards, DeckDef d0, DeckDef d1, int seed)
        {
            var g = new Game { Preset = preset, Map = map, Seed = seed, Rng = new Rng(seed), Decks = new List<DeckDef> { d0, d1 } };
            foreach (var c in cards) { g.Cards[c.Id] = c; foreach (var a in CardRules.AllAbilities(c)) g.Cards[a.Id] = a; }
            g.Players = new[] { d0, d1 }.Select(d => new PlayerState { DeckId = d.Id, Deck = d.Expand().ToList() }).ToArray();
            for (int p = 0; p < 2; p++)
            {
                g.Rng.Shuffle(g.Players[p].Deck);
                g.Units.Add(new Unit { Id = p, Owner = p, CardId = g.Decks[p].Guildmaster });
                foreach (Guild gl in Enum.GetValues(typeof(Guild))) g.Players[p].Pool[gl] = 0;
            }
            g.FirstPlayer = g.Rng.Next(2); g.Active = g.FirstPlayer;
            g.Say(-1, "setup", $"Partita iniziata. Preset {preset.Id}, mappa {map.Id}, seed {seed}. Primo giocatore sorteggiato: G{g.FirstPlayer + 1}.", true);
            if (preset.C("monsters") == "attivi")
            {   // mazzo dei mostri: solo coi mostri attivi, così i preset senza mostri usano gli stessi numeri casuali di prima
                foreach (var k in MonsterKinds) for (int i = 0; i < preset.N("monsterN_" + k); i++) g.MonsterDeck.Add(k);
                g.Rng.Shuffle(g.MonsterDeck);
                foreach (var c in g.Board.All().Where(c => g.Board.Code(c) == "M")) g.SpawnMonster(c);
            }
            if (preset.C("resourceModel") != "carte")
                for (int p = 0; p < 2; p++)
                {   // F2-10: le risorse stanno fuori dal mazzo, quindi le carte risorsa escono dai mazzi
                    int n = g.Players[p].Deck.RemoveAll(id => g.Cards[id].Type == CardType.Resource);
                    if (preset.C("resourceModel") == "fisse") for (int i = 0; i < preset.N("resourceX"); i++) g.Grant(p);
                    g.Say(p, "setup", $"Risorse fuori dal mazzo ({preset.C("resourceModel")}): {n} carte risorsa tolte dal mazzo di G{p + 1}, che resta di {g.Players[p].Deck.Count} carte.", true);
                }
            for (int p = 0; p < 2; p++) for (int i = 0; i < preset.N("handStart"); i++) g.Draw(p, true);
            g.SetupPlayer = g.FirstPlayer;
            if (preset.C("mulligan") == "iniziale") g.Phase = Phase.Mulligan; else g.AfterMulligan();
            return g;
        }

        void AfterMulligan()
        {
            SetupPlayer = FirstPlayer;
            if (Preset.C("start") == "S-A")
            {
                for (int p = 0; p < 2; p++) Place(p, Board.StartCells(p, "S-A")[0]);
                BeginTurn();
            }
            else Phase = Phase.Setup;
        }

        /// <summary>Mulligan iniziale (N-06, da BL-48): le carte scelte vanno in fondo al mazzo, se ne pescano altrettante meno una. Lista vuota = tieni la mano.</summary>
        public string Mulligan(int player, List<int> handIndexes)
        {
            if (Phase != Phase.Mulligan || player != SetupPlayer) return "Non è il tuo momento di decidere il Mulligan.";
            var p = Players[player];
            var idx = handIndexes.Distinct().OrderByDescending(i => i).ToList();
            if (idx.Any(i => i < 0 || i >= p.Hand.Count)) return "Carta non valida.";
            foreach (var i in idx) { p.Deck.Add(p.Hand[i]); p.Drawn.Remove(p.Hand[i]); p.Hand.RemoveAt(i); }
            for (int i = 0; i < idx.Count - 1; i++) Draw(player, true);
            Say(player, "mulligan", idx.Count == 0 ? $"G{player + 1} tiene la mano." : $"G{player + 1} fa Mulligan: {idx.Count} carte in fondo al mazzo, {idx.Count - 1} pescate.");
            if (player == FirstPlayer) SetupPlayer = 1 - player; else AfterMulligan();
            return null;
        }

        // ---------- letture ----------
        public CardDef Def(string id) => Cards[id];
        public CardDef Def(Unit u) => Cards[u.CardId];
        public Unit Gm(int player) => Units[player];
        public Unit UnitAt(Cell c) => Units.FirstOrDefault(u => u.Placed && u.Pos.Equals(c));
        public int Actor => Phase == Phase.Setup || Phase == Phase.Mulligan ? SetupPlayer : Phase == Phase.Response ? Priority : Phase == Phase.Choice ? Pending.Player : Phase == Phase.Over ? -1 : Active;
        int Mod(Unit u, string stat) => u.Mods.Where(m => m.Stat == stat).Sum(m => m.Amount);
        /// <summary>Parola chiave scritta sulla carta oppure data da un effetto (Swift, Venomous, Frost…).</summary>
        public bool Has(Unit u, string k) => Def(u).Keywords.Contains(k) || u.Mods.Any(m => m.Stat == k);
        public int Attack(Unit u) => Math.Max(0, Def(u).Attack + Mod(u, "attack"));
        public int MaxHealth(Unit u) => Def(u).Health + Mod(u, "health");
        public int Health(Unit u) => MaxHealth(u) - u.Damage;
        public int MoveMax(Unit u) => Math.Max(1, Preset.N("moveMax") + Def(u).Move + Mod(u, "move"));
        public int Armor(Unit u) => Def(u).Armor + Mod(u, "armor");
        public bool Rooted(Unit u) => u.Mods.Any(m => m.Stat == "root" || m.Stat == "frozen");
        int Adjacency => int.Parse(Preset.C("adjacency"));
        bool EnemyAt(int player, Cell c) { var u = UnitAt(c); return u != null && u.Owner != player; }
        // Flying: chi vola ignora le differenze d'altezza anche per vedere.
        // shortcut: con la linea di vista a zone (LOS-Z) un'unità ferma su un muro non vede e non è vista; da definire se quella variante servirà coi volanti
        public bool Sees(Unit from, Cell target) => Preset.C("los") == "LOS-Z" ? Board.LosZone(from.Pos, target) : Board.Los(from.Pos, target, c => EnemyAt(from.Owner, c), Preset.C("losLine"), Has(from, "flying"));
        public bool InAttackRange(Unit a, Unit d) => InRange(a, d.Pos);
        /// <summary>Taunt: se chi attacca vede un'unità con Taunt, le unità senza Taunt adiacenti a lei non si possono attaccare.</summary>
        bool Protected(Unit a, Unit d) => !Has(d, "taunt") && Units.Any(t => t.Placed && t.Owner == d.Owner && t != d && Has(t, "taunt") && Board.Adjacent(t.Pos, d.Pos, 8) && Sees(a, t.Pos));
        /// <summary>Flying (decisione del 28 nov 2026): la possono attaccare solo le unità che volano o che attaccano a distanza.
        /// Chi è in mischia non la raggiunge, ma le restituisce i danni quando è lei ad attaccarlo da vicino (regole normali dello scambio).</summary>
        bool OutOfReach(Unit a, Unit d) => Has(d, "flying") && !Has(a, "flying") && Def(a).Range != "ranged" && !Dual(a);
        bool CanAttack(Unit a, Unit d) => InAttackRange(a, d) && !Protected(a, d) && !OutOfReach(a, d);
        /// <summary>Terreno su cui l'unità può stare: non un ostacolo, salvo i muri per chi vola.</summary>
        bool Terrain(Unit u, Cell c) => Board.InMap(c) && (!Board.BlocksMove(c) || (Has(u, "flying") && Board.Code(c) == "W"));
        bool CanStand(Unit u, Cell c) => Terrain(u, c) && UnitAt(c) == null;
        // N-05 doppio profilo (H10): adiacente vale il profilo in mischia, altrimenti quello a distanza. Con «dual» la carta lo ha sempre (Nagan).
        bool Dual(Unit u) => (Preset.C("attackProfile") == "doppio" || Def(u).Keywords.Contains("dual")) && Def(u).AltAttack > 0;
        bool Adj(Unit a, Cell c) => Board.Adjacent(a.Pos, c, Adjacency);
        bool InRange(Unit a, Cell c) => Def(a).Range == "ranged" ? Sees(a, c) || (Dual(a) && Adj(a, c)) : Adj(a, c) || (Dual(a) && Sees(a, c));
        public int AttackAt(Unit a, Cell c) => !Dual(a) || Adj(a, c) == (Def(a).Range == "melee") ? Attack(a) : Math.Max(0, Def(a).AltAttack + Mod(a, "attack"));
        bool StrikesBack(Unit t, Unit a) => Adj(t, a.Pos) && (Def(t).Range == "melee" || Dual(t)); // F1-33 + H6
        public string RoleOf(Unit u) => Preset.C("moveStyle") == "re" ? "king" : u.Id < 2 ? Preset.C("gmRole") : u.Role ?? Def(u).Role ?? "pawn";
        Cell Was(StackItem it, Unit u) => it.Positions.TryGetValue(u.Id, out var c) ? c : u.Pos;

        // ---------- risorse fuori dal mazzo (F2-10) ----------
        void Grant(int player)
        {
            var guild = Def(Gm(player)).Guild; var card = Cards.Values.FirstOrDefault(c => c.Type == CardType.Resource && c.Guild == guild);
            if (card == null) return; // mazzo senza carte risorsa della gilda: non c'è una carta da mettere in gioco
            Players[player].Resources.Add(new Permanent { CardId = card.Id }); Players[player].Granted++;
        }

        // ---------- alleati (F1-10, F1-29) ----------
        /// <summary>c: la carta da evocare, se le sue parole chiave aggiungono caselle (accanto a una propria unità, accanto a una preda).</summary>
        public List<Cell> SummonCells(int player, CardDef c = null) => Board.All().Where(k => Board.Code(k) == "." && UnitAt(k) == null &&
            ((Preset.C("summonZone") == "territorio" ? Board.Zone(k) == "G" + (player + 1)
                : Preset.C("summonZone") == "torre" ? Board.Tower(player) != null && Board.Adjacent(k, Board.Tower(player).Value, 8) : Board.Adjacent(k, Gm(player).Pos, 8))
            || (c != null && c.Keywords.Contains("nearFriend") && Units.Any(u => u.Placed && u.Owner == player && Board.Adjacent(k, u.Pos, 8)))
            || (c != null && c.Keywords.Contains("ambush") && Prey(player, k).Any()))).ToList();
        /// <summary>Deadly Roofdroppers: unità nemiche non Guildmaster e non gialle («non-Rogue») adiacenti a quella casella.</summary>
        IEnumerable<Unit> Prey(int player, Cell k) => Units.Where(u => u.Placed && u.Owner != player && u.Id >= 2 && Def(u).Guild != Guild.Yellow && Board.Adjacent(k, u.Pos, 8));
        public List<Unit> Namesakes(int player, CardDef c) => Units.Where(u => u.Owner == player && u.Id >= 2 && u.Placed && u.CardId == c.Id).ToList();
        bool Replaces(int player, CardDef c) => Preset.C("sameName") == "sostituisce" && Namesakes(player, c).Count > 0;
        /// <summary>Dove si gioca una carta alleato: una casella di evocazione, oppure (variante «sostituisce») la pedina con lo stesso nome.</summary>
        public List<Cell> SummonDests(int player, CardDef c) => Replaces(player, c) ? Namesakes(player, c).Select(u => u.Pos).ToList() : SummonCells(player, c);
        static readonly string[] RolePool = { "knight", "bishop", "king", "queen", "rook", "pawn", "pawn" };
        /// <summary>Pezzi degli scacchi ancora liberi per un alleato che entra (variante «scelta»). Il pezzo di una pedina che sta per essere rimossa o sostituita è libero.</summary>
        public List<string> AvailableRoles(int player, CardDef c)
        {
            var free = RolePool.ToList(); bool keep = Preset.C("sameName") == "nuova";
            if (Preset.C("gmRole") == "king") free.Remove("king"); // il Re è del Guildmaster; se il Guildmaster muove in altro modo, il Re è disponibile
            foreach (var u in Units.Where(u => u.Owner == player && u.Id >= 2 && u.Placed && (keep || u.CardId != c.Id))) free.Remove(RoleOf(u));
            return free.Distinct().ToList();
        }
        bool Weak(Unit u) => Preset.C("summonSick") == "sni" && u.SummonTurn == Turn && !Has(u, "swift");
        string SummonLimit(int player, CardDef c)
        {
            if (Replaces(player, c)) return null; // nessuna pedina nuova
            var mine = Units.Where(u => u.Owner == player && u.Placed && !Has(u, "token") && (Preset.C("sameName") != "rimpiazza" || u.Id < 2 || u.CardId != c.Id)).ToList();
            if (mine.Count >= Preset.N("maxUnits")) return $"hai già {mine.Count} miniature sulla board (massimo {Preset.N("maxUnits")}, F2-01)";
            if (c.Keywords.Contains("unique") && Preset.C("sameName") == "nuova" && Namesakes(player, c).Count > 0) return $"{c.Name} è Unique e ne hai già una in campo (F1-64)";
            if (Preset.C("moveStyle") == "ruoli" && mine.Any(u => u.Id >= 2 && RoleOf(u) == (c.Role ?? "pawn"))) return $"hai già una pedina col ruolo {Names.Role(c.Role)} (una per tipo, F4C-02)";
            if (Preset.C("moveStyle") == "scelta" && AvailableRoles(player, c).Count == 0) return "non hai più pezzi degli scacchi disponibili";
            return null;
        }
        void Summon(StackItem it, CardDef c)
        {
            var p = Players[it.Controller]; bool pick = Preset.C("moveStyle") == "scelta";
            if (Replaces(it.Controller, c))
            {   // la pedina con lo stesso nome resta dov'è e viene rinnovata; la carta giocata va negli scarti
                var old = Namesakes(it.Controller, c).FirstOrDefault(x => x.Pos.Equals(it.Dest));
                p.Discard.Add(c.Id);
                if (old == null) { Say(it.Controller, "resolve", $"{c.Name} non ha effetto: la pedina da sostituire non è più in {it.Dest}. La carta va negli scarti.", true); return; }
                old.Damage = 0; old.Venom = 0; int removed = 0;
                foreach (var i in (it.Drop ?? new List<int>()).Distinct().OrderByDescending(k => k)) if (i >= 0 && i < old.Mods.Count) { old.Mods.RemoveAt(i); removed++; }
                if (pick && AvailableRoles(it.Controller, c).Contains(it.Role)) old.Role = it.Role;
                Say(it.Controller, "resolve", $"{c.Name} sostituisce la pedina in {it.Dest}: vita piena, veleno rimosso, {removed} effetti tolti" + (pick ? $", pezzo {Names.Role(old.Role)}." : "."));
                return;
            }
            string fail = !SummonCells(it.Controller, c).Contains(it.Dest) ? $"{it.Dest} non è più disponibile" : SummonLimit(it.Controller, c)
                ?? (pick && !AvailableRoles(it.Controller, c).Contains(it.Role) ? $"il pezzo {Names.Role(it.Role)} non è più disponibile" : null);
            if (fail != null) { p.Discard.Add(c.Id); Say(it.Controller, "resolve", $"{c.Name} non entra in gioco: {fail}. La carta va negli scarti.", true); return; }
            if (Preset.C("sameName") == "rimpiazza")
                foreach (var old in Namesakes(it.Controller, c))
                {
                    old.Placed = false; old.Dead = true; p.Discard.Add(old.CardId);
                    Say(it.Controller, "resolve", $"La vecchia pedina di {c.Name} in {old.Pos} viene rimossa: entra quella nuova.", true);
                }
            Enter(it.Controller, c, it.Dest, pick ? it.Role : null);
        }

        /// <summary>Mette in campo un'unità (evocazione, ritorno dagli scarti, token) e risolve ciò che accade al suo ingresso.</summary>
        Unit Enter(int player, CardDef c, Cell dest, string role)
        {
            string sick = c.Keywords.Contains("swift") ? "no" : Preset.C("summonSick");
            var u = new Unit { Id = Units.Count, Owner = player, CardId = c.Id, Pos = dest, Placed = true, Tapped = sick == "si", SummonTurn = Turn, Role = role, Stealth = c.Keywords.Contains("stealth") };
            Units.Add(u);
            Say(player, "resolve", $"{c.Name} entra in gioco in {dest}" + (role != null ? $" come {Names.Role(u.Role)}" : "")
                + (sick == "si" ? ", tappato: agirà dal prossimo turno (F1-30)." : sick == "sni" ? ", pronto ma con debolezza da evocazione: in questo turno non può essere tappato." : ", pronto."));
            // con più prede adiacenti sceglie il giocatore; la prima proposta è la più costosa
            if (c.Keywords.Contains("ambush")) AskCell(player, "prey", u, c, Prey(player, dest).OrderByDescending(x => Def(x).CostColored + Def(x).CostGeneric).Select(x => x.Pos).ToList());
            foreach (var e in c.Enters) Trigger(u, e);
            TowerEffect(u, "Enter");
            return u;
        }

        // ---------- mostri (F3-06) ----------
        public Dictionary<string, int> MonsterDamage = new Dictionary<string, int>();
        public static readonly string[] MonsterKinds = { "cura", "attacco", "pesca" };
        public Dictionary<string, string> MonsterKind = new Dictionary<string, string>(); // casella → tipo del mostro che la occupa
        public List<string> MonsterDeck = new List<string>();                             // mazzo dei mostri, fuori dal gioco
        public int MonsterMax(Cell c) => MonsterKind.TryGetValue(c.Name, out var k) ? Preset.N("monsterHp_" + k) : 0;
        public int MonsterHp(Cell c) => MonsterMax(c) - (MonsterDamage.TryGetValue(c.Name, out var d) ? d : 0);
        void SpawnMonster(Cell c)
        {
            if (MonsterDeck.Count == 0) return;
            string k = MonsterDeck[0]; MonsterDeck.RemoveAt(0); MonsterKind[c.Name] = k; MonsterDamage.Remove(c.Name);
            Say(-1, "monster", $"Dal mazzo dei mostri esce un mostro «{k}» in {c}: punti vita {MonsterMax(c)}, danno {Preset.N("monsterAtk_" + k)} (nel mazzo restano {MonsterDeck.Count} carte).", true);
        }
        IEnumerable<Cell> LiveMonsters(int player) => Preset.C("monsters") != "attivi" ? Enumerable.Empty<Cell>()
            : Board.All().Where(c => Board.Code(c) == "M" && MonsterHp(c) > 0 && !Players[player].SkipMonsters.Contains(c.Name));
        Cell? MonsterInRange(Unit a) => LiveMonsters(a.Owner).Where(c => InRange(a, c)).Select(c => (Cell?)c).FirstOrDefault();
        /// <summary>Codice di un bersaglio che non è un'unità (Torre o mostro), da passare come «prefer».</summary>
        public static int CellTarget(Cell c) => -1000 - (c.Y * 100 + c.X);
        /// <summary>Tutto ciò che il giocatore può scegliere come bersaglio del combattimento automatico (vale solo se è a portata).</summary>
        public List<(int Code, string Label)> TargetChoices(int player)
        {
            var l = Units.Where(u => u.Owner != player && u.Placed).Select(u => (u.Id, $"{Def(u).Name} in {u.Pos}")).ToList();
            int e = 1 - player;
            if (Preset.C("towerHp") == "si" && TowerActive(e)) l.Add((CellTarget(Board.Tower(e).Value), $"Torre di G{e + 1}"));
            foreach (var c in LiveMonsters(player)) l.Add((CellTarget(c), $"Mostro «{MonsterKind[c.Name]}» in {c}"));
            return l;
        }
        void HitMonster(Unit a, Cell mc)
        {
            int hit = AttackAt(a, mc); a.HasAttacked = true;
            string kind = MonsterKind[mc.Name];
            MonsterDamage[mc.Name] = MonsterMax(mc) - MonsterHp(mc) + hit;
            Say(a.Owner, "combat", $"Combattimento automatico: {Def(a).Name} infligge {hit} al mostro «{kind}» in {mc} (punti vita {Math.Max(0, MonsterHp(mc))}/{MonsterMax(mc)}).", true);
            if (MonsterHp(mc) > 0)
            {
                int back = Preset.N("monsterAtk_" + kind);
                if (back > 0 && Adj(a, mc)) { back = Hurt(null, a, back); Say(a.Owner, "combat", $"Il mostro restituisce {back} a {Def(a).Name} (Salute {Health(a)}/{MaxHealth(a)}).", true); }
                return;
            }
            var p = Players[a.Owner]; var gm = Gm(a.Owner); p.MonsterKills++;
            Say(a.Owner, "monster", $"Il mostro «{kind}» in {mc} è sconfitto da G{a.Owner + 1} (mostri sconfitti: {p.MonsterKills}).", true);
            int gain = Preset.N("monsterGain_" + kind);
            switch (kind)
            {
                case "cura": gm.Damage = Math.Max(0, gm.Damage - gain); Say(a.Owner, "monster", $"Beneficio: {Def(gm).Name} cura {gain} (Salute {Health(gm)}/{MaxHealth(gm)}).", true); break;
                case "pesca": Say(a.Owner, "monster", $"Beneficio: pesca {gain} {(gain == 1 ? "carta" : "carte")}.", true); for (int i = 0; i < gain; i++) Draw(a.Owner, false); break;
                case "attacco": gm.Mods.Add(new Modifier { Stat = "attack", Amount = gain, ExpiresTurn = -1, Source = "mostro" }); Say(a.Owner, "monster", $"Beneficio: {Def(gm).Name} ottiene +{gain} Attacco permanente.", true); break;
            }
            if (Preset.C("monsterNext") == "nuovo") SpawnMonster(mc);
            int need = Preset.N("monsterWin");
            if (need > 0 && p.MonsterKills >= need && Phase != Phase.Over) Win(a.Owner, $"G{a.Owner + 1} ha sconfitto {p.MonsterKills} mostri (F3-08)");
        }

        // ---------- edifici (F3-12/13, H30): le carte risorsa in gioco, bersagliabili dai danni ----------
        public static int BuildingTarget(int owner, int index) => -2 - (owner * 100 + index);
        bool BuildingOk(int player, CardDef c, int targetId)
        {
            int k = -2 - targetId, owner = k / 100, idx = k % 100;
            return Preset.C("buildings") == "si" && owner < 2 && idx < Players[owner].Resources.Count && (c.Target == "any" || (c.Target == "enemy" && owner != player))
                && c.Effects.Any(e => e.Kind == "damage") && c.Effects.All(e => e.Kind == "damage" || e.Kind == "healOwn");
        }
        public bool AnyBuildingTarget(int player, CardDef c) => Enumerable.Range(0, 2).Any(o => BuildingOk(player, c, BuildingTarget(o, 0)));
        void HitBuilding(StackItem it, CardDef c, Unit me)
        {
            var res = Players[it.BuildingOwner].Resources;
            // shortcut: l'edificio è ricordato per posizione; se nel frattempo ne è stato distrutto un altro prima di lui, l'effetto cade su quello che ne ha preso il posto
            if (it.BuildingIndex >= res.Count) { Say(it.Controller, "resolve", $"{c.Name} non ha effetto: l'edificio non è più in gioco.", true); return; }
            var b = res[it.BuildingIndex]; int dmg = c.Effects.Where(e => e.Kind == "damage").Sum(e => e.Amount);
            b.Damage += dmg;
            Say(it.Controller, "resolve", $"{c.Name}: {dmg} danni all'edificio {Def(b.CardId).Name} di G{it.BuildingOwner + 1} (Struttura {Math.Max(0, Preset.N("buildingHp") - b.Damage)}/{Preset.N("buildingHp")}).");
            if (b.Damage >= Preset.N("buildingHp"))
            {
                res.RemoveAt(it.BuildingIndex); Players[it.BuildingOwner].Discard.Add(b.CardId);
                Say(it.Controller, "resolve", $"L'edificio {Def(b.CardId).Name} di G{it.BuildingOwner + 1} è distrutto e va negli scarti (F3-12).", true);
            }
            foreach (var e in c.Effects.Where(e => e.Kind == "healOwn")) { me.Damage = Math.Max(0, me.Damage - e.Amount); Say(it.Controller, "resolve", $"{c.Name}: cura {e.Amount} a {Def(me).Name} (Salute {Health(me)}/{MaxHealth(me)})."); }
        }

        // ---------- setup ----------
        public List<Cell> StartOptions(int player) =>
            Phase != Phase.Setup || player != SetupPlayer ? new List<Cell>() : Board.StartCells(player, "S-B").Where(c => UnitAt(c) == null).ToList();

        public string ChooseStart(int player, Cell c)
        {
            if (Phase != Phase.Setup || player != SetupPlayer) return "Non è il tuo momento di scegliere la partenza.";
            if (!StartOptions(player).Contains(c)) return "La partenza deve essere una casella libera adiacente alla tua Torre (F4b-16/17).";
            Place(player, c);
            if (Units.All(u => u.Placed)) BeginTurn(); else SetupPlayer = 1 - player;
            return null;
        }
        void Place(int player, Cell c) { var u = Gm(player); u.Pos = c; u.Placed = true; Say(player, "setup", $"{Def(u).Name} parte in {c}."); }

        // ---------- Torri attive (varianti) ----------
        public int[] TowerDamage = new int[2];
        public int TowerHp(int player) => Preset.N("towerHpMax") - TowerDamage[player];
        public bool TowerActive(int player) => Board.Tower(player) != null && (Preset.C("towerHp") == "no" || TowerHp(player) > 0);
        public bool NearTower(Cell c, int player) => Board.Adjacent(c, Board.Tower(player).Value, 8);
        /// <summary>when: «Enter» (l'unità è appena arrivata nella casella) oppure «Start» (inizio del suo turno).</summary>
        void TowerEffect(Unit u, string when)
        {
            for (int i = 0; i < 2; i++)
            {
                if (!TowerActive(i) || !NearTower(u.Pos, i)) continue;
                bool own = i == u.Owner; string how = when == "Enter" ? "entra accanto" : "inizia il turno accanto";
                string key = (own ? "towerHeal" : "towerDmg") + when;
                if (Preset.C(key) != "si") continue;
                int x = Preset.N(key + "X");
                if (own)
                {
                    int n = Math.Min(u.Damage, x); if (n == 0) continue;
                    u.Damage -= n; Say(u.Owner, "tower", $"{Def(u).Name} {how} alla propria Torre: cura {n} (Salute {Health(u)}/{MaxHealth(u)}).", true);
                }
                else
                {
                    x = Hurt(null, u, x);
                    Say(i, "tower", $"{Def(u).Name} {how} alla Torre nemica: subisce {x} danni (Salute {Health(u)}/{MaxHealth(u)}).", true);
                }
            }
            CheckDeaths();
        }
        /// <summary>H26: la Torre nemica è un bersaglio del combattimento automatico solo se ha punti vita e non c'è un'unità nemica da colpire.</summary>
        bool CanHitTower(Unit a)
        {
            int e = 1 - a.Owner;
            if (Preset.C("towerHp") != "si" || !TowerActive(e)) return false;
            var t = Board.Tower(e).Value;
            return InRange(a, t);
        }

        // ---------- turno ----------
        void BeginTurn()
        {
            Turn++; Phase = Phase.Main;
            var p = Players[Active]; p.ResourcesPlayedThisTurn = 0; p.ActionsThisTurn = 0;
            foreach (var u in Units.Where(u => u.Owner == Active)) { if (!Has(u, "stun")) u.Tapped = false; u.HasAttacked = false; u.MovedThisTurn = false; }
            foreach (var r in p.Resources) r.Tapped = false;
            p.TappedItems.Clear();
            if (Preset.C("resourceModel") == "crescente" && p.Granted < Preset.N("resourceX")) Grant(Active);
            if (Preset.C("gmResource") == "si") p.Pool[Def(Gm(Active)).Guild]++;
            Say(Active, "turn", $"— Turno {Turn}: G{Active + 1}. Le sue unità e le sue {p.Resources.Count} carte risorsa si stappano.", true);
            foreach (var u in Units.Where(u => u.Owner == Active && u.Placed && u.Tapped && Has(u, "stun"))) Say(Active, "rule", $"{Def(u).Name} non si stappa in questo turno.", true);
            if (p.NextResources > 0)
            {
                p.Pool[Def(Gm(Active)).Guild] += p.NextResources;
                Say(Active, "resource", $"G{Active + 1} aggiunge {p.NextResources} risorse promesse dal turno scorso.", true); p.NextResources = 0;
            }
            if (Preset.C("monsterLife") == "ripristinata")
                foreach (var c in Board.All().Where(c => MonsterHp(c) > 0 && MonsterDamage.ContainsKey(c.Name))) { MonsterDamage.Remove(c.Name); Say(-1, "rule", $"Il mostro in {c} torna a vita piena.", true); }
            if (Preset.C("allyLife") == "ripristinata")
                foreach (var u in Units.Where(u => u.Id >= 2 && u.Placed && u.Damage > 0)) { u.Damage = 0; Say(u.Owner, "rule", $"{Def(u).Name} torna a vita piena (N-01).", true); }
            foreach (var u in Units.Where(u => u.Owner == Active && u.Placed && u.Venom > 0))
            {   // F1-65: 1 danno a inizio turno, indipendentemente dal numero di segnalini
                u.Damage++; Say(Active, "venom", $"{Def(u).Name} è avvelenato: subisce 1 danno (Salute {Health(u)}/{MaxHealth(u)}).", true);
                if (Preset.C("venom") == "cala") { u.Venom--; Say(Active, "venom", $"{Def(u).Name} perde un segnalino veleno (ne restano {u.Venom}).", true); }
            }
            CheckDeaths(); if (Phase == Phase.Over) return;
            foreach (var u in Units.Where(u => u.Owner == Active && u.Placed).ToList()) TowerEffect(u, "Start");
            if (Phase == Phase.Over) return;
            if (Turn == 1 && Preset.N("skipFirstDraw") == 1) Say(Active, "draw", "Il primo giocatore salta la prima pesca (F1-52).", true);
            else for (int i = 0; i < Preset.N("drawPerTurn") && Phase != Phase.Over; i++) Draw(Active, false);
        }

        void Draw(int player, bool opening)
        {
            var p = Players[player];
            if (p.Deck.Count == 0)
            {
                if (Preset.C("deckOut") == "perde") Win(1 - player, $"G{player + 1} deve pescare da un mazzo vuoto");
                else Say(player, "draw", "Mazzo vuoto: pesca saltata (F1-55).", true);
                return;
            }
            var c = p.Deck[0]; p.Deck.RemoveAt(0); p.Hand.Add(c); p.Drawn.Add(c);
            if (!opening) Say(player, "draw", $"G{player + 1} pesca una carta.", true);
        }

        public string WhyNotEndTurn(int player)
        {
            if (Phase != Phase.Main || player != Active) return "Puoi finire il turno solo nella tua fase principale, con la pila vuota.";
            if (Preset.C("mandatoryMove") != "si") return null;
            var mine = Units.Where(u => u.Owner == player && u.Placed).ToList();
            var can = mine.Where(u => !u.MovedThisTurn && WhyNotMove(player, u.Id) == null).ToList();
            if (can.Count == 0) return null;
            if (Preset.C("obligation") == "OBB-B" && mine.Count > 1) return "Movimento obbligatorio (F3-03, OBB-B): deve ancora muovere " + string.Join(", ", can.Select(u => Def(u).Name)) + ".";
            if (mine.Any(u => u.MovedThisTurn)) return null;
            return mine.Count == 1 ? "Movimento obbligatorio (F3-03): devi muovere il tuo Guildmaster prima di finire il turno."
                : "Movimento obbligatorio (F3-03, OBB-A): devi muovere almeno una tua unità prima di finire il turno.";
        }

        public string EndTurn(int player)
        {
            var why = WhyNotEndTurn(player); if (why != null) return why;
            // finestra di fine turno (decisione del 15 nov): prima che il turno finisca si può sempre rispondere con istantanee e abilità
            Say(player, "turn", $"G{player + 1} dichiara la fine del turno: finestra di risposta di fine turno.");
            Stack.Add(new StackItem { Kind = "end", Controller = player });
            Phase = Phase.Response; Priority = 1 - player;
            return null;
        }

        string FinishTurn(int player)
        {
            var gm = Gm(player);
            if (Preset.C("mandatoryMove") == "si" && !Units.Any(u => u.Owner == player && u.Placed && u.MovedThisTurn)) Say(player, "rule", $"{Def(gm).Name} non poteva muoversi: l'obbligo di movimento decade (decisione del 14 nov).", true);
            // il pool si svuota a fine turno per entrambi: una risorsa prodotta in risposta non si porta nel proprio turno
            foreach (var pl in Players) foreach (var g in pl.Pool.Keys.ToList()) pl.Pool[g] = 0;
            foreach (var u in Units) u.Mods.RemoveAll(m => m.ExpiresTurn == Turn);
            foreach (var u in Units.Where(u => u.Placed && Has(u, "token")).ToList()) { Say(u.Owner, "rule", $"{Def(u).Name} è sacrificato a fine turno.", true); Leave(u, "discard"); }
            Say(player, "turn", $"G{player + 1} termina il turno. Risorse non spese perse (F1-45).");
            CheckDeaths(); if (Phase == Phase.Over) return null;
            if (Players[player].Hand.Count > Preset.N("handLimit")) { Phase = Phase.Discard; return null; }
            NextTurn(); return null;
        }

        void NextTurn()
        {
            var p = Players[Active];
            if (p.ExtraTurns > 0) { p.ExtraTurns--; Say(Active, "turn", $"G{Active + 1} gioca un turno extra.", true); } else Active = 1 - Active;
            BeginTurn();
        }

        public string DiscardCard(int player, int handIndex)
        {
            if (Phase != Phase.Discard || player != Active) return "Non devi scartare ora.";
            var p = Players[player]; var c = p.Hand[handIndex];
            p.Hand.RemoveAt(handIndex); p.Discard.Add(c);
            Say(player, "discard", $"G{player + 1} scarta {Def(c).Name} (limite di mano {Preset.N("handLimit")}).");
            if (p.Hand.Count <= Preset.N("handLimit")) NextTurn();
            return null;
        }

        // ---------- movimento ----------
        /// <summary>Destinazioni legali per geometria (non controlla tap, turno o Root).</summary>
        public Dictionary<Cell, List<Cell>> MovesFor(int unitId, int? maxSteps = null)
        {
            var u = Units[unitId]; bool fly = Has(u, "flying"); // Flying: sorvola muri, alture e unità; può fermarsi anche su un muro
            bool steps = maxSteps != null || Preset.C("moveStyle") == "passi" || RoleOf(u) == "steps"; // le carte che spostano di N caselle restano a passi
            var m = steps ? Board.Reach(u.Pos, maxSteps ?? MoveMax(u), c => fly || !EnemyAt(u.Owner, c), c => CanStand(u, c), fly)
                : Board.ChessReach(u.Pos, RoleOf(u), c => fly ? CanStand(u, c) : UnitAt(c) == null, fly);
            if (maxSteps == null && Phase == Phase.Main && Preset.C("assault") != "no" && !u.HasAttacked && !Has(u, "frozen"))
                foreach (var e in Units.Where(x => x.Owner != u.Owner && x.Placed && Terrain(u, x.Pos) && !Protected(u, x) && !OutOfReach(u, x) && (x.Id >= 2 || Preset.C("assault") == "tutti" || (Preset.C("assault") == "nogm" && u.Id >= 2))))
                {   // N-03: la casella di un nemico è una destinazione se ci si arriva accanto con un passo ancora da fare (o si è già accanto)
                    var near = m.Where(k => Board.Adjacent(k.Key, e.Pos, 8) && (!steps || k.Value.Count < MoveMax(u))).OrderBy(k => k.Value.Count).Select(k => k.Value).FirstOrDefault();
                    if (Board.Adjacent(u.Pos, e.Pos, 8)) near = new List<Cell>();
                    if (near != null) m[e.Pos] = new List<Cell>(near) { e.Pos };
                }
            // variante: restare fermi è una mossa (solo nel proprio turno, non per le carte che spostano né per lo spostamento in risposta)
            if (maxSteps == null && Phase == Phase.Main && Preset.C("stayMove") == "si") m[u.Pos] = new List<Cell>();
            return m;
        }

        // ---------- attacco senza cambiare casella (variante) ----------
        public string WhyNotAttack(int player, int unitId)
        {
            var u = Units[unitId];
            if (Preset.C("attackNoMove") != "si") return "In questo preset si combatte solo dopo un movimento.";
            if (player != Actor || Phase != Phase.Main) return "Si attacca solo nella propria fase principale.";
            if (u.Owner != player || !u.Placed) return "Puoi attaccare solo con le tue unità.";
            if (u.Tapped) return $"{Def(u).Name} è tappato: anche l'attacco senza cambiare casella si fa tappando la carta.";
            if (Weak(u)) return $"{Def(u).Name} è appena entrato: ha debolezza da evocazione e in questo turno non può essere tappato.";
            if (u.HasAttacked) return $"{Def(u).Name} ha già attaccato in questo turno (F1-27).";
            if (Has(u, "frozen")) return $"{Def(u).Name} è bloccato da Frost: non può attaccare né muoversi.";
            if (!Units.Any(d => d.Owner != player && d.Placed && CanAttack(u, d)) && !CanHitTower(u) && MonsterInRange(u) == null) return $"Nessun nemico {(Def(u).Range == "ranged" ? "in linea di tiro" : "a contatto")}.";
            return null;
        }
        public string DeclareAttack(int player, int unitId, int prefer = -1)
        {
            var why = WhyNotAttack(player, unitId); if (why != null) return why;
            var u = Units[unitId];
            // decisione del 15 nov: il tap È il movimento, anche se la pedina non cambia casella. Ordine: tap > movimento > attacco.
            u.Tapped = true; u.MovedThisTurn = true;
            Say(player, "attack", $"{Def(u).Name} si tappa e attacca restando in {u.Pos}.");
            var item = new StackItem { Kind = "attack", Controller = player, UnitId = unitId, From = u.Pos, Prefer = prefer };
            foreach (var x in Units) item.Positions[x.Id] = x.Pos;
            Stack.Add(item); Phase = Phase.Response; Priority = 1 - player;
            return null;
        }

        public string WhyNotMove(int player, int unitId)
        {
            var u = Units[unitId];
            if (player != Actor) return "Non è il tuo momento di agire.";
            if (u.Owner != player || !u.Placed) return "Puoi muovere solo le tue unità.";
            if (Phase != Phase.Main && Phase != Phase.Response) return "Ora non si può muovere.";
            bool byDiscard = Phase == Phase.Response && Preset.C("dodge") == "SCH-SCARTO";
            if (u.Tapped) // il movimento è sempre subordinato al tap, salvo che una carta dica altro
                return $"{Def(u).Name} è tappato: " + (Phase == Phase.Response ? "un'unità tappata non può spostarsi in risposta." : "si muove tappando la carta (F1-24).");
            if (Weak(u)) return $"{Def(u).Name} è appena entrato: ha debolezza da evocazione e in questo turno non può essere tappato.";
            if (Phase == Phase.Response && Preset.C("dodgeOnlyVsAttack") == "si" && !UnderAttack(u)) return "Ci si sposta in risposta solo a un attacco contro questa unità (N-08).";
            if (byDiscard && Players[player].Hand.Count == 0) return "Per spostarti in risposta devi scartare una carta, ma non ne hai in mano.";
            if (Has(u, "frozen")) return $"{Def(u).Name} è bloccato da Frost: non può attaccare né muoversi.";
            if (Rooted(u)) return $"{Def(u).Name} è bloccato da Root (CS-21).";
            if (MovesFor(unitId).Count == 0) return $"{Def(u).Name} non ha caselle raggiungibili.";
            return null;
        }

        /// <summary>H24: un'unità è «sotto attacco» se in cima alla pila c'è un movimento nemico che porterebbe al combattimento contro di lei,
        /// oppure una carta o un'abilità nemica che le infliggerebbe danni.</summary>
        public bool UnderAttack(Unit u)
        {
            if (Stack.Count == 0) return false;
            var top = Stack[Stack.Count - 1];
            if (top.Controller == u.Owner || top.Kind == "end") return false;
            if (top.Kind != "card") { var a = Units[top.UnitId]; return !a.HasAttacked && CanAttack(a, u); }
            var c = Def(top.CardId);
            return (top.TargetId == u.Id && c.Is("damage")) || (c.Is("damageCross") && Cross(top.Dest).Contains(u.Pos)) || (c.Is("damageSquare") && Square(top.Dest).Contains(u.Pos));
        }

        /// <summary>discardIndex: carta della mano da scartare, richiesta solo per lo spostamento in risposta con SCH-SCARTO.</summary>
        public string Move(int player, int unitId, Cell dest, int discardIndex = -1, int prefer = -1)
        {
            var why = WhyNotMove(player, unitId); if (why != null) return why;
            var u = Units[unitId];
            if (!MovesFor(unitId).TryGetValue(dest, out var path))
                return $"{dest} non è raggiungibile: da 1 a {MoveMax(u)} caselle, non attraverso muri o nemici, non su caselle occupate.";
            var from = u.Pos; string route = from + " → " + string.Join(" → ", path);
            if (Phase == Phase.Response)
            {   // H8: lo spostamento in risposta non apre un secondo combattimento automatico
                if (Preset.C("dodge") == "SCH-SCARTO")
                {
                    var hand = Players[player].Hand;
                    if (discardIndex < 0 || discardIndex >= hand.Count) return "Per spostarti in risposta devi scegliere una carta da scartare.";
                    var card = hand[discardIndex]; hand.RemoveAt(discardIndex); Players[player].Discard.Add(card);
                    u.Pos = dest; u.Tapped = true; u.MovedThisTurn = true;
                    Say(player, "dodge", $"{Def(u).Name} si sposta in risposta tappandosi e scartando {Def(card).Name} (SCH-SCARTO): {route}.");
                }
                else
                {
                    u.Pos = dest; u.Tapped = true; u.MovedThisTurn = true;
                    Say(player, "dodge", $"{Def(u).Name} si sposta in risposta tappandosi (SCH-TAP): {route}.");
                }
                TowerEffect(u, "Enter");
                Priority = 1 - player; return null;
            }
            var foe = UnitAt(dest); bool assault = foe != null && foe.Owner != player; // N-03: la casella di un nemico come destinazione
            if (assault)
            {   // l'unità si ferma nell'ultima casella libera del percorso: entra in quella nemica solo se vince
                prefer = foe.Id; route = from + string.Concat(path.Take(path.Count - 1).Select(c => " → " + c));
                dest = path.Count >= 2 ? path[path.Count - 2] : from;
            }
            u.Pos = dest; u.Tapped = true; u.MovedThisTurn = true;
            Say(player, "move", assault ? $"{Def(u).Name} si tappa e dichiara un Assalto contro {Def(foe).Name} in {foe.Pos} (N-03): {route}."
                : dest.Equals(from) ? $"{Def(u).Name} si tappa e resta in {from}: vale come movimento." : $"{Def(u).Name} si tappa e muove: {route}.");
            if (!dest.Equals(from)) TowerEffect(u, "Enter");
            if (Phase == Phase.Over || !u.Placed) return null;
            var item = new StackItem { Kind = "move", Controller = player, UnitId = unitId, From = from, Prefer = prefer, Assault = assault };
            foreach (var x in Units) item.Positions[x.Id] = x.Pos;
            Stack.Add(item); Phase = Phase.Response; Priority = 1 - player;
            return null;
        }

        // ---------- carte ----------
        /// <summary>Risorse spendibili ora: carte risorsa stappate di quel colore + risorse già prodotte e non spese (pool).</summary>
        public int Available(int player, Guild g) => Players[player].Pool[g] + Players[player].Resources.Count(r => !r.Tapped && Def(r.CardId).Makes() == g) + Rings(player, g).Count();
        /// <summary>Anelli assegnati al Guildmaster, ancora pronti, che producono quel colore (decisione del 29 nov 2026: gli anelli vanno al Guildmaster).</summary>
        IEnumerable<string> Rings(int player, Guild g) => Gm(player).Items.Where(id => Def(id).Makes() == g && !Players[player].TappedItems.Contains(id));
        public int AvailableTotal(int player) => Enum.GetValues(typeof(Guild)).Cast<Guild>().Sum(g => Available(player, g));
        /// <summary>flash: costo alternativo del Flashback (solo risorse della gilda).</summary>
        public bool CanPay(int player, CardDef c, bool flash = false) => flash ? Available(player, c.Guild) >= c.Flashback
            : Available(player, c.Guild) >= c.CostColored && AvailableTotal(player) >= c.CostColored + c.CostGeneric;
        void Spend(int player, Guild g)
        {
            var p = Players[player];
            var res = p.Resources.FirstOrDefault(r => !r.Tapped && Def(r.CardId).Makes() == g);
            if (p.Pool[g] > 0) p.Pool[g]--; else if (res != null) res.Tapped = true; else p.TappedItems.Add(Rings(player, g).First());
        }
        void Pay(int player, CardDef c, bool flash = false)
        {
            for (int i = 0; i < (flash ? c.Flashback : c.CostColored); i++) Spend(player, c.Guild);
            for (int i = 0; i < (flash ? 0 : c.CostGeneric); i++) // il generico consuma prima le risorse generiche, poi i colori diversi da quello della carta
                Spend(player, Enum.GetValues(typeof(Guild)).Cast<Guild>().Where(g => Available(player, g) > 0).OrderBy(g => g == Guild.Neutral ? 0 : g == c.Guild ? 2 : 1).First());
        }
        /// <summary>Tappa a mano un anello del proprio Guildmaster: 1 risorsa del suo colore nel pool fino a fine turno.</summary>
        public string TapRing(int player, string id)
        {
            if (player != Actor || (Phase != Phase.Main && Phase != Phase.Response)) return "Non è il tuo momento di agire.";
            var g = Cards.TryGetValue(id, out var c) ? c.Makes() : null;
            if (g == null || !Rings(player, g.Value).Contains(id)) return "Quell'anello non è pronto.";
            Players[player].TappedItems.Add(id); Players[player].Pool[g.Value]++;
            Say(player, "resource", $"G{player + 1} tappa {c.Name}: 1 risorsa {Names.Guild(g.Value)} nel pool fino a fine turno.");
            return null;
        }
        /// <summary>Tappa una propria carta risorsa senza giocare nulla: la risorsa va nel pool e resta spendibile fino a fine turno (decisione del 28 nov 2026).</summary>
        public string TapResource(int player, int index)
        {
            if (player != Actor || (Phase != Phase.Main && Phase != Phase.Response)) return "Non è il tuo momento di agire.";
            var res = Players[player].Resources;
            if (index < 0 || index >= res.Count || res[index].Tapped) return "Quella carta risorsa non è pronta.";
            var c = Def(res[index].CardId);
            if (c.Makes() == null)
            {   // Onyx lotus: tap e sacrificio. I colori li sceglie il giocatore fra le carte risorsa mostrate, una per ogni risorsa da aggiungere
                int n = c.Effects[0].Amount; res.RemoveAt(index); Players[player].Discard.Add(c.Id);
                Say(player, "resource", $"G{player + 1} sacrifica {c.Name}: {n} risorse nel pool, nei colori che sceglie.");
                Ask(player, "colors", c, Cards.Values.Where(x => x.Type == CardType.Resource).OrderBy(x => x.Guild != Def(Gm(player)).Guild).SelectMany(x => Enumerable.Repeat(x.Id, n)), n);
                return null;
            }
            var g = c.Makes().Value; res[index].Tapped = true; Players[player].Pool[g]++;
            Say(player, "resource", $"G{player + 1} tappa {c.Name}: 1 risorsa {Names.Guild(g)} nel pool fino a fine turno.");
            return null;
        }

        IEnumerable<Unit> Seers(int player, Unit t) => Units.Where(u => u.Owner == player && u.Placed && u != t && Sees(u, t.Pos));
        /// <summary>src: chi «vede» il bersaglio, cioè il Guildmaster per le carte e l'unità stessa per le sue abilità.</summary>
        bool ValidTarget(int player, CardDef c, Unit t, Unit src)
        {
            if (!t.Placed) return false;
            if (c.Target == "self") return t.Id == src.Id;
            if (c.Target == "own" && t.Owner != player) return false;
            if (c.Target == "enemy" && t.Owner == player) return false;
            var k = c.Keywords;
            if ((k.Contains("nonGm") && t.Id < 2) || (k.Contains("notEnemyGm") && t.Id == 1 - player)) return false;
            if (k.Contains("nearGm") ? !Board.Adjacent(t.Pos, Gm(player).Pos, 8) : k.Contains("seenByAlly") ? !Seers(player, t).Any()
                : !Sees(src, t.Pos)) return false; // F1-57: bersaglio in linea di vista; F1-58: ci si può bersagliare
            if (c.Is("reposition") && DestsFor(c, t.Id, player).Count == 0) return false;
            return true;
        }
        public List<int> TargetsFor(int player, CardDef c, Unit src = null) =>
            c.Target == "none" ? new List<int>() : Units.Where(t => ValidTarget(player, c, t, src ?? Gm(player))).Select(t => t.Id).ToList();
        /// <summary>Bersagli oltre il primo ancora sceglibili (lista vuota = non ce ne sono altri da scegliere).</summary>
        public List<int> MoreFor(int player, CardDef c, int targetId, List<int> chosen)
        {
            if (targetId < 0 || chosen.Count >= c.MoreMax) return new List<int>();
            var t = Units[targetId];
            return Units.Where(u => u.Placed && u.Id != targetId && !chosen.Contains(u.Id) &&
                (c.MoreKind == "seer" ? u.Owner == player && Sees(u, t.Pos) : (c.MoreKind == "any" || u.Owner == player) && Sees(Gm(player), u.Pos))).Select(u => u.Id).ToList();
        }
        public int MoreMin(CardDef c) => c.MoreKind == "seer" ? 1 : 0;

        public static readonly (int X, int Y)[] Dirs8 = { (0, 1), (1, 1), (1, 0), (1, -1), (0, -1), (-1, -1), (-1, 0), (-1, 1) };
        public static readonly string[] DirNames = { "nord", "nord-est", "est", "sud-est", "sud", "sud-ovest", "ovest", "nord-ovest" }; // nord = verso le righe alte
        /// <summary>Quante direzioni può scegliere la carta (0 = nessuna): il valore X è l'indice della direzione.</summary>
        public int Dirs(CardDef c) => c.Is("damageLine") ? 4 : c.Is("push") ? 8 : 0;
        public (int X, int Y) Dir(CardDef c, int x) => Dirs8[Dirs(c) == 4 ? x * 2 : x];
        IEnumerable<Cell> Ray(Cell from, (int X, int Y) d) { for (var k = new Cell(from.X + d.X, from.Y + d.Y); Board.InMap(k); k = new Cell(k.X + d.X, k.Y + d.Y)) yield return k; }
        List<Cell> SwapCells(int player, CardDef c)
        {
            int max = c.Effects.First(e => e.Kind == "swap").Amount; var gm = Gm(player);
            return Board.All().Where(k => Math.Max(Math.Abs(k.X - gm.Pos.X), Math.Abs(k.Y - gm.Pos.Y)) <= max && (UnitAt(k) != null || !Board.BlocksMove(k)) && Sees(gm, k)).ToList();
        }

        /// <summary>Caselle sceglibili: destinazioni di uno spostamento, il centro di un'area (in linea di vista di chi la lancia), la casella di evocazione…</summary>
        public List<Cell> DestsFor(CardDef c, int targetId, int player, Unit src = null)
        {
            src = src ?? Gm(player);
            if (c.Is("damageCross") || c.Is("damageSquare") || c.Is("healSquare")) return Board.All().Where(k => !Board.Opaque(k) && Sees(src, k)).ToList();
            if (c.Is("dash")) return Dirs8.SelectMany(d => Ray(src.Pos, d)).Where(k => CanStand(src, k)).ToList();
            if (c.Is("swap")) return SwapCells(player, c).Where(k => UnitAt(k) != null).ToList();
            if (c.Is("bounceCells")) return Units.Where(u => u.Placed && u.Owner != player && u.Id >= 2 && Sees(src, u.Pos)).Select(u => u.Pos).ToList();
            if (c.Is("reanimate")) return SummonCells(player);
            var e = c.Effects.FirstOrDefault(x => x.Kind == "reposition");
            if (c.Type == CardType.Ally) return SummonDests(player, c);
            return e == null || targetId < 0 || Rooted(Units[targetId]) ? new List<Cell>() : MovesFor(targetId, e.Amount).Keys.ToList();
        }
        /// <summary>Seconda casella, per le carte che ne chiedono due.</summary>
        public List<Cell> Dests2For(CardDef c, int player, Cell first) =>
            c.Is("swap") ? SwapCells(player, c).Where(k => !k.Equals(first)).ToList()
            : c.Is("bounceCells") ? Board.All().Where(k => Board.Adjacent(k, first, 8)).ToList() : new List<Cell>();
        public bool NeedsTarget(CardDef c) => c.Target != "none";
        static readonly string[] DestKinds = { "reposition", "damageCross", "damageSquare", "healSquare", "dash", "swap", "bounceCells", "reanimate" };
        public bool NeedsDest(CardDef c) => c.Type == CardType.Ally || c.Effects.Any(e => DestKinds.Contains(e.Kind));
        public bool NeedsDest2(CardDef c) => c.Is("swap") || c.Is("bounceCells");
        /// <summary>Croce (ipotesi H21): la casella scelta e le 4 adiacenti ortogonali.</summary>
        public static IEnumerable<Cell> Cross(Cell c) => new[] { c, new Cell(c.X + 1, c.Y), new Cell(c.X - 1, c.Y), new Cell(c.X, c.Y + 1), new Cell(c.X, c.Y - 1) };
        /// <summary>Small Square: il quadrato 3×3 attorno alla casella scelta (decisione del 28 nov 2026).</summary>
        public static IEnumerable<Cell> Square(Cell c) { for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++) yield return new Cell(c.X + dx, c.Y + dy); }

        // ---------- abilità: dei Guildmaster (N-07, una volta per turno) e degli alleati (ogni volta che si può pagarle) ----------
        public CardDef AbilityOf(int player) => Preset.C("gmAbilities") != "no" ? Def(Gm(player)).Ability : null;
        /// <summary>Abilità utilizzabili da un'unità: il Guildmaster ha la sua, gli alleati quelle scritte sulla carta.</summary>
        public List<CardDef> AbilitiesOf(Unit u) => u.Id >= 2 ? Def(u).Abilities : AbilityOf(u.Owner) != null ? new List<CardDef> { AbilityOf(u.Owner) } : new List<CardDef>();
        /// <summary>unitId: l'alleato che usa l'abilità numero «index»; -1 (o il Guildmaster) = l'abilità del Guildmaster.</summary>
        public string WhyNotAbility(int player, int unitId = -1, int index = 0)
        {
            if (player != Actor) return "Non è il tuo momento di agire.";
            if (Phase != Phase.Main && Phase != Phase.Response) return "Ora non si possono usare abilità.";
            if (unitId >= 2)
            {   // decisione del 28 nov 2026: le abilità degli alleati sono attivabili sempre, salvo ciò che è scritto nel costo
                var u = Units[unitId];
                if (u.Owner != player || !u.Placed) return "Puoi usare solo le abilità delle tue unità in campo.";
                if (index < 0 || index >= Def(u).Abilities.Count) return "Questa unità non ha quell'abilità.";
                var b = Def(u).Abilities[index];
                if (b.Tap && u.Tapped) return $"{Def(u).Name} è tappato: questa abilità chiede di tapparlo.";
                if (b.Tap && Weak(u)) return $"{Def(u).Name} è appena entrato: ha debolezza da evocazione e in questo turno non può essere tappato.";
                if (!CanPay(player, b)) return $"Risorse insufficienti: l'abilità costa {CardRules.AbilityCost(b, Preset)}.";
                if (NeedsTarget(b) && TargetsFor(player, b, u).Count == 0) return "Nessun bersaglio valido in linea di vista (F1-57).";
                if (!NeedsTarget(b) && NeedsDest(b) && DestsFor(b, -1, player, u).Count == 0) return "Nessuna casella valida.";
                return null;
            }
            var a = AbilityOf(player); var gm = Gm(player);
            if (a == null) return "Le abilità dei Guildmaster sono spente in questo preset, oppure questo Guildmaster non ne ha.";
            if (Preset.C("gmAbilities") == "turno" && (Phase != Phase.Main || player != Active)) return "In questo preset l'abilità si usa solo nel proprio turno, non in risposta.";
            if (gm.AbilityUsedTurn == Turn) return "Abilità già usata in questo turno (una volta per turno).";
            if (!CanPay(player, a)) return $"Risorse insufficienti: l'abilità costa {CardRules.Cost(a, Preset)}.";
            if (NeedsTarget(a) && TargetsFor(player, a).Count == 0 && !AnyBuildingTarget(player, a)) return "Nessun bersaglio valido in linea di vista (F1-57).";
            return null;
        }
        public string UseAbility(int player, int targetId = -1, Cell? dest = null, int unitId = -1, int index = 0, int x = 0)
        {
            var why = WhyNotAbility(player, unitId, index); if (why != null) return why;
            var src = unitId >= 2 ? Units[unitId] : null; var a = src != null ? Def(src).Abilities[index] : AbilityOf(player);
            why = CheckChoice(player, a, targetId, dest, null, null, x, src); if (why != null) return why;
            if (src == null) Gm(player).AbilityUsedTurn = Turn;
            Players[player].Played.Add(a.Id);
            Declare(player, a, targetId, dest, $"{Def(src ?? Gm(player)).Name} usa la sua abilità", null, null, x, false, src);
            return null;
        }

        /// <summary>Valore scelto con la carta: una direzione, la X di Consuming Visions, oppure la posizione negli scarti dell'unità da riportare in campo.</summary>
        string CheckX(int player, CardDef c, int x)
        {
            if (Dirs(c) > 0) return x >= 0 && x < Dirs(c) ? null : "Direzione non valida.";
            if (c.Is("drawX")) return x >= 0 && x < Health(Gm(player)) ? null : "X deve lasciare almeno 1 Salute al tuo Guildmaster.";
            if (!c.Is("reanimate")) return null;
            var d = Players[player].Discard;
            if (x < 0 || x >= d.Count || Def(d[x]).Type != CardType.Ally) return "Scegli un'unità dai tuoi scarti.";
            var lim = SummonLimit(player, Def(d[x])); return lim == null ? null : "Non puoi riportarla in campo: " + lim + ".";
        }

        string CheckChoice(int player, CardDef c, int targetId, Cell? dest, List<int> more = null, Cell? dest2 = null, int x = 0, Unit src = null)
        {
            if (NeedsTarget(c) && targetId <= -2) return BuildingOk(player, c, targetId) ? null : "Edificio non valido: servono la variante «Edifici», una carta che infligge solo danni e, se dice «nemica», un edificio avversario.";
            if (NeedsTarget(c) && !TargetsFor(player, c, src).Contains(targetId)) return "Bersaglio non valido.";
            if (NeedsDest(c) && (dest == null || !DestsFor(c, targetId, player, src).Contains(dest.Value))) return "Casella non valida.";
            if (NeedsDest2(c) && (dest2 == null || !Dests2For(c, player, dest.Value).Contains(dest2.Value))) return "Seconda casella non valida.";
            more = more ?? new List<int>();
            if (more.Count < MoreMin(c)) return "Scegli anche la tua unità che vede il bersaglio.";
            if (more.Count > c.MoreMax) return c.MoreMax == 0 ? "Questa carta ha un solo bersaglio." : $"Puoi scegliere al massimo {c.MoreMax} altri bersagli.";
            for (int i = 0; i < more.Count; i++) if (!MoreFor(player, c, targetId, more.Take(i).ToList()).Contains(more[i])) return "Bersaglio aggiuntivo non valido.";
            return CheckX(player, c, x);
        }
        void Declare(int player, CardDef c, int targetId, Cell? dest, string what, List<int> more = null, Cell? dest2 = null, int x = 0, bool flash = false, Unit src = null)
        {
            Pay(player, c, flash);
            var item = new StackItem { Kind = "card", Controller = player, CardId = c.Id, TargetId = NeedsTarget(c) && targetId >= 0 ? targetId : -1,
                UnitId = src?.Id ?? -1, X = x, Flashback = flash, More = more ?? new List<int>() };
            if (NeedsTarget(c) && targetId <= -2) { item.BuildingOwner = (-2 - targetId) / 100; item.BuildingIndex = (-2 - targetId) % 100; what += $" sull'edificio {Def(Players[item.BuildingOwner].Resources[item.BuildingIndex].CardId).Name} di G{item.BuildingOwner + 1}"; }
            if (item.TargetId >= 0) item.TargetPos = Units[targetId].Pos;
            if (NeedsDest(c)) { item.Dest = dest.Value; item.HasDest = true; }
            if (NeedsDest2(c)) { item.Dest2 = dest2.Value; item.HasDest2 = true; }
            // costi oltre le risorse: il tap dell'unità, i danni al proprio Guildmaster
            if (src != null && c.Tap) src.Tapped = true;
            if (c.Is("drawX") && x > 0) { Gm(player).Damage += x; what += $", infliggendo {x} danni al proprio Guildmaster"; }
            if (c.Is("reanimate")) { item.Pick = Players[player].Discard[x]; what += $" per riportare in campo {Def(item.Pick).Name}"; }
            if (c.Is("counter")) { item.X = CounterTarget(player); item.Pick = Stack[item.X].CardId; what += $" contro {Def(item.Pick).Name}"; }
            if (Dirs(c) > 0) what += $" verso {DirNames[Dirs(c) == 4 ? x * 2 : x]}";
            if (!c.IsAbility && (c.Type == CardType.Action || c.Type == CardType.Instant)) Players[player].ActionsThisTurn++;
            Stack.Add(item);
            Say(player, "play", what + (item.TargetId >= 0 ? $" su {Def(Units[targetId]).Name}" : "") + (item.More.Count > 0 ? " e " + string.Join(", ", item.More.Select(i => Def(Units[i]).Name)) : "")
                + (item.HasDest ? $" verso {item.Dest}" : "") + (item.HasDest2 ? $" e {item.Dest2}" : "") + $" (costo {(flash ? c.Flashback + " risorse della gilda " + Names.Guild(c.Guild) : c.IsAbility && src != null ? CardRules.AbilityCost(c, Preset) : CardRules.Cost(c, Preset))}).");
            Phase = Phase.Response; Priority = 1 - player;
        }

        public string WhyNotPlay(int player, int handIndex) => player != Actor ? "Non è il tuo momento di agire." : WhyNotCard(player, Def(Players[player].Hand[handIndex]), false);
        /// <summary>Flashback: una carta dei propri scarti che si può rigiocare pagando il costo alternativo; poi esce dal gioco.</summary>
        public string WhyNotFlashback(int player, int discardIndex)
        {
            var d = Players[player].Discard;
            return discardIndex < 0 || discardIndex >= d.Count || Def(d[discardIndex]).Flashback == 0 ? "Questa carta non si può rigiocare dagli scarti." : WhyNotCard(player, Def(d[discardIndex]), true);
        }
        /// <summary>La cima della pila, se è un'azione o un'unità avversaria che si può neutralizzare; altrimenti -1.</summary>
        int CounterTarget(int player)
        {
            var top = Stack.LastOrDefault();
            return top != null && top.Kind == "card" && top.Controller != player && !Def(top.CardId).IsAbility && Def(top.CardId).Type != CardType.Item ? Stack.Count - 1 : -1;
        }
        string WhyNotCard(int player, CardDef c, bool flash)
        {
            if (player != Actor) return "Non è il tuo momento di agire.";
            if (Phase == Phase.Response && c.Type != CardType.Instant) return "In risposta si possono giocare solo le azioni istantanee (F1-12).";
            if (Phase != Phase.Main && Phase != Phase.Response) return "Ora non si possono giocare carte.";
            if (c.Type == CardType.Resource)
                return Players[player].ResourcesPlayedThisTurn >= Preset.N("resourcesPerTurn") ? "Hai già giocato le carte risorsa consentite in questo turno (H1)." : null;
            if (!CanPay(player, c, flash)) return flash ? $"Risorse insufficienti: il Flashback costa {c.Flashback} risorse della gilda {Names.Guild(c.Guild)}." : $"Risorse insufficienti: costa {CardRules.Cost(c, Preset)}.";
            if (c.Type == CardType.Ally)
            {
                var lim = SummonLimit(player, c); if (lim != null) return "Non puoi evocare: " + lim + ".";
                if (SummonDests(player, c).Count == 0) return "Nessuna casella libera in cui evocare (F1-29).";
            }
            if (c.Type == CardType.Item && c.Keywords.Contains("unique") && Gm(player).Items.Contains(c.Id)) return $"{c.Name} è Unique e ne hai già uno in gioco.";
            if (c.Keywords.Contains("first") && Players[player].ActionsThisTurn > 0) return $"{c.Name} si gioca solo come prima azione del turno: ne hai già giocata una.";
            if (c.Is("counter") && CounterTarget(player) < 0) return "Non c'è un'azione o un'unità avversaria in cima alla pila da neutralizzare.";
            if (c.Is("reanimate") && !Players[player].Discard.Any(id => Def(id).Type == CardType.Ally)) return "Non hai unità negli scarti.";
            if (NeedsTarget(c) && TargetsFor(player, c).Count == 0 && !AnyBuildingTarget(player, c)) return "Nessun bersaglio valido in linea di vista (F1-57).";
            if (!NeedsTarget(c) && c.Type != CardType.Ally && NeedsDest(c) && DestsFor(c, -1, player).Count == 0) return "Nessuna casella valida.";
            return null;
        }

        /// <summary>role: pezzo degli scacchi scelto per l'alleato (variante «scelta»). drop: indici degli effetti da togliere dalla pedina sostituita (variante «sostituisce»).
        /// more: bersagli oltre il primo. dest2: seconda casella. x: direzione, X o posizione negli scarti (vedi CheckX). flashback: handIndex è la posizione negli scarti.</summary>
        public string Play(int player, int handIndex, int targetId = -1, Cell? dest = null, string role = null, List<int> drop = null, List<int> more = null, Cell? dest2 = null, int x = 0, bool flashback = false)
        {
            var why = flashback ? WhyNotFlashback(player, handIndex) : WhyNotPlay(player, handIndex); if (why != null) return why;
            var p = Players[player]; var zone = flashback ? p.Discard : p.Hand; var c = Def(zone[handIndex]);
            if (c.Type != CardType.Resource) { why = CheckChoice(player, c, targetId, dest, more, dest2, x); if (why != null) return why; }
            if (c.Type == CardType.Ally && Preset.C("moveStyle") == "scelta" && !AvailableRoles(player, c).Contains(role))
                return "Scegli il pezzo degli scacchi con cui entra, fra quelli disponibili: " + string.Join(", ", AvailableRoles(player, c).Select(Names.Role)) + ".";
            zone.RemoveAt(handIndex); p.Played.Add(c.Id);
            if (c.Type == CardType.Resource)
            {   // H1/H2: la risorsa entra in gioco senza passare dalla pila e produce dal prossimo inizio turno
                bool tapped = Preset.C("resourceEnters") == "tappata";
                p.Resources.Add(new Permanent { CardId = c.Id, Tapped = tapped }); p.ResourcesPlayedThisTurn++;
                Say(player, "resource", $"G{player + 1} gioca {c.Name}" + (tapped ? " (entra tappata: utilizzabile dal suo prossimo turno)." : " (entra pronta).")); return null;
            }
            Declare(player, c, targetId, dest, $"G{player + 1} gioca {c.Name}" + (flashback ? " dagli scarti (Flashback)" : ""), more, dest2, x, flashback);
            Stack[Stack.Count - 1].Role = role; Stack[Stack.Count - 1].Drop = drop;
            return null;
        }

        // ---------- risposte e pila ----------
        /// <summary>H8: chi ha la priorità risponde o passa; quando passa si risolve la cima della pila.</summary>
        public string Pass(int player)
        {
            if (Phase != Phase.Response || player != Priority) return "Non hai la priorità.";
            Say(player, "pass", $"G{player + 1} passa.");
            var item = Stack[Stack.Count - 1]; Stack.RemoveAt(Stack.Count - 1);
            if (item.Kind == "end") return FinishTurn(item.Controller);
            if (item.Kind != "card") ResolveMove(item); else ResolveCard(item);
            return AfterResolve();
        }
        string AfterResolve()
        {
            if (Phase == Phase.Choice) return null; // la risoluzione riprende quando il giocatore ha scelto
            CheckDeaths(); if (Phase == Phase.Over) return null;
            if (Stack.Count > 0) { Phase = Phase.Response; Priority = 1 - Stack[Stack.Count - 1].Controller; } else Phase = Phase.Main;
            return null;
        }

        // ---------- scelte di carte a metà di una risoluzione ----------
        public Choice Pending;
        void Ask(int player, string kind, CardDef c, IEnumerable<string> cards, int count)
        {
            if (count <= 0 || Phase == Phase.Over) return;
            Pending = new Choice { Player = player, Kind = kind, Card = c.Id, Cards = cards.ToList(), Count = count }; Phase = Phase.Choice;
        }
        /// <summary>indexes: posizioni scelte in Pending.Cards. bottom: per «tuck», la carta va in fondo al mazzo invece che in cima.</summary>
        public string Choose(int player, List<int> indexes, bool bottom = false)
        {
            if (Phase != Phase.Choice || player != Pending.Player) return "Non devi scegliere ora.";
            if (Pending.Cells.Count > 0) return "Devi scegliere una casella sulla board.";
            var ch = Pending; var idx = indexes.Distinct().ToList();
            if (idx.Count != ch.Count || idx.Any(i => i < 0 || i >= ch.Cards.Count)) return ch.Count == 1 ? "Scegli una carta." : $"Scegli {ch.Count} carte.";
            var p = Players[player]; var picked = idx.Select(i => ch.Cards[i]).ToList(); string name = Def(ch.Card).Name;
            switch (ch.Kind)
            {
                case "discard":
                    foreach (var id in picked) { p.Hand.Remove(id); p.Discard.Add(id); }
                    Say(player, "discard", $"{name}: G{player + 1} scarta {string.Join(", ", picked.Select(id => Def(id).Name))}."); break;
                case "pick":
                    Players[1 - player].Hand.Remove(picked[0]); Players[1 - player].Discard.Add(picked[0]);
                    Say(player, "discard", $"{name}: G{player + 1} guarda la mano di G{2 - player} e gli fa scartare {Def(picked[0]).Name}."); break;
                case "tuck":
                    p.Hand.Remove(picked[0]); if (bottom) p.Deck.Add(picked[0]); else p.Deck.Insert(0, picked[0]);
                    Say(player, "resolve", $"{name}: G{player + 1} mette una carta della mano {(bottom ? "in fondo al" : "in cima al")} mazzo."); break;
                case "colors":
                    foreach (var id in picked) p.Pool[Def(id).Guild]++;
                    Say(player, "resource", $"{name}: G{player + 1} aggiunge al pool {string.Join(", ", picked.GroupBy(id => Def(id).Guild).Select(x => $"{x.Count()} {Names.Guild(x.Key)}"))}."); break;
                case "peek":
                    p.Deck.RemoveRange(0, ch.Cards.Count); p.Hand.Add(picked[0]); p.Deck.AddRange(ch.Cards.Where((id, i) => i != idx[0]));
                    Say(player, "resolve", $"{name}: G{player + 1} guarda {ch.Cards.Count} carte, ne prende una e mette le altre in fondo al mazzo."); break;
            }
            Pending = null; Phase = Phase.Main;
            return AfterResolve();
        }

        /// <summary>Scelta di una casella fra quelle offerte (decisione del 28 nov 2026: sceglie il giocatore). Con una sola opzione non si chiede.
        /// La prima opzione è quella che prende il giocatore automatico.</summary>
        void AskCell(int player, string kind, Unit u, CardDef c, List<Cell> cells, int amount = 0)
        {
            if (cells.Count == 0) return;
            var ch = new Choice { Player = player, Kind = kind, Card = c.Id, Unit = u.Id, Amount = amount, Cells = cells };
            // shortcut: una scelta alla volta; se ce n'è già una in corso questa prende la prima opzione (oggi nessuna carta ne apre due)
            if (cells.Count == 1 || Pending != null || Phase == Phase.Over) { ApplyCell(ch, cells[0]); return; }
            Pending = ch; Phase = Phase.Choice;
        }
        public string ChooseCell(int player, Cell c)
        {
            if (Phase != Phase.Choice || player != Pending.Player || Pending.Cells.Count == 0) return "Non devi scegliere una casella ora.";
            if (!Pending.Cells.Contains(c)) return "Casella non valida: scegli una di quelle evidenziate.";
            var ch = Pending; Pending = null; Phase = Phase.Main;
            ApplyCell(ch, c);
            return AfterResolve();
        }
        void ApplyCell(Choice ch, Cell c)
        {
            var u = Units[ch.Unit]; var x = UnitAt(c); string n = Def(u).Name;
            switch (ch.Kind)
            {
                case "prey": if (x != null) { Say(ch.Player, "resolve", $"{n} piomba accanto a {Def(x).Name}, che è distrutto.", true); Leave(x, "discard"); } break;
                case "heal": if (x != null) { x.Damage = Math.Max(0, x.Damage - ch.Amount); Say(ch.Player, "trigger", $"{n}: cura {ch.Amount} a {Def(x).Name} (Salute {Health(x)}/{MaxHealth(x)}).", true); } break;
                case "token": if (x == null) Enter(ch.Player, Def(ch.Card), c, null); break;
            }
        }

        public bool HasAnyResponse(int player) =>
            Phase == Phase.Response && player == Priority &&
            (Enumerable.Range(0, Players[player].Hand.Count).Any(i => WhyNotPlay(player, i) == null) || WhyNotAbility(player) == null || Units.Any(u => u.Owner == player && WhyNotMove(player, u.Id) == null)
            || Units.Any(u => u.Owner == player && u.Id >= 2 && u.Placed && Enumerable.Range(0, Def(u).Abilities.Count).Any(i => WhyNotAbility(player, u.Id, i) == null))
            || Players[player].Resources.Any(r => !r.Tapped && Def(r.CardId).OnTable)); // un Onyx lotus pronto: le sue risorse non si contano finché non lo sacrifichi

        /// <summary>«Prefer» di chi rinuncia all'attacco (Thieflings Lead).</summary>
        public const int NoAttack = -999;

        void ResolveMove(StackItem it)
        {   // F2-03: combattimento automatico dopo il movimento. F1-27: un attacco per unità.
            var a = Units[it.UnitId];
            if (!a.Placed) { Say(a.Owner, "combat", $"{Def(a).Name} non è più in gioco: nessun combattimento.", true); return; }
            if (a.HasAttacked) { Say(a.Owner, "combat", $"{Def(a).Name} ha già attaccato in questo turno (F1-27): nessun combattimento.", true); return; }
            bool annul = Preset.C("recheck") == "RIC-ANNULLA";
            if (annul && !a.Pos.Equals(Was(it, a)))
            {
                Say(a.Owner, "combat", $"{Def(a).Name} è stato spostato dopo il suo movimento: colpisce il vuoto, nessun combattimento (RIC-ANNULLA).", true);
                return;
            }
            if (Has(a, "frozen")) { Say(a.Owner, "combat", $"{Def(a).Name} è bloccato da Frost: non attacca.", true); return; }
            if (it.Prefer == NoAttack && it.Kind == "move" && Has(a, "thief") && !a.Pos.Equals(it.From) && Board.Adjacent(a.Pos, Gm(1 - a.Owner).Pos, 8))
            {   // decisione del 28 nov 2026: al posto di «exhaust», l'unità rinuncia all'attacco
                var gl = Def(Gm(1 - a.Owner)).Guild; a.HasAttacked = true; Players[a.Owner].Pool[gl]++;
                Say(a.Owner, "resource", $"{Def(a).Name} entra accanto al Guildmaster avversario e rinuncia all'attacco: G{a.Owner + 1} aggiunge 1 risorsa {Names.Guild(gl)}.");
                return;
            }
            if (it.Assault) { Assault(it, a); return; }
            var targets = new List<Unit>();
            foreach (var d in Units.Where(d => d.Owner != a.Owner && d.Placed && CanAttack(a, d)))
            {
                if (annul && !d.Pos.Equals(Was(it, d)))
                    Say(d.Owner, "combat", $"{Def(d).Name} ha cambiato casella in risposta: evita il combattimento (RIC-ANNULLA).", true);
                else targets.Add(d);
            }
            // bersagli validi: unità nemiche, Torre, mostri. Chi attacca può sceglierne uno; senza scelta: unità, poi Torre, poi mostro.
            Cell? tw = CanHitTower(a) ? Board.Tower(1 - a.Owner) : null;
            var mons = LiveMonsters(a.Owner).Where(c => InRange(a, c)).ToList();
            bool pickTower = tw != null && it.Prefer == CellTarget(tw.Value);
            Cell? pickMon = mons.Where(c => CellTarget(c) == it.Prefer).Select(c => (Cell?)c).FirstOrDefault();
            if ((pickTower || pickMon != null) && targets.Count + (tw != null ? 1 : 0) + mons.Count > 1)
                Say(a.Owner, "combat", $"Più bersagli validi: {Def(a).Name} attacca {(pickTower ? "la Torre" : "il mostro in " + pickMon)} (bersaglio scelto).", true);
            if (pickTower || (targets.Count == 0 && tw != null && pickMon == null))
            {
                int e = 1 - a.Owner, hit = AttackAt(a, Board.Tower(e).Value); a.HasAttacked = true; TowerDamage[e] += hit;
                Say(a.Owner, "combat", $"Combattimento automatico: {Def(a).Name} infligge {hit} alla Torre di G{e + 1} (punti vita {Math.Max(0, TowerHp(e))}/{Preset.N("towerHpMax")}).", true);
                if (TowerHp(e) <= 0) Say(a.Owner, "tower", $"La Torre di G{e + 1} è a 0: non è più attiva, le sue caselle non hanno più effetto.", true);
                if (TowerHp(e) <= 0 && Preset.C("towerWin") == "si") Win(a.Owner, $"la Torre di G{e + 1} è stata distrutta (F4b-15)");
                return;
            }
            if (pickMon != null || (targets.Count == 0 && mons.Count > 0)) { HitMonster(a, pickMon ?? mons[0]); return; }
            if (targets.Count == 0)
            {
                Say(a.Owner, "combat", $"Nessun combattimento: nessun nemico {(Def(a).Range == "ranged" ? "in linea di vista" : "a contatto")} di {Def(a).Name}.", true);
                return;
            }
            // con più nemici a portata: il bersaglio scelto da chi attacca; senza scelta, il primo in ordine (il Guildmaster per primo)
            var t = targets.FirstOrDefault(x => x.Id == it.Prefer) ?? targets[0]; a.HasAttacked = true;
            if (targets.Count > 1) Say(a.Owner, "combat", $"Più nemici a portata: {Def(a).Name} attacca {Def(t).Name} ({(t.Id == it.Prefer ? "bersaglio scelto" : "scelta automatica")}).", true);
            if (!Opening(a, t)) return;
            bool back = StrikesBack(t, a), aUp = Health(a) > 0, tUp = Health(t) > 0; // lo scambio è simultaneo; chi è caduto per Perilous non colpisce
            if (aUp)
            {
                int dmg = Hurt(a, t, AttackAt(a, t.Pos)); var hit = struck;
                Say(a.Owner, "combat", $"Combattimento automatico: {Def(a).Name} ({Def(a).Range}) infligge {dmg} a {Def(hit).Name} (Salute {Health(hit)}/{MaxHealth(hit)}).", true);
                Banish(a, hit, dmg);
            }
            if (!tUp) return;
            if (back)
            {
                int dmg = Hurt(t, a, AttackAt(t, a.Pos)); var hit = struck;
                Say(t.Owner, "combat", $"{Def(t).Name} restituisce {dmg} a {Def(hit).Name} (Salute {Health(hit)}/{MaxHealth(hit)}).", true);
                Banish(t, hit, dmg);
            }
            else Say(t.Owner, "combat", $"{Def(t).Name} non restituisce danni ({(Def(t).Range == "ranged" ? "difensore a distanza, F1-33" : "non adiacente, H6")}).", true);
        }

        /// <summary>Inizio di un attacco contro un'unità: inneschi «attacca», Stealth, Perilous. false = l'attacco non fa danni.</summary>
        bool Opening(Unit a, Unit t)
        {
            foreach (var e in Def(a).Attacks) Trigger(a, e, t);
            if (Has(a, "mugger") && t.Id < 2) DiscardRandom(t.Owner, Def(a).Name);
            if (t.Stealth)
            {
                t.Stealth = false;
                Say(t.Owner, "combat", $"{Def(t).Name} ha Stealth: l'attacco di {Def(a).Name} toglie il segnalino e non fa danni.", true);
                return false;
            }
            // Perilous X: danni prima dello scambio, da chi attacca e da chi difende a contatto
            int pa = Def(a).Perilous, pt = Adj(t, a.Pos) ? Def(t).Perilous : 0;
            if (pa > 0) { int n = Hurt(a, t, pa); Say(a.Owner, "combat", $"Perilous: {Def(a).Name} infligge {n} a {Def(struck).Name} prima dello scambio (Salute {Health(struck)}/{MaxHealth(struck)}).", true); }
            if (pt > 0) { int n = Hurt(t, a, pt); Say(t.Owner, "combat", $"Perilous: {Def(t).Name} infligge {n} a {Def(struck).Name} prima dello scambio (Salute {Health(struck)}/{MaxHealth(struck)}).", true); }
            return true;
        }

        /// <summary>Senet: i danni in mischia rimuovono dal gioco l'unità non Guildmaster colpita.</summary>
        void Banish(Unit a, Unit hit, int dmg)
        {
            if (dmg <= 0 || !Has(a, "exiler") || hit.Id < 2 || !hit.Placed || !Board.Adjacent(a.Pos, hit.Pos, 8)) return;
            Say(a.Owner, "combat", $"{Def(hit).Name} è rimosso dal gioco da {Def(a).Name}.", true); Leave(hit, "exile");
        }

        /// <summary>N-03/N-04: gli scambi si ripetono finché una delle due unità muore; il difensore a distanza infligge 1 a scambio.</summary>
        void Assault(StackItem it, Unit a)
        {
            var t = Units[it.Prefer];
            if (!t.Placed || !t.Pos.Equals(Was(it, t)) || !Board.Adjacent(a.Pos, t.Pos, 8))
            { Say(a.Owner, "combat", $"Assalto annullato: {Def(t).Name} non è più nella casella dichiarata.", true); return; }
            a.HasAttacked = true; var cell = t.Pos;
            if (!Opening(a, t)) return;
            for (int round = 1; round <= 200 && Health(a) > 0 && Health(t) > 0 && t.Placed && a.Placed; round++)
            {
                int da = Hurt(a, t, AttackAt(a, t.Pos)); var hitT = struck;
                int dt = Hurt(t, a, Def(t).Range == "ranged" && !Dual(t) ? 1 : AttackAt(t, a.Pos)); var hitA = struck;
                if (da == 0 && dt == 0) { Say(a.Owner, "combat", "Assalto interrotto: nessuna delle due unità può fare danno (caso non definito: D19).", true); break; }
                Say(a.Owner, "combat", $"Assalto, scambio {round}: {Def(a).Name} infligge {da} a {Def(hitT).Name} (Salute {Health(hitT)}/{MaxHealth(hitT)}); {Def(t).Name} infligge {dt} a {Def(hitA).Name} (Salute {Health(hitA)}/{MaxHealth(hitA)}).", true);
                Banish(a, hitT, da); Banish(t, hitA, dt);
            }
            bool won = (Health(t) <= 0 || !t.Placed) && Health(a) > 0 && a.Placed;
            CheckDeaths();
            if (Phase == Phase.Over || !won || !a.Placed) return;
            a.Pos = cell; Say(a.Owner, "combat", $"{Def(a).Name} vince l'Assalto e occupa {cell}.", true);
            TowerEffect(a, "Enter");
        }

        void ResolveCard(StackItem it)
        {
            var c = Def(it.CardId); var p = Players[it.Controller];
            var me = it.UnitId >= 0 ? Units[it.UnitId] : Gm(it.Controller); // la fonte: il Guildmaster, oppure l'unità che usa l'abilità
            if (c.Type == CardType.Ally) { Summon(it, c); return; }
            var t = it.TargetId >= 0 ? Units[it.TargetId] : null;
            string fail = null;
            if (c.IsAbility && !me.Placed) fail = $"{Def(me).Name} non è più in gioco";
            else if (t != null)
            {   // ricontrollo del bersaglio alla risoluzione
                bool seen = c.Target == "self" || c.Keywords.Contains("nearGm") || (c.Keywords.Contains("seenByAlly") ? it.More.Any(i => Units[i].Placed && Sees(Units[i], t.Pos)) : Sees(me, t.Pos));
                fail = !t.Placed ? "il bersaglio non è più in gioco" : !t.Pos.Equals(it.TargetPos) ? "il bersaglio ha cambiato casella ed evita l'effetto (F3-11)"
                    : !seen ? "il bersaglio non è più in linea di vista (F1-57)" : null;
            }
            if (c.Type == CardType.Item && fail == null)
            {   // l'Onyx lotus resta sul tavolo, pronto, fra le carte risorsa
                if (c.OnTable) { p.Resources.Add(new Permanent { CardId = c.Id }); Say(it.Controller, "resolve", $"{c.Name} resta sul tavolo di G{it.Controller + 1}, pronto."); return; }
                // senza bersaglio va al Guildmaster; con un bersaglio va a quell'unità e la segue finché resta in gioco
                var holder = t ?? me; holder.Items.Add(c.Id);
                foreach (var e in c.Effects.Where(e => e.Kind != "produce")) holder.Mods.Add(new Modifier { Stat = e.Stat, Amount = e.Amount, ExpiresTurn = -1, Source = c.Id }); // un anello non modifica l'unità: produce una risorsa
                Say(it.Controller, "resolve", $"{c.Name} è assegnato a {Def(holder).Name}."); return;
            }
            if (!c.IsAbility) (it.Flashback ? p.Exile : p.Discard).Add(c.Id);
            if (it.Flashback) Say(it.Controller, "resolve", $"{c.Name} esce dal gioco dopo il Flashback.", true);
            if (it.BuildingOwner >= 0) { HitBuilding(it, c, me); return; }
            if (fail != null) { Say(it.Controller, "resolve", $"{c.Name} non ha effetto: {fail}.", true); return; }
            // chi infligge i danni conta per Venomous e Reposition: l'unità per le abilità, il Guildmaster per le azioni «Champion», nessuno per le altre carte
            var src = c.IsAbility || c.Keywords.Contains("champion") ? me : null;
            foreach (var e in c.Effects) Apply(it, c, e, me, t, src);
        }

        void Apply(StackItem it, CardDef c, EffectDef e, Unit me, Unit t, Unit src)
        {
            int pl = it.Controller; var p = Players[pl];
            string Hp(Unit u) => $"{Def(u).Name} (Salute {Health(u)}/{MaxHealth(u)})";
            void NoEffect(string why) => Say(pl, "resolve", $"{c.Name} non ha effetto: {why}.", true);
            switch (e.Kind)
            {
                case "damage": { int n = Hurt(src, t, e.Amount); Say(pl, "resolve", $"{c.Name}: {n} danni a {Hp(struck)}."); break; }
                case "healOwn": me.Damage = Math.Max(0, me.Damage - e.Amount); Say(pl, "resolve", $"{c.Name}: cura {e.Amount} a {Hp(me)}."); break;
                case "heal": t.Damage = Math.Max(0, t.Damage - e.Amount); Say(pl, "resolve", $"{c.Name}: cura {e.Amount} a {Hp(t)}."); break;
                case "damageCross":
                case "damageSquare":
                {
                    if (!Sees(me, it.Dest)) { NoEffect($"{it.Dest} non è più in linea di vista"); break; }
                    bool cross = e.Kind == "damageCross";
                    var hit = (cross ? Cross(it.Dest) : Square(it.Dest)).Select(UnitAt).Where(u => u != null).ToList();
                    foreach (var u in hit)
                    {
                        int n = Hurt(cross ? me : src, u, e.Amount);
                        // «non si stappa nel suo prossimo turno»: dura fino alla fine di quel turno
                        if (n > 0 && e.Stat == "stun") struck.Mods.Add(new Modifier { Stat = "stun", Amount = 1, ExpiresTurn = Active == struck.Owner ? Turn + 2 : Turn + 1, Source = c.Id });
                    }
                    Say(pl, "resolve", $"{c.Name}: {(cross ? "Croce" : "quadrato 3×3")} su {it.Dest}, {e.Amount} danni a " + (hit.Count == 0 ? "nessuna unità" : string.Join(", ", hit.Select(Hp))) + "."); break;
                }
                case "healSquare":
                {
                    if (!Sees(me, it.Dest)) { NoEffect($"{it.Dest} non è più in linea di vista"); break; }
                    var mine = Square(it.Dest).Select(UnitAt).Where(u => u != null && u.Owner == pl).ToList();
                    foreach (var u in mine) { u.Damage = Math.Max(0, u.Damage - e.Amount); Unexhaust(u); }
                    Say(pl, "resolve", $"{c.Name}: quadrato 3×3 su {it.Dest}, cura {e.Amount} e stappa " + (mine.Count == 0 ? "nessuna unità" : string.Join(", ", mine.Select(Hp))) + "."); break;
                }
                case "root":
                case "mod":
                case "modMore":
                    foreach (var u in e.Kind == "modMore" ? it.More.Select(i => Units[i]).Where(u => u.Placed).ToList() : new List<Unit> { t })
                    {
                        int exp = e.Kind == "root" || e.Duration == "targetNextTurn" ? (Active == u.Owner ? Turn : Turn + 1) : e.Duration == "turn" ? Turn : e.Duration == "nextTurn" ? Turn + 1 : -1;
                        u.Mods.Add(new Modifier { Stat = e.Kind == "root" ? "root" : e.Stat, Amount = e.Amount, ExpiresTurn = exp, Source = c.Id });
                        if (e.Stat == "swift" && u.SummonTurn == Turn && u.Tapped && !u.MovedThisTurn) u.Tapped = false; // Swift dato dopo l'ingresso: può agire subito
                        string until = exp < 0 ? "finché resta in gioco" : $"fino alla fine del turno {exp}";
                        Say(pl, "resolve", e.Kind == "root" ? $"{c.Name}: {Def(u).Name} non può muoversi fino alla fine del turno {exp}."
                            : e.Stat == "attack" || e.Stat == "health" || e.Stat == "move" ? $"{c.Name}: {Def(u).Name} {e.Amount:+#;-#} {e.Stat} {until}."
                            : e.Stat == "frozen" ? $"{c.Name}: {Def(u).Name} non può attaccare né muoversi {until}."
                            : $"{c.Name}: {Def(u).Name} ottiene {e.Stat}{(e.Stat == "armor" ? " " + e.Amount : "")} {until}.");
                    }
                    break;
                case "reposition":
                    if (!DestsFor(c, t.Id, pl).Contains(it.Dest)) { NoEffect($"{it.Dest} non è più raggiungibile"); break; }
                    Say(pl, "resolve", $"{c.Name}: {Def(t).Name} è spostato da {t.Pos} a {it.Dest}."); t.Pos = it.Dest; TowerEffect(t, "Enter"); break;
                case "double":
                    t.Mods.Add(new Modifier { Stat = "attack", Amount = Attack(t), ExpiresTurn = Turn, Source = c.Id });
                    Say(pl, "resolve", $"{c.Name}: l'Attacco di {Def(t).Name} raddoppia fino a fine turno (ora {Attack(t)})."); break;
                case "unexhaust":
                {
                    var u = e.Stat == "gm" ? Gm(pl) : t; Unexhaust(u);
                    Say(pl, "resolve", $"{c.Name}: {Def(u).Name} si stappa e può muovere e attaccare di nuovo."); break;
                }
                case "destroy": Say(pl, "resolve", $"{c.Name}: {Def(t).Name} è distrutto."); Leave(t, "discard"); break;
                case "bounce": Say(pl, "resolve", $"{c.Name}: {Def(t).Name} torna in mano a G{t.Owner + 1}."); Leave(t, "hand"); break;
                case "bounceAround":
                    foreach (var u in Units.Where(u => u.Placed && u.Id >= 2 && (u == me || Board.Adjacent(u.Pos, me.Pos, 8))).ToList())
                    { Say(pl, "resolve", $"{c.Name}: {Def(u).Name} torna in mano a G{u.Owner + 1}."); Leave(u, "hand"); }
                    break;
                case "bounceCells":
                    foreach (var u in new[] { it.Dest, it.Dest2 }.Select(UnitAt).Where(u => u != null && u.Owner != pl && u.Id >= 2).ToList())
                    { Say(pl, "resolve", $"{c.Name}: {Def(u).Name} torna in mano a G{u.Owner + 1}."); Leave(u, "hand"); }
                    break;
                case "draw": for (int i = 0; i < e.Amount && Phase != Phase.Over; i++) Draw(pl, false); break;
                case "drawX": for (int i = 0; i < it.X + e.Amount && Phase != Phase.Over; i++) Draw(pl, false); break;
                case "discard": Ask(pl, "discard", c, p.Hand, Math.Min(e.Amount, p.Hand.Count)); break;
                case "tuck": Ask(pl, "tuck", c, p.Hand, Math.Min(1, p.Hand.Count)); break;
                case "peek": Ask(pl, "peek", c, p.Deck.Take(e.Amount), Math.Min(1, p.Deck.Count)); break;
                case "pickDiscard":
                    if (Players[1 - pl].Hand.Count == 0) NoEffect($"G{2 - pl} non ha carte in mano"); else Ask(pl, "pick", c, Players[1 - pl].Hand, 1);
                    break;
                case "resourceNext": p.NextResources += e.Amount; Say(pl, "resolve", $"{c.Name}: G{pl + 1} aggiungerà {e.Amount} risorse all'inizio del suo prossimo turno."); break;
                case "addResource": p.Pool[c.Guild] += e.Amount; Say(pl, "resolve", $"{c.Name}: G{pl + 1} aggiunge {e.Amount} risorsa {Names.Guild(c.Guild)} al pool."); break;
                case "doublePool":
                    foreach (var g in p.Pool.Keys.ToList()) p.Pool[g] *= 2;
                    Say(pl, "resolve", $"{c.Name}: le risorse non spese di G{pl + 1} raddoppiano (ora {p.Pool.Values.Sum()} nel pool)."); break;
                case "extraTurn":
                    foreach (var g in p.Pool.Keys.ToList()) while (p.Pool[g] > 0 && AvailableTotal(pl) > e.Amount) p.Pool[g]--;
                    foreach (var r in p.Resources) if (!r.Tapped && Def(r.CardId).Makes() != null && AvailableTotal(pl) > e.Amount) r.Tapped = true;
                    foreach (var id in Gm(pl).Items.Where(id => Def(id).Makes() != null).Except(p.TappedItems).ToList()) if (AvailableTotal(pl) > e.Amount) p.TappedItems.Add(id);
                    p.ExtraTurns++; Say(pl, "resolve", $"{c.Name}: a G{pl + 1} restano {AvailableTotal(pl)} risorse; dopo questo turno ne gioca un altro."); break;
                case "damageLine":
                {
                    var hit = Ray(me.Pos, Dir(c, it.X)).TakeWhile(k => !Board.Opaque(k)).Select(UnitAt).Where(u => u != null).ToList();
                    foreach (var u in hit) Hurt(src, u, e.Amount);
                    Say(pl, "resolve", $"{c.Name}: riga da {me.Pos} verso {DirNames[it.X * 2]}, {e.Amount} danni a " + (hit.Count == 0 ? "nessuna unità" : string.Join(", ", hit.Select(Hp))) + "."); break;
                }
                case "dash":
                {
                    if (!CanStand(me, it.Dest)) { NoEffect($"{it.Dest} non è più libera"); break; }
                    var d = (Math.Sign(it.Dest.X - me.Pos.X), Math.Sign(it.Dest.Y - me.Pos.Y));
                    var hit = Ray(me.Pos, d).TakeWhile(k => !k.Equals(it.Dest)).Select(UnitAt).Where(u => u != null && u.Owner != pl).ToList();
                    foreach (var u in hit) Hurt(src, u, e.Amount);
                    bool stuck = Rooted(me); // decisione del 28 nov 2026: sotto Root o Frost non si sposta, ma i danni li fa lo stesso
                    Say(pl, "resolve", $"{c.Name}: {Def(me).Name} " + (stuck ? $"è bloccato e resta in {me.Pos}, ma colpisce fino a {it.Dest}" : $"vola da {me.Pos} a {it.Dest}")
                        + (hit.Count > 0 ? $", {e.Amount} danni a " + string.Join(", ", hit.Select(Hp)) : "") + ".");
                    if (!stuck) { me.Pos = it.Dest; TowerEffect(me, "Enter"); }
                    break;
                }
                case "reanimate":
                {
                    if (it.Pick == null || !p.Discard.Contains(it.Pick)) { NoEffect("la carta scelta non è più negli scarti"); break; }
                    var rc = Def(it.Pick); bool pick = Preset.C("moveStyle") == "scelta"; var roles = pick ? AvailableRoles(pl, rc) : new List<string>();
                    string role = !pick ? null : roles.Contains(it.Role) ? it.Role : roles.FirstOrDefault();
                    string why = !SummonCells(pl).Contains(it.Dest) ? $"{it.Dest} non è più disponibile" : SummonLimit(pl, rc) ?? (pick && role == null ? "non hai più pezzi degli scacchi disponibili" : null);
                    if (why != null) { NoEffect(why); break; }
                    p.Discard.Remove(it.Pick);
                    var u = Enter(pl, rc, it.Dest, role);
                    // decisione del 28 nov 2026: un segnalino danno permanente, che nessuna cura toglie
                    u.Mods.Add(new Modifier { Stat = "health", Amount = -e.Amount, ExpiresTurn = -1, Source = c.Id });
                    Say(pl, "resolve", $"{c.Name}: {rc.Name} torna in campo con {e.Amount} danno permanente (Salute massima {MaxHealth(u)})."); break;
                }
                case "volley":
                    foreach (var u in new[] { t }.Concat(it.More.Select(i => Units[i])).Where(u => u.Placed && Sees(me, u.Pos)).ToList())
                    {
                        int had = u.Venom; u.Venom++; int n = had > 0 ? Hurt(null, u, e.Amount * had) : 0;
                        Say(pl, "resolve", $"{c.Name}: {Def(u).Name} riceve un segnalino veleno" + (had > 0 ? $"; ne aveva già {had} e subisce {n} danni (Salute {Health(struck)}/{MaxHealth(struck)})." : "."));
                    }
                    break;
                case "push":
                {
                    var d = Dir(c, it.X); // le più avanti nella direzione si muovono per prime, così non si bloccano a vicenda
                    foreach (var u in Units.Where(u => u.Placed && u.Owner != pl).OrderByDescending(u => u.Pos.X * d.X + u.Pos.Y * d.Y).ToList())
                    {
                        if (!u.Placed) continue;
                        if (Rooted(u)) { Say(pl, "resolve", $"{c.Name}: {Def(u).Name} è bloccato e non viene spinto.", true); continue; }
                        var from = u.Pos;
                        for (int i = 0; i < e.Amount && CanStand(u, new Cell(u.Pos.X + d.X, u.Pos.Y + d.Y)); i++) u.Pos = new Cell(u.Pos.X + d.X, u.Pos.Y + d.Y);
                        if (u.Pos.Equals(from)) continue;
                        Say(pl, "resolve", $"{c.Name}: {Def(u).Name} è spinto da {from} a {u.Pos}."); TowerEffect(u, "Enter");
                    }
                    break;
                }
                case "swap":
                {
                    Unit a = UnitAt(it.Dest), b = UnitAt(it.Dest2);
                    if (a == null && b == null) { NoEffect("non ci sono più unità sulle due caselle"); break; }
                    if ((a != null && (Rooted(a) || !Terrain(a, it.Dest2))) || (b != null && (Rooted(b) || !Terrain(b, it.Dest)))) { NoEffect("una delle unità non può essere spostata lì"); break; }
                    if (a != null) a.Pos = it.Dest2; if (b != null) b.Pos = it.Dest;
                    Say(pl, "resolve", a != null && b != null ? $"{c.Name}: {Def(a).Name} e {Def(b).Name} si scambiano di posto ({it.Dest} ↔ {it.Dest2})." : $"{c.Name}: {Def(a ?? b).Name} passa in {(a != null ? it.Dest2 : it.Dest)}.");
                    foreach (var u in new[] { a, b }) if (u != null && u.Placed) TowerEffect(u, "Enter");
                    break;
                }
                case "counter":
                {
                    var x = it.X >= 0 && it.X < Stack.Count ? Stack[it.X] : null;
                    if (x == null || x.Kind != "card" || x.CardId != it.Pick) { NoEffect("la carta non è più in pila"); break; }
                    Stack.RemoveAt(it.X); var xp = Players[x.Controller];
                    (x.Flashback ? xp.Exile : xp.Discard).Add(x.CardId);
                    Say(pl, "resolve", $"{c.Name}: {Def(x.CardId).Name} di G{x.Controller + 1} è neutralizzata e va negli scarti senza effetto."); break;
                }
                default: throw new InvalidOperationException("Effetto non supportato: " + e.Kind);
            }
        }

        /// <summary>Inneschi delle unità (entra, distrutta, attacca). u è la fonte; foe è l'unità attaccata, quando c'è.</summary>
        void Trigger(Unit u, EffectDef e, Unit foe = null)
        {
            int pl = u.Owner; string n = Def(u).Name;
            switch (e.Kind)
            {
                case "damageAdjacent":
                    foreach (var x in Units.Where(x => x.Placed && x != u && Board.Adjacent(x.Pos, u.Pos, 8)).ToList())
                    { int d = Hurt(u, x, e.Amount); Say(pl, "trigger", $"{n}: {d} danni a {Def(struck).Name} (Salute {Health(struck)}/{MaxHealth(struck)}).", true); }
                    break;
                case "healAdjacent": // con più unità ferite adiacenti sceglie il giocatore; la prima proposta è la più ferita
                    AskCell(pl, "heal", u, Def(u), Units.Where(x => x.Placed && x != u && x.Owner == pl && x.Damage > 0 && Board.Adjacent(x.Pos, u.Pos, 8)).OrderByDescending(x => x.Damage).Select(x => x.Pos).ToList(), e.Amount);
                    break;
                case "healLos":
                    foreach (var x in Units.Where(x => x.Placed && x != u && x.Owner == pl && x.Damage > 0 && Sees(u, x.Pos)).ToList())
                    { x.Damage = Math.Max(0, x.Damage - e.Amount); Say(pl, "trigger", $"{n}: cura {e.Amount} a {Def(x).Name} (Salute {Health(x)}/{MaxHealth(x)}).", true); }
                    break;
                case "damageLos":
                    foreach (var x in Units.Where(x => x.Placed && x.Owner != pl && Sees(u, x.Pos)).ToList())
                    { int d = Hurt(u, x, e.Amount); Say(pl, "trigger", $"{n}: {d} danni a {Def(struck).Name} (Salute {Health(struck)}/{MaxHealth(struck)}).", true); }
                    break;
                case "damageOwnGm": { int d = Hurt(u, Gm(pl), e.Amount); Say(pl, "trigger", $"{n}: {d} danni a {Def(struck).Name} (Salute {Health(struck)}/{MaxHealth(struck)}).", true); break; }
                case "discardRandom": DiscardRandom(1 - pl, n); break;
                case "draw": for (int i = 0; i < e.Amount && Phase != Phase.Over; i++) Draw(pl, false); break;
                case "addGeneric": Players[pl].Pool[Guild.Neutral] += e.Amount; Say(pl, "trigger", $"{n}: G{pl + 1} aggiunge {e.Amount} risorsa generica al pool.", true); break;
                case "returnHand": // la carta è appena finita negli scarti: torna in mano (non se è stata rimossa dal gioco)
                    if (Players[pl].Discard.Remove(u.CardId)) { Players[pl].Hand.Add(u.CardId); Say(pl, "trigger", $"{n} torna in mano a G{pl + 1}.", true); }
                    break;
                case "resourceNext": Players[pl].NextResources += e.Amount; Say(pl, "trigger", $"{n}: G{pl + 1} aggiungerà {e.Amount} risorsa all'inizio del suo prossimo turno.", true); break;
                case "token":
                {   // la casella adiacente la sceglie il giocatore; la prima proposta è la più vicina al bersaglio dell'attacco
                    var near = foe?.Pos ?? u.Pos;
                    var cells = Board.All().Where(k => Board.Adjacent(k, u.Pos, 8) && !Board.BlocksMove(k) && UnitAt(k) == null).OrderBy(k => Math.Max(Math.Abs(k.X - near.X), Math.Abs(k.Y - near.Y))).ToList();
                    if (cells.Count == 0) Say(pl, "trigger", $"{n}: nessuna casella libera adiacente per il token.", true); else AskCell(pl, "token", u, Def(e.Stat), cells);
                    break;
                }
                default: throw new InvalidOperationException("Innesco non supportato: " + e.Kind);
            }
        }

        void DiscardRandom(int player, string by)
        {
            var h = Players[player].Hand;
            if (h.Count == 0) { Say(player, "discard", $"{by}: G{player + 1} non ha carte da scartare.", true); return; }
            int i = Rng.Next(h.Count); var id = h[i]; h.RemoveAt(i); Players[player].Discard.Add(id);
            Say(player, "discard", $"{by}: G{player + 1} scarta a caso {Def(id).Name}.", true);
        }

        Unit struck; // l'unità che ha subito l'ultimo danno: di solito il bersaglio, a volte chi lo protegge
        /// <summary>Unico punto in cui un'unità subisce danni: unità che protegge le vicine, Armor, Venomous, rallentamento, Reposition.
        /// src: l'unità che li infligge; null se non c'è (carte senza fonte, Torri, mostri). Restituisce i danni subiti davvero.</summary>
        int Hurt(Unit src, Unit t, int n)
        {
            struck = t;
            if (n <= 0 || !t.Placed) return 0;
            var guard = Units.FirstOrDefault(x => x.Placed && x != t && x != src && x.Owner == t.Owner && Has(x, "guardian") && Health(x) > 0 && Board.Adjacent(x.Pos, t.Pos, 8));
            if (guard != null) { Say(guard.Owner, "rule", $"{Def(guard).Name} subisce i danni al posto di {Def(t).Name}.", true); t = struck = guard; }
            int armor = Math.Min(n, Armor(t)); n -= armor;
            if (armor > 0) Say(t.Owner, "rule", $"Armor: {Def(t).Name} riduce il danno di {armor}.", true);
            if (n == 0) return 0;
            t.Damage += n;
            if (src == null) return n;
            Envenom(src, t, n);
            if (Has(src, "crippler"))
            {   // Crippling Lurker: come gli altri malus «fino al prossimo turno», dura fino alla fine del primo turno del proprietario che finisce dopo (H17)
                t.Mods.Add(new Modifier { Stat = "move", Amount = -2, ExpiresTurn = Active == t.Owner ? Turn : Turn + 1, Source = src.CardId });
                Say(src.Owner, "rule", $"{Def(t).Name} è rallentato da {Def(src).Name}: movimento -2.", true);
            }
            if (Has(src, "reposition") && src.RepoTurn != Turn && src.Placed) { src.RepoTurn = Turn; Unexhaust(src); Say(src.Owner, "rule", $"Reposition: {Def(src).Name} si stappa.", true); }
            return n;
        }

        /// <summary>Unexhaust (decisione del 28 nov 2026): l'unità si stappa e può anche attaccare di nuovo.</summary>
        void Unexhaust(Unit u) { if (Has(u, "stun")) return; u.Tapped = false; u.HasAttacked = false; }

        /// <summary>Un alleato lascia la board. where: discard | hand | exile. I suoi oggetti vanno negli scarti; un token smette di esistere.</summary>
        void Leave(Unit u, string where)
        {
            var p = Players[u.Owner]; u.Placed = false; u.Dead = where != "hand";
            p.Discard.AddRange(u.Items); u.Items.Clear();
            if (!Has(u, "token")) (where == "hand" ? p.Hand : where == "exile" ? p.Exile : p.Discard).Add(u.CardId);
        }

        // F1-65 Venomous: quando un'unità con Venomous infligge danni a un'unità, le mette un segnalino veleno.
        void Envenom(Unit source, Unit target, int damage)
        {
            if (damage <= 0 || source == target || !Has(source, "venomous")) return;
            target.Venom++; Say(source.Owner, "venom", $"{Def(target).Name} riceve un segnalino veleno da {Def(source).Name} (Venomous).", true);
        }

        void CheckDeaths()
        {
            if (Phase == Phase.Over) return;
            for (var dead = Fallen(); dead.Count > 0; dead = Fallen())
                foreach (var u in dead)
                {   // un alleato sconfitto lascia la board e la sua carta va negli scarti; «distrutta» può colpire altre unità, quindi si ricontrolla
                    Leave(u, "discard");
                    Say(u.Owner, "death", $"{Def(u).Name} è sconfitto e lascia la board.", true);
                    foreach (var e in Def(u).Destroyed) Trigger(u, e);
                }
            var gms = Units.Take(2).Where(u => u.Placed && Health(u) <= 0).Select(u => u.Owner).ToList();
            if (gms.Count == 2) { Winner = -2; WinReason = "entrambi i Guildmaster sconfitti nello stesso momento (esito non definito: D21)"; Phase = Phase.Over; Say(-1, "end", "Fine partita: " + WinReason + ".", true); }
            else if (gms.Count == 1) Win(1 - gms[0], $"{Def(Gm(gms[0])).Name} è stato sconfitto (F1-54)");
        }
        List<Unit> Fallen() => Units.Where(u => u.Id >= 2 && u.Placed && Health(u) <= 0).ToList();
        void Win(int player, string reason) { Winner = player; WinReason = reason; Phase = Phase.Over; Say(player, "end", $"Fine partita: vince G{player + 1}. {reason}.", true); }

        public void Say(int player, string kind, string text, bool auto = false) => Log.Add(new LogEntry { Turn = Turn, Player = player, Kind = kind, Text = text, Auto = auto });

        // ---------- debug: ogni intervento è registrato e rende la partita non valida per il confronto ----------
        public void DebugEdit(string description, Action<Game> edit)
        {
            edit(this); DebugTouched = true;
            Log.Add(new LogEntry { Turn = Turn, Player = -1, Kind = "debug", Text = "DEBUG: " + description, Debug = true });
            CheckDeaths();
        }
    }

    /// <summary>Giocatore automatico minimo: simula partite complete nei test e fa da avversario AI nell'interfaccia. Gioca carte a caso tra quelle sensate e si avvicina al nemico.</summary>
    public static class Bot
    {
        public static void Step(Game g, Rng r)
        {
            int me = g.Actor; var p = g.Players[me];
            if (g.Phase == Phase.Mulligan) { g.Mulligan(me, new List<int>()); return; }
            if (g.Phase == Phase.Setup) { var o = g.StartOptions(me); g.ChooseStart(me, o[r.Next(o.Count)]); return; }
            if (g.Phase == Phase.Discard) { g.DiscardCard(me, r.Next(p.Hand.Count)); return; }
            if (g.Phase == Phase.Choice)
            {   // la prima casella offerta, oppure le prime carte
                if (g.Pending.Cells.Count > 0) g.ChooseCell(me, g.Pending.Cells[0]); else g.Choose(me, Enumerable.Range(0, g.Pending.Count).ToList());
                return;
            }
            if (g.Phase != Phase.Discard && g.WhyNotAbility(me) == null && r.Next(2) == 0)
            {
                var a = g.AbilityOf(me); var foe0 = g.Gm(1 - me); int tg = -1; Cell? dc = null; bool go = true;
                if (g.NeedsTarget(a)) { go = g.TargetsFor(me, a).Contains(foe0.Id); tg = foe0.Id; }
                if (go && g.NeedsDest(a))
                {
                    var ds = g.DestsFor(a, tg, me).Where(c => a.Target != "none" || (Game.Cross(c).Contains(foe0.Pos) && !Game.Cross(c).Contains(g.Gm(me).Pos))).ToList();
                    go = ds.Count > 0; if (go) dc = ds[r.Next(ds.Count)];
                }
                if (go && g.UseAbility(me, tg, dc) == null) return;
            }
            // abilità degli alleati: una volta su due, su un nemico se fa danni, su una propria unità ferita se cura
            foreach (var u in g.Units.Where(u => u.Owner == me && u.Placed && u.Id >= 2 && g.Def(u).Abilities.Count > 0).ToList())
                for (int i = 0; i < g.Def(u).Abilities.Count; i++)
                {
                    var a = g.Def(u).Abilities[i];
                    if (g.WhyNotAbility(me, u.Id, i) != null || r.Next(2) == 0) continue;
                    int tg = -1; Cell? dc = null;
                    if (g.NeedsTarget(a))
                    {
                        bool heal = a.Is("heal");
                        var ts = g.TargetsFor(me, a, u).Where(t => a.Target == "self" || (heal ? g.Units[t].Owner == me && g.Units[t].Damage > 0 : g.Units[t].Owner != me)).ToList();
                        if (ts.Count == 0) continue;
                        tg = ts[r.Next(ts.Count)];
                    }
                    if (g.NeedsDest(a)) { var ds = g.DestsFor(a, tg, me, u); if (ds.Count == 0) continue; dc = ds[r.Next(ds.Count)]; }
                    if (g.UseAbility(me, tg, dc, u.Id, i, g.Dirs(a) > 0 ? r.Next(g.Dirs(a)) : 0) == null) return;
                }
            for (int i = 0; i < p.Hand.Count; i++)
            {
                if (g.WhyNotPlay(me, i) != null || (g.Phase == Phase.Response && r.Next(2) == 0)) continue;
                var c = g.Def(p.Hand[i]); int target = -1, x = 0; Cell? dest = null, dest2 = null; var more = new List<int>();
                if (g.NeedsTarget(c))
                {
                    bool good = c.Effects.All(e => e.Kind == "heal" || ((e.Kind == "mod" || e.Kind == "modMore") && e.Amount > 0 && e.Stat != "frozen") || e.Kind == "reposition" || e.Kind == "double" || e.Kind == "unexhaust");
                    var ts = g.TargetsFor(me, c).Where(t => (g.Units[t].Owner == me) == good).ToList();
                    if (ts.Count == 0) continue;
                    target = ts[r.Next(ts.Count)];
                    if (g.NeedsDest(c)) { var ds = g.DestsFor(c, target, me); dest = ds[r.Next(ds.Count)]; }
                    // altri bersagli: tutti quelli disponibili; per le carte che colpiscono «qualsiasi unità» solo i nemici
                    for (var ms = Extra(); ms.Count > 0; ms = Extra()) more.Add(ms[0]);
                    List<int> Extra() => g.MoreFor(me, c, target, more).Where(m => c.MoreKind != "any" || g.Units[m].Owner != me).ToList();
                }
                else if (g.NeedsDest(c))
                {
                    var ds = g.DestsFor(c, -1, me);
                    if (c.Is("damageSquare")) ds = ds.Where(k => Game.Square(k).Any(q => g.UnitAt(q)?.Owner == 1 - me) && !Game.Square(k).Any(q => g.UnitAt(q)?.Owner == me)).ToList();
                    if (ds.Count == 0) continue;
                    dest = ds[r.Next(ds.Count)];
                    if (g.NeedsDest2(c)) { var d2 = g.Dests2For(c, me, dest.Value); if (d2.Count == 0) continue; dest2 = d2[r.Next(d2.Count)]; }
                }
                if (g.Dirs(c) > 0) x = r.Next(g.Dirs(c));
                if (c.Is("reanimate")) x = p.Discard.FindIndex(id => g.Def(id).Type == CardType.Ally);
                if (c.Is("drawX")) x = Math.Max(0, Math.Min(2, g.Health(g.Gm(me)) - 1));
                string role = c.Type == CardType.Ally || c.Is("reanimate") ? g.AvailableRoles(me, c).FirstOrDefault() : null;
                if (g.Play(me, i, target, dest, role, null, more, dest2, x) == null) return;
            }
            if (g.Phase == Phase.Response) { g.Pass(me); return; }
            var foe = g.Gm(1 - me);
            foreach (var u in g.Units.Where(u => u.Owner == me && u.Placed).ToList())
            {
                if (g.WhyNotAttack(me, u.Id) == null) { g.DeclareAttack(me, u.Id); return; }
                if (!u.MovedThisTurn && g.WhyNotMove(me, u.Id) == null)
                {
                    var best = g.MovesFor(u.Id).Keys.OrderBy(c => Math.Max(Math.Abs(c.X - foe.Pos.X), Math.Abs(c.Y - foe.Pos.Y)) * 10 + r.Next(10)).First();
                    g.Move(me, u.Id, best); return;
                }
            }
            var why = g.EndTurn(me);
            if (why != null) throw new InvalidOperationException("Bot bloccato: " + why);
        }

        public static Game Play(Game g, int seed, int maxSteps = 20000)
        {
            var r = new Rng(seed);
            for (int i = 0; i < maxSteps && g.Phase != Phase.Over; i++) Step(g, r);
            return g;
        }
    }
}
