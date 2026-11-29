using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Guilds.Core;
using Xunit;

/// <summary>Carte del foglio «Cards - new version.xlsx» (v0.15.0): parole chiave, inneschi, abilità degli alleati, azioni.</summary>
public class NewCardsTests
{
    static readonly Repo R = Repo.Load(FindRoot());
    const string RN = "deck_red_nuove_alleati", YN = "deck_yellow_nuove_alleati", GN = "deck_green_nuove_alleati", BN = "deck_blue_nuove_alleati";

    static string FindRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "data", "features"))) d = d.Parent;
        return Path.Combine(d.FullName, "data");
    }
    static Cell C(string s) => Cell.Parse(s);
    static string End(Game g, int player) { var w = g.EndTurn(player); if (w == null) g.Pass(1 - player); return w; }

    /// <summary>Partita col preset degli alleati (P02), turno 1 del giocatore «first», Guildmaster nelle caselle indicate.</summary>
    static Game New(string d0, string d1, string pos0, string pos1, int first = 0, Action<Preset> tweak = null)
    {
        var p = Json.Clone(R.PresetById("P02")); tweak?.Invoke(p);
        for (int seed = 1; ; seed++)
        {
            var g = R.NewGame(p, R.Deck(d0), R.Deck(d1), seed);
            if (g.FirstPlayer != first) continue;
            while (g.Phase == Phase.Mulligan) Assert.Null(g.Mulligan(g.Actor, new List<int>()));
            while (g.Phase == Phase.Setup) Assert.Null(g.ChooseStart(g.Actor, g.StartOptions(g.Actor)[0]));
            g.Gm(0).Pos = C(pos0); g.Gm(1).Pos = C(pos1);
            return g;
        }
    }
    /// <summary>Mette in campo un alleato già evocato e pronto (la carta deve stare in uno dei due mazzi).</summary>
    static Unit Put(Game g, int owner, string card, string pos)
    {
        var u = new Unit { Id = g.Units.Count, Owner = owner, CardId = card, Pos = C(pos), Placed = true };
        g.Units.Add(u); return u;
    }
    /// <summary>Mette la carta in mano con le risorse per pagarla, la gioca e la fa risolvere (l'avversario passa).</summary>
    static void Cast(Game g, int pl, string card, int target = -1, string dest = null, List<int> more = null, string dest2 = null, int x = 0)
    {
        var p = g.Players[pl]; p.Hand.Insert(0, card); p.Pool[g.Def(card).Guild] += 10;
        Assert.Null(g.Play(pl, 0, target, dest == null ? (Cell?)null : C(dest), null, null, more, dest2 == null ? (Cell?)null : C(dest2), x));
        Assert.Null(g.Pass(1 - pl));
    }

    [Fact]
    public void Ogni_gilda_ha_otto_unita_e_otto_azioni_nuove()
    {
        foreach (var d in new[] { RN, YN, GN, BN })
        {
            var cards = R.Deck(d).Cards.Select(e => R.AnyVersion(e.Card)).Where(c => c.Type != CardType.Resource).ToList();
            Assert.Equal((8, 8), (cards.Count(c => c.Type == CardType.Ally), cards.Count(c => c.Type != CardType.Ally)));
            Assert.Empty(R.ValidateDeck(R.Deck(d), R.PresetById("P02")));
        }
        var bad = Json.Clone(R.Deck(RN)); bad.Cards.Add(new DeckEntry { Card = "r_fire_elemental", Count = 1 });
        Assert.Contains(R.ValidateDeck(bad, R.PresetById("P02")), e => e.Contains("token"));
        // decisioni del 28 nov 2026 scritte nei dati
        var ordan = R.AnyVersion("b_ordan"); Assert.Equal((1, 4), (ordan.Attack, ordan.Health));
        var acy = R.AnyVersion("b_acyrem").Abilities[0]; Assert.True(acy.Tap); Assert.Equal(2, acy.CostColored);
        var app = R.AnyVersion("g_anointers_apprentice").Abilities; Assert.True(app[0].Tap && app[0].CostColored == 0); Assert.True(!app[1].Tap && app[1].CostColored == 1);
        Assert.Contains("prima azione", CardRules.Text(R.AnyVersion("b_time_conundrum")));
        Assert.Contains("tap + ", CardRules.Text(R.AnyVersion("b_acyrem")));
    }

    [Fact]
    public void Parole_chiave_in_combattimento()
    {
        // Stealth: il primo attacco toglie il segnalino e non fa danni; dal secondo si combatte (e il Runner è Venomous)
        var g = New(RN, YN, "B2", "G7");
        var run = Put(g, 1, "y_fogswamps_runner", "B4"); run.Stealth = true;
        g.Move(0, 0, C("B3")); g.Pass(1);
        Assert.Equal(0, run.Damage); Assert.False(run.Stealth); Assert.Equal(0, g.Gm(0).Damage);
        End(g, 0); g.Move(1, 1, C("G6")); g.Pass(0); End(g, 1);
        g.Move(0, 0, C("A3")); g.Pass(1);
        Assert.Equal(2, run.Damage); Assert.Equal(2, g.Gm(0).Damage); Assert.Equal(1, g.Gm(0).Venom);

        // Taunt: con un'unità con Taunt in vista, chi le sta accanto non si può attaccare
        g = New(RN, YN, "B2", "B4");
        var abo = Put(g, 1, "y_masked_abomination", "C4");
        Assert.Equal(2, g.MoveMax(abo));                                 // Movement -1
        g.Move(0, 0, C("B3")); g.Pass(1);
        Assert.Equal(0, g.Gm(1).Damage); Assert.Equal(2, abo.Damage);     // senza Taunt avrebbe colpito il Guildmaster, primo in ordine
        Assert.Equal(1, g.Gm(0).Damage); Assert.Equal(1, g.Gm(0).Venom);

        // Perilous 2: i danni arrivano prima dello scambio; chi cade non colpisce
        g = New(RN, YN, "A2", "G7");
        var cop = Put(g, 0, "r_jittery_coppersmith", "B2"); var wounded = Put(g, 1, "y_fogswamps_runner", "B4"); wounded.Damage = 2;
        g.Move(0, cop.Id, C("B3")); g.Pass(1);
        Assert.True(wounded.Dead); Assert.Equal(0, cop.Damage);

        // Armor 1 riduce ogni danno
        g = New(RN, YN, "A2", "B5", first: 1);
        var brute = Put(g, 0, "r_slagplate_brute", "B3");
        Assert.Equal(2, g.MoveMax(brute));
        g.Move(1, 1, C("B4")); g.Pass(0);
        Assert.Equal(1, brute.Damage); Assert.Equal(3, g.Gm(1).Damage);

        // Reposition: la prima volta che infligge danni nel turno si stappa e può attaccare ancora
        g = New(RN, YN, "A2", "B5");
        var gren = Put(g, 0, "r_foundry_grenadier", "B2");
        g.Move(0, gren.Id, C("B3")); g.Pass(1);
        Assert.Equal(2, g.Gm(1).Damage); Assert.False(gren.Tapped || gren.HasAttacked);
        g.Move(0, gren.Id, C("C3")); g.Pass(1);
        Assert.Equal(4, g.Gm(1).Damage); Assert.True(gren.Tapped);        // una sola volta per turno

        // Unique: una sola in campo
        Put(g, 0, "r_merkham", "A3"); g.Players[0].Hand = new List<string> { "r_merkham" }; g.Players[0].Pool[Guild.Red] = 4;
        Assert.Contains("Unique", g.WhyNotPlay(0, 0));
    }

    [Fact]
    public void Flying_guardiano_esilio_e_doppio_attacco()
    {
        // Flying: sorvola e si ferma sui muri e vede dal muro; la attaccano solo le unità che volano o a distanza; carte e abilità la colpiscono
        var g = New(BN, YN, "B2", "B5");
        var watch = Put(g, 0, "b_towers_watch", "C4");
        Assert.Contains(C("D4"), g.MovesFor(watch.Id).Keys); Assert.DoesNotContain(C("D4"), g.MovesFor(0).Keys);    // D4 è un muro
        g.Move(0, watch.Id, C("D4")); g.Pass(1);
        Assert.Equal(2, g.Gm(1).Damage);
        End(g, 0);
        g.Move(1, 1, C("C5")); g.Pass(0);
        Assert.Equal(0, watch.Damage); Assert.False(g.Gm(1).HasAttacked);    // Dalia è in mischia e non vola: non può attaccarla
        var stalker = Put(g, 1, "y_fogswamps_stalker", "A5");
        g.Move(1, stalker.Id, C("A4"), prefer: watch.Id); g.Pass(0);
        Assert.Equal(1, watch.Damage);                                    // un'unità a distanza sì
        Cast(g, 1, "y_invipoison", watch.Id);
        Assert.Equal(2, watch.Damage);
        // se è lei ad attaccare da vicino, chi è in mischia le restituisce i danni
        g = New(GN, RN, "A2", "G7");
        var usp = Put(g, 0, "g_uspral", "B2"); var slag = Put(g, 1, "r_slagplate_brute", "B4");
        g.Move(0, usp.Id, C("B3")); g.Pass(1);
        Assert.True(slag.Dead); Assert.Equal(3, usp.Damage);              // Perilous 3 e Attacco 4 contro Armor 1; la Brute, in piedi dopo il Perilous, restituisce 3

        // Senet rimuove dal gioco chi danneggia in mischia; lo scambio resta simultaneo
        g = New(BN, GN, "A2", "G7");
        var senet = Put(g, 0, "b_senet", "B2"); var hound = Put(g, 1, "g_hamlets_trailhound", "B4");
        g.Move(0, senet.Id, C("B3")); g.Pass(1);
        Assert.False(hound.Placed); Assert.Contains("g_hamlets_trailhound", g.Players[1].Exile); Assert.DoesNotContain("g_hamlets_trailhound", g.Players[1].Discard);
        Assert.Equal(2, senet.Damage);

        // Ordan prende i danni delle unità amiche adiacenti; Nagan attacca a distanza e in mischia senza la variante «doppio profilo»
        g = New(BN, GN, "A2", "G7", first: 1);
        var ordan = Put(g, 0, "b_ordan", "A3"); var nagan = Put(g, 1, "g_nagan", "B5"); var exp = Put(g, 1, "g_borders_explorer", "C5");
        Assert.True(g.InAttackRange(nagan, ordan));
        Assert.Null(g.UseAbility(1, 0, null, exp.Id, 0)); g.Pass(0);      // Tap: 1 danno a Nebros, che finisce su Ordan
        Assert.Equal(0, g.Gm(0).Damage); Assert.Equal(1, ordan.Damage);
        Assert.False(exp.Tapped);                                         // Reposition: ha inflitto danni, si stappa
        g.Players[1].Pool[Guild.Green] = 2;
        Assert.Null(g.UseAbility(1, nagan.Id, null, nagan.Id, 0)); g.Pass(0);
        Assert.True(g.Has(nagan, "venomous"));
        g.Move(1, nagan.Id, C("B4")); g.Pass(0);
        Assert.Equal(3, ordan.Damage); Assert.Equal(1, ordan.Venom); Assert.Equal(1, nagan.Damage);   // in mischia Ordan restituisce
    }

    [Fact]
    public void Inneschi_delle_unita()
    {
        // DESTROYED: l'Excitable Quick-Stepper sconfitto fa 2 danni a tutte le unità adiacenti, anche amiche
        var g = New(RN, YN, "A3", "B5");
        var qs = Put(g, 0, "r_excitable_quickstepper", "B3");
        g.Move(0, qs.Id, C("B4")); g.Pass(1);
        Assert.True(qs.Dead); Assert.Equal(5, g.Gm(1).Damage); Assert.Equal(2, g.Gm(0).Damage);

        // ENTERS: Rhaltar fa 4 danni al proprio Guildmaster ed entra col segnalino Stealth; il Gutter Informant fa scartare a caso
        g = New(YN, RN, "B2", "G7");
        g.Players[1].Hand = new List<string> { "r_rage", "r_rage" };
        Cast(g, 0, "y_rhaltar", dest: "B3");
        Assert.Equal(4, g.Gm(0).Damage); Assert.True(g.Units[2].Stealth);
        Cast(g, 0, "y_gutter_informant", dest: "C3");
        Assert.Single(g.Players[1].Hand); Assert.Single(g.Players[1].Discard);

        // l'Anointer's Apprentice si evoca accanto a una propria unità, anche fuori dal territorio, e cura 2 a un'unità adiacente
        g = New(GN, BN, "F5", "H6"); g.Gm(0).Damage = 3;
        Assert.DoesNotContain(C("F4"), g.SummonCells(0));
        Cast(g, 0, "g_anointers_apprentice", dest: "F4");
        Assert.Equal(C("F4"), g.Units[2].Pos); Assert.Equal(1, g.Gm(0).Damage);   // una sola unità ferita adiacente: niente da scegliere
        // con più unità ferite adiacenti sceglie il giocatore
        g = New(GN, BN, "F5", "H6"); g.Gm(0).Damage = 3;
        var hd = Put(g, 0, "g_hamlets_trailhound", "G4"); hd.Damage = 1;
        Cast(g, 0, "g_anointers_apprentice", dest: "F4");
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(new[] { C("F5"), C("G4") }, g.Pending.Cells);
        Assert.Null(g.ChooseCell(0, C("G4")));
        Assert.Equal(0, hd.Damage); Assert.Equal(3, g.Gm(0).Damage);

        // il Tower's Mender cura 2 a tutte le proprie unità che vede
        g = New(BN, GN, "B2", "G7"); g.Gm(0).Damage = 3;
        var lib = Put(g, 0, "b_arknums_librarian", "C4"); lib.Damage = 2;
        Cast(g, 0, "b_towers_mender", dest: "B3");
        Assert.Equal(1, g.Gm(0).Damage); Assert.Equal(0, lib.Damage);

        // ATTACKS: Zavi-Kher crea un token 2/1 con Swift, che non conta per il limite di miniature e sparisce a fine turno
        g = New(RN, YN, "A2", "B5", tweak: x => x.Numbers["maxUnits"] = 3);
        var zavi = Put(g, 0, "r_zavi_kher", "B3");
        g.Move(0, zavi.Id, C("B4")); g.Pass(1);
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(C("A4"), g.Pending.Cells[0]);   // sceglie il giocatore; prima proposta: la più vicina al bersaglio
        Assert.NotNull(g.ChooseCell(0, C("G7"))); Assert.NotNull(g.ChooseCell(1, C("C4"))); Assert.NotNull(g.Choose(0, new List<int> { 0 }));
        Assert.Null(g.ChooseCell(0, C("C4")));
        var tok = g.Units.Last(); Assert.Equal(C("C4"), tok.Pos); Assert.Equal(Phase.Main, g.Phase);
        Assert.Equal("r_fire_elemental", tok.CardId); Assert.True(tok.Placed && !tok.Tapped); Assert.Equal(2, g.MoveMax(tok));
        Assert.True(Board.Adjacent(tok.Pos, zavi.Pos, 8));
        g.Players[0].Hand = new List<string> { "r_jittery_coppersmith" }; g.Players[0].Pool[Guild.Red] = 1;
        Assert.Null(g.WhyNotPlay(0, 0));                                  // Fiaran + Zavi = 2 su 3: il token non conta
        End(g, 0);
        Assert.False(tok.Placed); Assert.DoesNotContain("r_fire_elemental", g.Players[0].Discard);

        // Deadly Roofdroppers: evocato accanto a un'unità nemica non Guildmaster e non gialla, la distrugge
        g = New(YN, GN, "B2", "G7");
        var guard = Put(g, 1, "g_outpost_guard", "G5");
        Assert.DoesNotContain(C("F5"), g.SummonCells(0));
        Cast(g, 0, "y_deadly_roofdroppers", dest: "F5");
        Assert.False(guard.Placed); Assert.Contains("g_outpost_guard", g.Players[1].Discard); Assert.Equal(C("F5"), g.Units.Last().Pos);
        // con due prede adiacenti sceglie il giocatore
        g = New(YN, GN, "B2", "G7");
        guard = Put(g, 1, "g_outpost_guard", "G5"); var harvester = Put(g, 1, "g_hamlets_harvester", "F6");
        Cast(g, 0, "y_deadly_roofdroppers", dest: "F5");
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(2, g.Pending.Cells.Count);
        Assert.Null(g.ChooseCell(0, C("F6")));
        Assert.True(guard.Placed); Assert.False(harvester.Placed);

        // Thieflings Lead: entrando accanto al Guildmaster avversario può rinunciare all'attacco per 1 risorsa del suo colore
        g = New(YN, GN, "B2", "B5");
        var thief = Put(g, 0, "y_thieflings_lead", "B3");
        Assert.Equal(5, g.MoveMax(thief));
        g.Move(0, thief.Id, C("B4"), prefer: Game.NoAttack); g.Pass(1);
        Assert.Equal(0, g.Gm(1).Damage); Assert.Equal(1, g.Players[0].Pool[Guild.Green]); Assert.True(thief.HasAttacked);
        // Rhaltar: quando attacca il Guildmaster avversario, l'avversario scarta a caso
        var rh = Put(g, 0, "y_rhaltar", "C3"); g.Players[1].Hand = new List<string> { "g_enlarge" };
        g.Move(0, rh.Id, C("C4")); g.Pass(1);
        Assert.Empty(g.Players[1].Hand); Assert.Equal(2, g.Gm(1).Damage);
    }

    [Fact]
    public void Scavenger_Lurker_Falconer_e_Novice()
    {
        // Scrap Scavenger: sconfitto, dà 1 risorsa all'inizio del prossimo turno del suo giocatore
        var g = New(RN, YN, "A2", "B5");
        var scav = Put(g, 0, "r_scrap_scavenger", "B3");
        g.Move(0, scav.Id, C("B4")); g.Pass(1);
        Assert.True(scav.Dead); Assert.Equal(1, g.Players[0].NextResources);
        g.Move(0, 0, C("A3")); g.Pass(1); End(g, 0); g.Move(1, 1, C("B6")); g.Pass(0); End(g, 1);
        Assert.Equal(1, g.Players[0].Pool[Guild.Red]); Assert.Equal(0, g.Players[0].NextResources);

        // Crippling Lurker: chi viene danneggiato ha Movimento -2 fino alla fine del suo prossimo turno
        g = New(YN, GN, "A2", "B5");
        var lurk = Put(g, 0, "y_crippling_lurker", "B3");
        g.Move(0, lurk.Id, C("B4")); g.Pass(1);
        Assert.Equal(2, g.Gm(1).Damage); Assert.Equal(1, g.MoveMax(g.Gm(1)));
        End(g, 0);
        Assert.Equal(1, g.MoveMax(g.Gm(1)));                              // nel turno di Senya vale ancora
        g.Move(1, 1, C("B6")); g.Pass(0); End(g, 1);
        Assert.Equal(3, g.MoveMax(g.Gm(1)));

        // Wildwind Falconer: entrando pesca una carta; Stormcaller Novice: entrando fa 1 danno a tutte le unità nemiche che vede
        g = New(GN, BN, "B2", "G7"); int hand = g.Players[0].Hand.Count;
        Cast(g, 0, "g_wildwind_falconer", dest: "B3");
        Assert.Equal(hand + 1, g.Players[0].Hand.Count);
        g = New(BN, GN, "B2", "B5");
        var seen = Put(g, 1, "g_outpost_guard", "C5"); var hidden = Put(g, 1, "g_outpost_guard", "G7"); var friend = Put(g, 0, "b_arknums_librarian", "A4");
        Cast(g, 0, "b_stormcaller_novice", dest: "B3");
        Assert.Equal((1, 1, 0, 0), (g.Gm(1).Damage, seen.Damage, hidden.Damage, friend.Damage));
    }

    [Fact]
    public void Abilita_degli_alleati()
    {
        // attivabili ogni volta che si possono pagare; «tap» chiede l'unità stappata
        var g = New(GN, RN, "B2", "G7"); var p = g.Players[0];
        var harv = Put(g, 0, "g_hamlets_harvester", "A3"); var app = Put(g, 0, "g_anointers_apprentice", "B3"); g.Gm(0).Damage = 5;
        Assert.Null(g.UseAbility(0, -1, null, harv.Id, 0)); g.Pass(1);
        Assert.True(harv.Tapped); Assert.Equal(1, p.Pool[Guild.Green]);
        Assert.Contains("tappato", g.WhyNotAbility(0, harv.Id, 0));
        Assert.Null(g.UseAbility(0, 0, null, app.Id, 1)); g.Pass(1);      // G: cura 1
        Assert.Contains("Risorse insufficienti", g.WhyNotAbility(0, app.Id, 1));
        p.Pool[Guild.Green] = 1;
        Assert.Null(g.UseAbility(0, 0, null, app.Id, 1)); g.Pass(1);      // di nuovo nello stesso turno
        Assert.Null(g.UseAbility(0, 0, null, app.Id, 0)); g.Pass(1);      // Tap: cura 1
        Assert.Equal(2, g.Gm(0).Damage); Assert.True(app.Tapped);
        // un'abilità che chiede il tap non si usa nel turno in cui l'unità entra: entra tappata, oppure pronta ma con debolezza da evocazione
        g = New(GN, RN, "B2", "G7");
        Cast(g, 0, "g_hamlets_harvester", dest: "B3");
        Assert.Contains("tappato", g.WhyNotAbility(0, 2, 0));
        g = New(GN, RN, "B2", "G7", tweak: x => x.Choices["summonSick"] = "sni");
        Cast(g, 0, "g_anointers_apprentice", dest: "B3"); g.Players[0].Pool[Guild.Green] = 1;
        Assert.Contains("debolezza", g.WhyNotAbility(0, 2, 0));          // Tap: no
        Assert.Null(g.WhyNotAbility(0, 2, 1));                            // G: sì, non chiede il tap

        // Merkham (3): 1 danno a tutte le unità su una riga, anche amiche, fino al primo muro
        g = New(RN, YN, "A2", "G7");
        var merk = Put(g, 0, "r_merkham", "A4"); var mine = Put(g, 0, "r_jittery_coppersmith", "B4"); var foe = Put(g, 1, "y_masked_abomination", "C4");
        g.Players[0].Pool[Guild.Red] = 3;
        Assert.Null(g.UseAbility(0, -1, null, merk.Id, 0, x: 1)); g.Pass(1);   // 1 = est
        Assert.Equal(1, mine.Damage); Assert.Equal(1, foe.Damage); Assert.Equal(0, g.AvailableTotal(0));

        // Acyrem (tap + UU): vola in linea retta fino a una casella libera, 2 danni a ogni nemico sul percorso
        g = New(BN, YN, "A2", "G7"); p = g.Players[0];
        var acy = Put(g, 0, "b_acyrem", "A4"); var e1 = Put(g, 1, "y_masked_abomination", "B4"); var e2 = Put(g, 1, "y_fogswamps_runner", "F4");
        p.Pool[Guild.Blue] = 2;
        Assert.Equal("Casella non valida.", g.UseAbility(0, -1, C("C5"), acy.Id, 0));   // non è in linea retta
        Assert.Null(g.UseAbility(0, -1, C("G4"), acy.Id, 0)); g.Pass(1);
        Assert.Equal(C("G4"), acy.Pos); Assert.True(acy.Tapped); Assert.Equal(2, e1.Damage); Assert.Equal(2, e2.Damage);
        // bloccato da Root o Frost non si sposta, ma i danni li fa lo stesso
        acy.Tapped = false; p.Pool[Guild.Blue] = 2; acy.Mods.Add(new Modifier { Stat = "frozen", Amount = 1, ExpiresTurn = -1 });
        Assert.Null(g.UseAbility(0, -1, C("C4"), acy.Id, 0)); g.Pass(1);
        Assert.Equal(C("G4"), acy.Pos); Assert.Equal(4, e2.Damage);
        acy.Mods.Clear();

        // Arknum's Librarian (3): guarda tre carte, una in mano, le altre in fondo al mazzo
        var lib = Put(g, 0, "b_arknums_librarian", "B2"); p.Pool[Guild.Blue] = 3;
        var top = p.Deck.Take(3).ToList(); int deck = p.Deck.Count;
        Assert.Null(g.UseAbility(0, -1, null, lib.Id, 0)); g.Pass(1);
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(top, g.Pending.Cards);
        Assert.NotNull(g.Choose(1, new List<int> { 0 })); Assert.NotNull(g.Choose(0, new List<int> { 0, 1 }));
        Assert.Null(g.Choose(0, new List<int> { 1 }));
        Assert.Equal(top[1], p.Hand.Last()); Assert.Equal(deck - 1, p.Deck.Count); Assert.Equal(new[] { top[0], top[2] }, p.Deck.Skip(deck - 3).ToArray());
        Assert.Equal(Phase.Main, g.Phase);

        // Vortex Adept (3): torna in mano con tutte le unità non Guildmaster adiacenti
        var adept = Put(g, 0, "b_vortex_adept", "B3"); p.Pool[Guild.Blue] = 3; int h0 = p.Hand.Count, h1 = g.Players[1].Hand.Count;
        Assert.Null(g.UseAbility(0, -1, null, adept.Id, 0)); g.Pass(1);
        Assert.False(adept.Placed || lib.Placed || e1.Placed); Assert.True(g.Gm(0).Placed);
        Assert.Equal(h0 + 2, p.Hand.Count); Assert.Equal(h1 + 1, g.Players[1].Hand.Count);
    }

    [Fact]
    public void Azioni_rosse()
    {
        var g = New(RN, BN, "B2", "B5"); var p = g.Players[0];
        var watch = Put(g, 1, "b_towers_watch", "C5"); var lib = Put(g, 1, "b_arknums_librarian", "A5");
        var far = Put(g, 1, "b_towers_mender", "G7");
        // le azioni colpiscono anche chi vola: Flying protegge solo dagli attacchi
        Cast(g, 0, "r_pocket_bomb", watch.Id); Assert.Equal(2, watch.Damage);
        Cast(g, 0, "r_pocket_bomb", lib.Id); Assert.Equal(2, lib.Damage);
        // Wounding Explosion: 3 danni nel quadrato 3×3; chi è danneggiato non si stappa nel suo prossimo turno
        Cast(g, 0, "r_wounding_explosion", dest: "B5");
        Assert.Equal(3, g.Gm(1).Damage); Assert.Equal(5, lib.Damage); Assert.Equal(5, watch.Damage); Assert.Equal(0, far.Damage);
        g.Gm(1).Tapped = lib.Tapped = watch.Tapped = far.Tapped = true;
        g.Move(0, 0, C("B3")); g.Pass(1); End(g, 0);
        Assert.True(g.Gm(1).Tapped && lib.Tapped && watch.Tapped); Assert.False(far.Tapped);

        // Determined Charge dà Swift a un'unità appena entrata; Rage raddoppia l'Attacco; Emergency Plating dà Armor; Overdrive stappa e fa attaccare di nuovo
        g = New(RN, YN, "B2", "B5");
        Cast(g, 0, "r_jittery_coppersmith", dest: "B3");
        var cop = g.Units[2]; Assert.True(cop.Tapped);
        Cast(g, 0, "r_determined_charge", cop.Id); Assert.False(cop.Tapped); Assert.Equal(5, g.Attack(cop));
        Cast(g, 0, "r_rage", cop.Id); Assert.Equal(10, g.Attack(cop));
        Cast(g, 0, "r_emergency_plating", cop.Id); Assert.Equal(2, g.Armor(cop));
        g.Move(0, cop.Id, C("B4")); g.Pass(1);
        Assert.Equal(12, g.Gm(1).Damage); Assert.Equal(0, cop.Damage);    // Perilous 2 + 10; i 2 di Dalia fermati dall'Armor
        Cast(g, 0, "r_overdrive", cop.Id); Assert.False(cop.Tapped || cop.HasAttacked);
        g.Move(0, cop.Id, C("A4")); g.Pass(1);
        Assert.Equal(0, g.Winner);                                        // il secondo attacco chiude la partita

        // Motivational Effort: pesca 3, scarta 2 a scelta, 2 risorse all'inizio del prossimo turno
        g = New(RN, YN, "B2", "G7"); p = g.Players[0]; p.Hand.Clear(); int deck = p.Deck.Count;
        Cast(g, 0, "r_motivational_effort");
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(3, g.Pending.Cards.Count);
        Assert.Null(g.Choose(0, new List<int> { 0, 2 }));
        Assert.Single(p.Hand); Assert.Equal(deck - 3, p.Deck.Count); Assert.Equal(3, p.Discard.Count);   // le due scartate e la carta giocata
        g.Move(0, 0, C("B3")); g.Pass(1); End(g, 0); g.Move(1, 1, C("G6")); g.Pass(0); End(g, 1);
        Assert.Equal(2, p.Pool[Guild.Red]);

        // Scraps Trickfire: dagli scarti col Flashback (2 risorse rosse), poi esce dal gioco
        g = New(RN, YN, "B2", "B5"); p = g.Players[0];
        Cast(g, 0, "r_scraps_trickfire", 1); Assert.Equal(2, g.Gm(1).Damage);
        int i = p.Discard.IndexOf("r_scraps_trickfire"); p.Pool[Guild.Red] = 1;
        Assert.Contains("Flashback", g.WhyNotFlashback(0, i));
        Assert.Contains("non si può rigiocare", g.WhyNotFlashback(0, 99));
        p.Pool[Guild.Red] = 2;
        Assert.Null(g.Play(0, i, 1, flashback: true)); g.Pass(1);
        Assert.Equal(4, g.Gm(1).Damage); Assert.DoesNotContain("r_scraps_trickfire", p.Discard); Assert.Contains("r_scraps_trickfire", p.Exile);
    }

    [Fact]
    public void Azioni_gialle()
    {
        var g = New(YN, GN, "B2", "B5"); var p = g.Players[0]; var o = g.Players[1];
        // Pickpocketing: guarda la mano e sceglie la carta da far scartare
        o.Hand = new List<string> { "g_enlarge", "g_regrowth2" };
        Cast(g, 0, "y_pickpocketing");
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(0, g.Actor); Assert.Equal(o.Hand, g.Pending.Cards);
        Assert.Null(g.Choose(0, new List<int> { 1 }));
        Assert.Equal(new[] { "g_enlarge" }, o.Hand); Assert.Contains("g_regrowth2", o.Discard);

        // Steely Knife Backstab: distrugge un'unità non Guildmaster adiacente al proprio Guildmaster, che si stappa
        var guard = Put(g, 1, "g_outpost_guard", "C3"); g.Gm(0).Tapped = true; g.Gm(0).HasAttacked = true;
        Assert.Equal(new[] { guard.Id }, g.TargetsFor(0, g.Def("y_steely_knife_backstab")));
        Cast(g, 0, "y_steely_knife_backstab", guard.Id);
        Assert.False(guard.Placed); Assert.False(g.Gm(0).Tapped || g.Gm(0).HasAttacked);

        // Consuming Visions: X danni al proprio Guildmaster, pesca X+1
        int hand = p.Hand.Count;
        Cast(g, 0, "y_consuming_visions", x: 3);
        Assert.Equal(3, g.Gm(0).Damage); Assert.Equal(hand + 4, p.Hand.Count);
        p.Hand.Insert(0, "y_consuming_visions");
        Assert.Contains("almeno 1 Salute", g.Play(0, 0, x: 17));
        p.Hand.RemoveAt(0);

        // Obnoxious Volley: fino a 3 bersagli; chi aveva già veleno subisce il doppio dei segnalini che aveva
        var a = Put(g, 1, "g_outpost_guard", "A4"); var b = Put(g, 1, "g_hamlets_harvester", "C4"); a.Venom = 2;
        Cast(g, 0, "y_obnoxious_volley", a.Id, more: new List<int> { b.Id, 1 });
        Assert.Equal((3, 4), (a.Venom, a.Damage)); Assert.Equal((1, 0), (b.Venom, b.Damage)); Assert.Equal(1, g.Gm(1).Venom);

        // Taint: il bersaglio deve essere visto da un'altra propria unità, che ottiene Venomous
        var inf = Put(g, 0, "y_gutter_informant", "C2");
        p.Hand.Insert(0, "y_taint");
        Assert.Contains("vede il bersaglio", g.Play(0, 0, b.Id));
        Assert.Null(g.Play(0, 0, b.Id, more: new List<int> { inf.Id })); g.Pass(1);
        Assert.Equal(1, b.Damage); Assert.True(g.Has(inf, "venomous"));

        // Unexpected Comeback: un'unità dagli scarti torna in campo con 1 danno permanente
        p.Discard.Add("y_fogswamps_runner");
        Cast(g, 0, "y_unexpected_comeback", dest: "A3", x: p.Discard.Count - 1);
        var back = g.Units.Last();
        Assert.Equal("y_fogswamps_runner", back.CardId); Assert.Equal(3, g.MaxHealth(back)); Assert.True(back.Stealth); Assert.DoesNotContain("y_fogswamps_runner", p.Discard);

        // Invipoison: 1 danno, poi Swift, +4 movimento e +2 Attacco; Blinding Powder è un'istantanea da -2 Attacco
        Cast(g, 0, "y_invipoison", inf.Id);
        Assert.Equal(1, inf.Damage); Assert.Equal(3, g.Attack(inf)); Assert.Equal(7, g.MoveMax(inf)); Assert.True(g.Has(inf, "swift"));
        Assert.Equal(CardType.Instant, g.Def("y_blinding_powder").Type);
        Cast(g, 0, "y_blinding_powder", 1); Assert.Equal(0, g.Attack(g.Gm(1)));
    }

    [Fact]
    public void Azioni_verdi()
    {
        // Arrest the Advance: ogni unità nemica è spinta nella stessa direzione finché può, al massimo 4 caselle
        var g = New(GN, RN, "B2", "B5"); var p = g.Players[0];
        var e1 = Put(g, 1, "r_jittery_coppersmith", "B4"); var e2 = Put(g, 1, "r_slagplate_brute", "F8");
        Cast(g, 0, "g_arrest_the_advance", x: 0);                         // nord: B7 è la casella di un mostro, F8 è sul bordo
        Assert.Equal(C("B6"), g.Gm(1).Pos); Assert.Equal(C("B5"), e1.Pos); Assert.Equal(C("F8"), e2.Pos);
        Cast(g, 0, "g_arrest_the_advance", x: 4);                         // sud
        Assert.Equal(C("B3"), e1.Pos); Assert.Equal(C("B4"), g.Gm(1).Pos); Assert.Equal(C("F4"), e2.Pos);

        // Inspiring Faith: +2 Attacco a due proprie unità
        var hound = Put(g, 0, "g_hamlets_trailhound", "A2");
        Assert.Equal(4, g.MoveMax(hound));
        Cast(g, 0, "g_inspiring_faith", 0, more: new List<int> { hound.Id });
        Assert.Equal(4, g.Attack(g.Gm(0))); Assert.Equal(4, g.Attack(hound));

        // Call the Wildwind: cura 3 e stappa le proprie unità nel quadrato 3×3
        g.Gm(0).Damage = 5; hound.Damage = 1; hound.Tapped = true; hound.HasAttacked = true;
        Cast(g, 0, "g_call_the_wildwind", dest: "A2");
        Assert.Equal(2, g.Gm(0).Damage); Assert.Equal(0, hound.Damage); Assert.False(hound.Tapped || hound.HasAttacked);
        Assert.Equal(0, e1.Damage);

        // Enlarge +3/+3, Regrowth cura 3, Hunter's Net blocca il movimento
        Cast(g, 0, "g_enlarge", 0); Assert.Equal((7, 23), (g.Attack(g.Gm(0)), g.MaxHealth(g.Gm(0))));
        Cast(g, 0, "g_regrowth2", 0); Assert.Equal(0, g.Gm(0).Damage);
        Cast(g, 0, "g_hunters_net2", e1.Id); Assert.True(g.Rooted(e1));

        // Reinforcement Scales: oggetto su una propria unità, +3 Salute; va negli scarti insieme a lei
        Cast(g, 0, "g_reinforcement_scales", hound.Id);
        Assert.Equal(5, g.MaxHealth(hound)); Assert.Contains("g_reinforcement_scales", hound.Items); Assert.DoesNotContain("g_reinforcement_scales", p.Discard);
        g.DebugEdit("prova", x => hound.Damage = 9);
        Assert.True(hound.Dead); Assert.Contains("g_reinforcement_scales", p.Discard);

        // Chromatic Doubling: raddoppia le risorse già prodotte e non spese; le carte risorsa si tappano anche a mano
        g = New(GN, RN, "B2", "G7"); p = g.Players[0];
        for (int i = 0; i < 5; i++) p.Resources.Add(new Permanent { CardId = "res_green" });
        p.Hand = new List<string> { "g_chromatic_doubling" };
        for (int i = 0; i < 5; i++) Assert.Null(g.TapResource(0, i));
        Assert.NotNull(g.TapResource(0, 0)); Assert.NotNull(g.TapResource(1, 0));
        Assert.Equal(5, p.Pool[Guild.Green]);
        Assert.Null(g.Play(0, 0)); g.Pass(1);
        Assert.Equal(6, p.Pool[Guild.Green]);                             // 5 meno 2 di costo = 3, raddoppiate
        g.Move(0, 0, C("B3")); g.Pass(1); End(g, 0);
        Assert.Equal(0, p.Pool[Guild.Green]);                             // il pool si svuota a fine turno
    }

    [Fact]
    public void Azioni_blu()
    {
        var g = New(BN, RN, "B2", "B5"); var p = g.Players[0]; var o = g.Players[1];
        // Digging in the Tome: pesca 2, poi una carta della mano in cima o in fondo al mazzo
        p.Hand = new List<string> { "b_fireball" }; int deck = p.Deck.Count;
        Cast(g, 0, "b_digging_in_the_tome");
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(3, g.Pending.Cards.Count);
        Assert.Null(g.Choose(0, new List<int> { 0 }, bottom: true));
        Assert.Equal("b_fireball", p.Deck.Last()); Assert.Equal(deck - 1, p.Deck.Count); Assert.Equal(2, p.Hand.Count);

        // Dismissal e Imponent Recall rimandano in mano; Unexpected Reverse scambia due caselle
        var e1 = Put(g, 1, "r_jittery_coppersmith", "A4"); var e2 = Put(g, 1, "r_slagplate_brute", "B4"); var e3 = Put(g, 1, "r_foundry_grenadier", "C4");
        int oh = o.Hand.Count;
        Assert.DoesNotContain(1, g.TargetsFor(0, g.Def("b_dismissal")));
        Cast(g, 0, "b_dismissal", e3.Id); Assert.False(e3.Placed); Assert.Equal(oh + 1, o.Hand.Count);
        Cast(g, 0, "b_imponent_recall", dest: "A4", dest2: "B4"); Assert.False(e1.Placed || e2.Placed); Assert.Equal(oh + 3, o.Hand.Count);
        var watch = Put(g, 0, "b_towers_watch", "A3");
        Cast(g, 0, "b_unexpected_reverse", dest: "A3", dest2: "B5");
        Assert.Equal(C("B5"), watch.Pos); Assert.Equal(C("A3"), g.Gm(1).Pos);

        // Frost: non sul Guildmaster avversario; l'unità non muove e non attacca finché resta in gioco
        var e4 = Put(g, 1, "r_jittery_coppersmith", "C3");
        Assert.DoesNotContain(1, g.TargetsFor(0, g.Def("b_frost2")));
        Cast(g, 0, "b_frost2", e4.Id);
        g.Move(0, 0, C("B3")); g.Pass(1); End(g, 0);
        Assert.Contains("Frost", g.WhyNotMove(1, e4.Id));
        o.Hand.Clear();                                                   // le tre unità tornate in mano supererebbero il limite di mano
        g.Move(1, 1, C("A4")); g.Pass(0); Assert.Null(End(g, 1)); g.Move(0, 0, C("B2")); g.Pass(1); Assert.Null(End(g, 0));
        Assert.Contains("Frost", g.WhyNotMove(1, e4.Id));                  // dura finché resta in gioco

        // Time Conundrum: solo come prima azione giocata nel turno
        g = New(BN, RN, "B2", "G7"); p = g.Players[0];
        for (int i = 0; i < 6; i++) p.Resources.Add(new Permanent { CardId = "res_blue" });
        p.Hand = new List<string> { "b_time_conundrum", "b_digging_in_the_tome" };
        g.Move(0, 0, C("B3")); g.Pass(1);                                 // prima si può fare altro
        Assert.Null(g.WhyNotPlay(0, 0));
        Assert.Null(g.Play(0, 1)); g.Pass(1); Assert.Null(g.Choose(0, new List<int> { 1 }));
        Assert.Contains("prima azione", g.WhyNotPlay(0, 0));
        // tappa le risorse tranne due e dà un turno extra
        g = New(BN, RN, "B2", "G7"); p = g.Players[0];
        for (int i = 0; i < 6; i++) p.Resources.Add(new Permanent { CardId = "res_blue" });
        p.Hand = new List<string> { "b_time_conundrum" };
        Assert.Null(g.Play(0, 0)); g.Pass(1);
        Assert.Equal(2, g.AvailableTotal(0));
        g.Move(0, 0, C("B3")); g.Pass(1); End(g, 0);
        Assert.Equal((0, 2), (g.Active, g.Turn)); Assert.Equal(6, g.AvailableTotal(0));
        g.Move(0, 0, C("B2")); g.Pass(1); End(g, 0);
        Assert.Equal(1, g.Active);

        // Countermove: neutralizza l'azione o l'unità che l'avversario sta giocando
        g = New(BN, RN, "B2", "B5", first: 1); p = g.Players[0]; o = g.Players[1];
        p.Hand = new List<string> { "b_countermove", "b_countermove", "b_countermove" }; p.Pool[Guild.Blue] = 6;
        o.Hand = new List<string> { "r_pocket_bomb", "r_jittery_coppersmith" }; o.Pool[Guild.Red] = 3;
        Assert.Null(g.Play(1, 0, 0));
        Assert.Null(g.Play(0, 0)); g.Pass(1);
        Assert.Equal(0, g.Gm(0).Damage); Assert.Contains("r_pocket_bomb", o.Discard); Assert.Empty(g.Stack); Assert.Equal(Phase.Main, g.Phase);
        Assert.Null(g.Play(1, 0, -1, C("G7")));
        Assert.Null(g.Play(0, 0)); g.Pass(1);
        Assert.Equal(2, g.Units.Count); Assert.Contains("r_jittery_coppersmith", o.Discard);
        g.Move(1, 1, C("B4"));
        Assert.Contains("pila", g.WhyNotPlay(0, 0));                       // un movimento non si neutralizza

        // Fireball costa 10
        g = New(BN, RN, "B2", "B5"); p = g.Players[0];
        p.Hand = new List<string> { "b_fireball" }; p.Pool[Guild.Blue] = 9;
        Assert.Contains("Risorse insufficienti", g.WhyNotPlay(0, 0));
        p.Pool[Guild.Blue] = 10; Assert.Null(g.Play(0, 0, 1)); g.Pass(1);
        Assert.Equal(0, g.Winner);
    }

    [Fact]
    public void Mazzi_da_60_carte_con_mano_da_7()
    {
        // basta cambiare due numeri del preset; i mazzi ottimizzati (o quelli fatti nella pagina dei mazzi) arrivano a 60
        var p = Json.Clone(R.PresetById("P02")); p.Numbers["handStart"] = 7; p.Numbers["deckMin"] = 60;
        var d0 = R.OptimizedDeck("gm_fiaran", p); var d1 = R.OptimizedDeck("gm_nebros", p);
        Assert.Equal(60, d0.Cards.Sum(e => e.Count)); Assert.Equal(60, d1.Cards.Sum(e => e.Count));
        Assert.Empty(R.Validate(p, d0, d1));
        Assert.NotEmpty(R.ValidateDeck(R.Deck(RN), p));                   // con minimo 60 un mazzo da 26 non è più valido
        var g = R.NewGame(p, d0, d1, 5);
        Assert.All(g.Players, pl => Assert.Equal((7, 53), (pl.Hand.Count, pl.Deck.Count)));
        Bot.Play(g, 5);
        Assert.Equal(Phase.Over, g.Phase);
        Assert.Equal("nuovo", R.PresetById("P04").C("monsterNext"));      // deciso il 28 nov 2026: un mostro sconfitto è rimpiazzato dal prossimo del mazzo
    }

    [Fact]
    public void Mazzi_dell_utente_nuovi_modificati_ed_eliminati()
    {
        var tmp = Path.Combine(Path.GetTempPath(), "guilds_test_" + Guid.NewGuid().ToString("N"));
        var repo = Repo.Load(FindRoot()); repo.Root = tmp; var p = repo.PresetById("P02");
        var d = repo.NewDeck("gm_senya");
        Assert.Equal("gm_senya", d.Guildmaster); Assert.Empty(d.Cards); Assert.Contains("-mio", d.Id); Assert.Null(repo.Deck(d.Id));
        repo.Fill(d, p);
        Assert.Empty(repo.ValidateDeck(d, p)); Assert.Equal(25, d.Cards.Sum(e => e.Count));
        repo.SaveDeck(d);
        Assert.True(repo.IsUserDeck(d)); Assert.False(repo.IsUserDeck(repo.Deck(GN)));
        Assert.NotEqual(d.Id, repo.NewDeck("gm_senya").Id);               // il prossimo mazzo nuovo non sovrascrive quello salvato
        Assert.Contains("base", repo.DeleteDeck(repo.Deck(GN)));         // i mazzi di base non si eliminano
        Assert.Null(repo.DeleteDeck(d)); Assert.Null(repo.Deck(d.Id)); Assert.False(File.Exists(Path.Combine(tmp, "decks", "user", d.Id + ".json")));
        Directory.Delete(tmp, true);
    }

    [Fact]
    public void Mazzi_con_carte_di_ogni_gilda_solo_con_la_regola_di_test()
    {
        var p = Json.Clone(R.PresetById("P02")); var d = Json.Clone(R.Deck(RN));
        d.Cards.Add(new DeckEntry { Card = "b_towers_watch", Count = 2 }); d.Cards.Add(new DeckEntry { Card = "res_blue", Count = 4 });
        Assert.Equal(2, R.ValidateDeck(d, p).Count(e => e.Contains("non è della gilda")));   // di base no (H16)
        p.Choices["deckGuilds"] = "tutte";
        Assert.Empty(R.ValidateDeck(d, p));
        Assert.Equal(Phase.Over, Bot.Play(R.NewGame(p, d, R.Deck(GN), 3), 3).Phase);
        // un Guildmaster rosso paga una carta blu solo con una risorsa blu
        Game g; int seed = 1; do g = R.NewGame(p, d, R.Deck(GN), seed++); while (g.FirstPlayer != 0);
        while (g.Phase == Phase.Mulligan) Assert.Null(g.Mulligan(g.Actor, new List<int>()));
        while (g.Phase == Phase.Setup) Assert.Null(g.ChooseStart(g.Actor, g.StartOptions(g.Actor)[0]));
        var pl = g.Players[0]; pl.Hand = new List<string> { "b_towers_watch" }; pl.Pool[Guild.Red] = 9;
        Assert.Contains("Risorse insufficienti", g.WhyNotPlay(0, 0));
        pl.Pool[Guild.Blue] = 1; Assert.Null(g.WhyNotPlay(0, 0));
    }

    [Fact]
    public void Carte_neutre_in_ogni_mazzo_Lane_Runner_anelli_e_Onyx_lotus()
    {
        // stanno in ogni mazzo senza la regola di test «carte di ogni gilda», e costano solo risorse generiche
        var p = Json.Clone(R.PresetById("P02")); p.Choices["mandatoryMove"] = "no"; var d = Json.Clone(R.Deck(GN));
        foreach (var id in new[] { "n_lane_runner", "n_onyx_lotus", "n_ring_red", "n_ring_blue" }) d.Cards.Add(new DeckEntry { Card = id, Count = 2 });
        Assert.Empty(R.ValidateDeck(d, p));
        Assert.Equal(Phase.Over, Bot.Play(R.NewGame(p, d, d, 4), 4).Phase);
        Game g; int seed = 1; do g = R.NewGame(p, d, R.Deck(RN), seed++); while (g.FirstPlayer != 0);
        while (g.Phase == Phase.Mulligan) Assert.Null(g.Mulligan(g.Actor, new List<int>()));
        while (g.Phase == Phase.Setup) Assert.Null(g.ChooseStart(g.Actor, g.StartOptions(g.Actor)[0]));
        var pl = g.Players[0];

        // Lane Runner: costa 1 generica, entrando aggiunge 1 risorsa generica, che non paga la parte colorata di un costo
        pl.Hand = new List<string> { "n_lane_runner", "g_enlarge" }; pl.Pool[Guild.Green] = 1;
        Assert.Null(g.Play(0, 0, -1, g.SummonCells(0, g.Def("n_lane_runner"))[0])); Assert.Null(g.Pass(1));
        var runner = g.Units.Last();
        Assert.Equal((0, 1), (pl.Pool[Guild.Green], pl.Pool[Guild.Neutral]));
        pl.Pool[Guild.Neutral] = 5; Assert.Contains("Risorse insufficienti", g.WhyNotPlay(0, 0));   // Enlarge chiede 1 verde: le generiche non bastano
        pl.Pool[Guild.Green] = 1; Assert.Null(g.WhyNotPlay(0, 0));
        pl.Pool[Guild.Green] = 0; pl.Pool[Guild.Neutral] = 0;

        // anello (deciso il 29 nov 2026): è assegnato al Guildmaster, è Unique, e dà una risorsa del suo colore a un Guildmaster di un'altra gilda
        pl.Hand = new List<string> { "n_ring_red", "n_ring_red", "n_ring_blue" };
        Assert.Null(g.Play(0, 0)); Assert.Null(g.Pass(1));
        Assert.Empty(pl.Resources); Assert.Equal(new[] { "n_ring_red" }, g.Gm(0).Items); Assert.Empty(g.Gm(0).Mods);
        Assert.Contains("Unique", g.WhyNotPlay(0, 0));                      // il secondo anello rosso no; quello blu sì
        Assert.Null(g.Play(0, 1)); Assert.Null(g.Pass(1));
        Assert.Equal((1, 1), (g.Available(0, Guild.Red), g.Available(0, Guild.Blue)));
        Assert.True(g.CanPay(0, g.Def("r_pocket_bomb")));                   // una carta rossa da 1: si paga tappando l'anello
        pl.Hand = new List<string> { "g_enlarge" }; pl.Pool[Guild.Green] = 1;       // Enlarge costa 1 verde + 1 generica: la generica la paga un anello, tappandosi da solo
        Assert.Null(g.Play(0, 0, 0)); Assert.Null(g.Pass(1));
        Assert.Equal(new[] { "n_ring_red" }, pl.TappedItems); Assert.Equal(0, g.Available(0, Guild.Red));
        Assert.NotNull(g.TapRing(0, "n_ring_red"));                          // già tappato
        Assert.Null(g.TapRing(0, "n_ring_blue")); Assert.Equal(1, pl.Pool[Guild.Blue]); Assert.False(g.Gm(0).Tapped);   // si tappa l'anello, non il Guildmaster

        // Lane Runner distrutto torna in mano (la sconfitta si controlla alla prossima risoluzione)
        runner.Damage = 9; pl.Hand = new List<string> { "n_onyx_lotus" };
        Assert.Null(g.Play(0, 0)); Assert.Null(g.Pass(1));
        Assert.False(runner.Placed); Assert.Contains("n_lane_runner", pl.Hand); Assert.DoesNotContain("n_lane_runner", pl.Discard);

        // Onyx lotus: non si conta fra le risorse; tap e sacrificio, poi il giocatore sceglie i tre colori
        Assert.Single(pl.Resources); int before = g.AvailableTotal(0);
        Assert.Null(g.TapResource(0, 0));
        Assert.Equal(Phase.Choice, g.Phase); Assert.Equal(12, g.Pending.Cards.Count);
        Assert.NotNull(g.Choose(0, new List<int> { 0, 1 }));                // ne servono tre
        var pick = new List<int> { 0, 1, g.Pending.Cards.IndexOf("res_blue") };
        Assert.Null(g.Choose(0, pick));
        Assert.Equal(Phase.Main, g.Phase); Assert.Empty(pl.Resources); Assert.Contains("n_onyx_lotus", pl.Discard);
        Assert.Equal((2, 2, before + 3), (pl.Pool[Guild.Green], pl.Pool[Guild.Blue], g.AvailableTotal(0)));
        // all'inizio del proprio turno gli anelli si stappano; il pool si è svuotato a fine turno
        Assert.Equal(2, pl.TappedItems.Count);
        Assert.Null(g.EndTurn(0)); g.Pass(1); Assert.Null(g.EndTurn(1)); g.Pass(0);
        Assert.Equal(0, g.Active); Assert.Empty(pl.TappedItems); Assert.Equal(2, g.AvailableTotal(0));
    }

    // ---------- partite complete coi mazzi nuovi: il giocatore automatico usa carte, abilità e scelte senza bloccarsi ----------
    [Theory]
    [InlineData("P02", RN, GN)]
    [InlineData("P02", BN, YN)]
    [InlineData("P02a", YN, RN)]
    [InlineData("P02b", GN, BN)]
    [InlineData("P02c", RN, YN)]
    [InlineData("P03", GN, YN)]
    [InlineData("P03b", BN, RN)]
    public void Partita_completa_simulata_coi_mazzi_nuovi(string preset, string d0, string d1)
    {
        foreach (int seed in new[] { 20261128, 7, 99 })
        {
            Game Run() => Bot.Play(R.NewGame(R.PresetById(preset), R.Deck(d0), R.Deck(d1), seed), seed);
            var g = Run();
            Assert.Equal(Phase.Over, g.Phase);
            Assert.InRange(g.Turn, 4, 120);
            Assert.Equal(g.Log.Select(l => l.Text), Run().Log.Select(l => l.Text));   // stesso seed, stessa partita
            var copy = Json.Clone(g);                                                 // lo stato si salva e si ricarica
            Assert.Equal(g.Units.Count, copy.Units.Count);
        }
    }
}
