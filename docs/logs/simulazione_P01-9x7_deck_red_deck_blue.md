# Resoconto partita — Guilds prototipo

- Versione prototipo: 0.16.0 (M5)
- Preset: P01-9x7 — Duello dei Guildmaster — mappa 9x7 (clone di P01) — TEST PARZIALE
- Mappa: mappa_9x7 (originale)
- Simbolo gilda gialla: stivale
- Token delle altre unità: generico
- Tema visivo: semplice
- Seed: 20261114
- Inizio: 2026-11-14 10:00:00 — durata: 20.0 minuti
- Turni: 8 — primo giocatore: G2
- Vincitore: G1 — Nebros Clearmind è stato sconfitto (F1-54)
- Interventi di debug: 0

## Parametri del preset

- Posizione iniziale (conflitto C1): S-B
- Linea di vista (conflitto C2): LOS-G
- Linea di tiro: come si traccia la retta: angoli
- Segnalini veleno: resta
- Unità sulla board (conflitto C13): eroe
- Dove si evocano gli alleati: territorio
- Alleati appena evocati: si
- Evocare un alleato con lo stesso nome di uno già in campo: nuova
- Miniature massime per giocatore, Guildmaster incluso (F2-01): 5
- Vita delle unità non Guildmaster: persistente
- Assalto: no
- Profilo d'attacco: singolo
- Come si muovono le pedine: passi
- Con i ruoli degli scacchi il Guildmaster muove come: king
- Movimento obbligatorio ogni turno: si
- Restare fermi vale come mossa?: no
- Attacco senza movimento: no
- Se obbligatorio, con più unità: OBB-A
- Carta risorsa appena giocata: pronta
- Abilità proprie dei Guildmaster: si
- Come ci si sposta in risposta: SCH-SCARTO
- Quando ci si può spostare in risposta: si
- Combattimento automatico se un'unità cambia casella in risposta: RIC-ANNULLA
- Mazzo esaurito: perde
- Mulligan iniziale: iniziale
- Contatto per il corpo a corpo (ipotesi H11): 8
- Token delle altre unità: generico
- Simbolo gilda gialla (presentazione): stivale
- Torre propria: cura chi entra: no
- X = cura all'ingresso: 1
- Torre propria: cura a inizio turno: no
- X = cura a inizio turno: 1
- Torre nemica: danno a chi entra: no
- X = danno all'ingresso: 1
- Torre nemica: danno a inizio turno: no
- X = danno a inizio turno: 1
- Torre con punti vita: no
- X = punti vita della Torre: 5
- Vittoria distruggendo la Torre: no
- Mostri (caselle M): inerti
- Vita dei mostri: persistente
- Quando un mostro è sconfitto: nuovo
- Mostro della cura (sconfitto: il Guildmaster di chi lo sconfigge si cura) — carte nel mazzo dei mostri: 4
- Mostro «cura»: punti vita: 4
- Mostro «cura»: danno restituito a chi è a contatto: 1
- Mostro «cura»: beneficio = punti Salute curati al Guildmaster di chi lo sconfigge: 3
- Mostro dell'attacco (sconfitto: quel Guildmaster ottiene Attacco permanente) — carte nel mazzo dei mostri: 3
- Mostro «attacco»: punti vita: 4
- Mostro «attacco»: danno restituito a chi è a contatto: 1
- Mostro «attacco»: beneficio = Attacco permanente dato al Guildmaster di chi lo sconfigge: 1
- Mostro della pesca (sconfitto: quel giocatore pesca) — carte nel mazzo dei mostri: 3
- Mostro «pesca»: punti vita: 4
- Mostro «pesca»: danno restituito a chi è a contatto: 1
- Mostro «pesca»: beneficio = carte pescate da chi lo sconfigge: 1
- Vittoria con N mostri sconfitti (0 = spenta; F3-08): 0
- Modello delle risorse (conflitto C9): carte
- X = risorse fuori dal mazzo (fisse, o massimo delle crescenti): 3
- Risorsa base del Guildmaster: no
- Edifici: no
- X = punti Struttura di un edificio: 2
- Mano iniziale: 5
- Limite di mano a fine turno: 7
- Carte pescate a turno: 1
- Il primo giocatore salta la prima pesca (1 = sì): 1
- Carte risorsa giocabili a turno (H1): 1
- Movimento massimo base (minimo sempre 1, F3-04): 3
- Carte minime nel mazzo: 25
- Copie massime per carta (risorse escluse, H14): 4
- Gilde delle carte nel mazzo: gilda

## Mazzi e carte (pescate / giocate)

### G1: Mazzo rosso di prova (Artificers) (deck_red v1) — Fiaran Rushblood gm_fiaran@v1, Salute finale 14/20

Abilità del Guildmaster usata 4 volte.

| Carta | Versione | Nel mazzo | Pescate | Giocate |
|---|---|---|---|---|
| Essenza rossa | res_red@v1 | 9 | 4 | 3 |
| Thermal Surge (test) | r_thermal_surge@v1 | 4 | 2 | 1 |
| Furia della Fucina (test) | r_fury@v1 | 4 | 1 | 1 |
| Rincorsa (test) | r_rush@v1 | 4 | 2 | 2 |
| Flame Gauntlet (test) | r_flame_gauntlet@v1 | 4 | 0 | 0 |

### G2: Mazzo blu di prova (Wizards) (deck_blue v1) — Nebros Clearmind gm_nebros@v1, Salute finale -1/20

Abilità del Guildmaster usata 3 volte.

| Carta | Versione | Nel mazzo | Pescate | Giocate |
|---|---|---|---|---|
| Essenza blu | res_blue@v1 | 9 | 3 | 3 |
| Blink Step (test) | b_blink_step@v1 | 4 | 1 | 1 |
| Dardo arcano (test) | b_arcane_dart@v1 | 4 | 2 | 0 |
| Gelo (test) | b_frost@v1 | 4 | 1 | 1 |
| Runic Staff (test) | b_runic_staff@v1 | 4 | 1 | 1 |

## Automazioni e tracciamento (da valutare per il tavolo)

- setup: 1 passaggi automatici
- turn: 8 passaggi automatici
- draw: 8 passaggi automatici
- combat: 11 passaggi automatici
- end: 1 passaggi automatici

## Interventi di debug

Nessuno.

## Note del tester

nota di prova

## Eventi

- T0 [auto] Partita iniziata. Preset P01-9x7, mappa mappa_9x7, seed 20261114. Primo giocatore sorteggiato: G2.
- T0 G2 tiene la mano.
- T0 G1 tiene la mano.
- T0 Nebros Clearmind parte in H9.
- T0 Fiaran Rushblood parte in B2.
- T1 [auto] — Turno 1: G2. Le sue unità e le sue 0 carte risorsa si stappano.
- T1 [auto] Il primo giocatore salta la prima pesca (F1-52).
- T1 G2 gioca Essenza blu (entra pronta).
- T1 Nebros Clearmind si tappa e muove: H9 → G8 → F7 → G6.
- T1 G1 passa.
- T1 [auto] Nessun combattimento: nessun nemico in linea di vista di Nebros Clearmind.
- T1 G2 dichiara la fine del turno: finestra di risposta di fine turno.
- T1 G1 passa.
- T1 G2 termina il turno. Risorse non spese perse (F1-45).
- T2 [auto] — Turno 2: G1. Le sue unità e le sue 0 carte risorsa si stappano.
- T2 [auto] G1 pesca una carta.
- T2 G1 gioca Essenza rossa (entra pronta).
- T2 Fiaran Rushblood usa la sua abilità verso G5 (costo [Bomba]).
- T2 G2 passa.
- T2 Bomba di Fiaran: Croce su G5, 2 danni a Nebros Clearmind (Salute 18/20).
- T2 Fiaran Rushblood si tappa e muove: B2 → C3 → D4.
- T2 G2 passa.
- T2 [auto] Nessun combattimento: nessun nemico a contatto di Fiaran Rushblood.
- T2 G1 dichiara la fine del turno: finestra di risposta di fine turno.
- T2 G2 passa.
- T2 G1 termina il turno. Risorse non spese perse (F1-45).
- T3 [auto] — Turno 3: G2. Le sue unità e le sue 1 carte risorsa si stappano.
- T3 [auto] G2 pesca una carta.
- T3 G2 gioca Essenza blu (entra pronta).
- T3 G2 gioca Blink Step (test) su Nebros Clearmind verso I7 (costo 1[Fiamma]).
- T3 G1 passa.
- T3 Blink Step (test): Nebros Clearmind è spostato da G6 a I7.
- T3 Nebros Clearmind si tappa e muove: I7 → H6 → G5 → F4.
- T3 G1 passa.
- T3 [auto] Nessun combattimento: nessun nemico in linea di vista di Nebros Clearmind.
- T3 G2 dichiara la fine del turno: finestra di risposta di fine turno.
- T3 G1 passa.
- T3 G2 termina il turno. Risorse non spese perse (F1-45).
- T4 [auto] — Turno 4: G1. Le sue unità e le sue 1 carte risorsa si stappano.
- T4 [auto] G1 pesca una carta.
- T4 Fiaran Rushblood usa la sua abilità verso F3 (costo [Bomba]).
- T4 G2 passa.
- T4 Bomba di Fiaran: Croce su F3, 2 danni a Nebros Clearmind (Salute 16/20).
- T4 G1 gioca Essenza rossa (entra pronta).
- T4 G1 gioca Rincorsa (test) su Fiaran Rushblood (costo [Bomba]).
- T4 G2 passa.
- T4 Rincorsa (test): Fiaran Rushblood +2 move fino alla fine del turno 4.
- T4 Fiaran Rushblood si tappa e muove: D4 → E3 → F3 → G4 → G5.
- T4 G2 passa.
- T4 [auto] Combattimento automatico: Fiaran Rushblood (melee) infligge 2 a Nebros Clearmind (Salute 14/20).
- T4 [auto] Nebros Clearmind non restituisce danni (difensore a distanza, F1-33).
- T4 G1 dichiara la fine del turno: finestra di risposta di fine turno.
- T4 G2 passa.
- T4 G1 termina il turno. Risorse non spese perse (F1-45).
- T5 [auto] — Turno 5: G2. Le sue unità e le sue 2 carte risorsa si stappano.
- T5 [auto] G2 pesca una carta.
- T5 Nebros Clearmind usa la sua abilità su Fiaran Rushblood verso I6 (costo [Fiamma]).
- T5 G1 passa.
- T5 Fiamma di Nebros: Fiaran Rushblood è spostato da G5 a I6.
- T5 G2 gioca Gelo (test) su Fiaran Rushblood (costo [Fiamma]).
- T5 G1 passa.
- T5 Gelo (test): Fiaran Rushblood -2 move fino alla fine del turno 6.
- T5 G2 gioca Essenza blu (entra pronta).
- T5 Nebros Clearmind si tappa e muove: F4 → G4 → H4 → I5.
- T5 G1 passa.
- T5 [auto] Combattimento automatico: Nebros Clearmind (ranged) infligge 2 a Fiaran Rushblood (Salute 18/20).
- T5 [auto] Fiaran Rushblood restituisce 2 a Nebros Clearmind (Salute 12/20).
- T5 G2 dichiara la fine del turno: finestra di risposta di fine turno.
- T5 G1 passa.
- T5 G2 termina il turno. Risorse non spese perse (F1-45).
- T6 [auto] — Turno 6: G1. Le sue unità e le sue 2 carte risorsa si stappano.
- T6 [auto] G1 pesca una carta.
- T6 Fiaran Rushblood usa la sua abilità verso H5 (costo [Bomba]).
- T6 Nebros Clearmind usa la sua abilità su Fiaran Rushblood verso H5 (costo [Fiamma]).
- T6 G1 gioca Furia della Fucina (test) su Fiaran Rushblood (costo [Bomba]).
- T6 G2 passa.
- T6 Furia della Fucina (test): Fiaran Rushblood +2 attack fino alla fine del turno 6.
- T6 G1 passa.
- T6 Fiamma di Nebros: Fiaran Rushblood è spostato da I6 a H5.
- T6 G2 passa.
- T6 Bomba di Fiaran: Croce su H5, 2 danni a Fiaran Rushblood (Salute 16/20), Nebros Clearmind (Salute 10/20).
- T6 G1 gioca Essenza rossa (entra pronta).
- T6 G1 gioca Rincorsa (test) su Fiaran Rushblood (costo [Bomba]).
- T6 G2 passa.
- T6 Rincorsa (test): Fiaran Rushblood +2 move fino alla fine del turno 6.
- T6 Fiaran Rushblood si tappa e muove: H5 → H6.
- T6 G2 passa.
- T6 [auto] Combattimento automatico: Fiaran Rushblood (melee) infligge 4 a Nebros Clearmind (Salute 6/20).
- T6 [auto] Nebros Clearmind non restituisce danni (difensore a distanza, F1-33).
- T6 G1 dichiara la fine del turno: finestra di risposta di fine turno.
- T6 G2 passa.
- T6 G1 termina il turno. Risorse non spese perse (F1-45).
- T7 [auto] — Turno 7: G2. Le sue unità e le sue 3 carte risorsa si stappano.
- T7 [auto] G2 pesca una carta.
- T7 Nebros Clearmind usa la sua abilità su Fiaran Rushblood verso G7 (costo [Fiamma]).
- T7 G1 passa.
- T7 Fiamma di Nebros: Fiaran Rushblood è spostato da H6 a G7.
- T7 G2 gioca Runic Staff (test) (costo 1[Fiamma]).
- T7 G1 passa.
- T7 Runic Staff (test) è assegnato a Nebros Clearmind.
- T7 Nebros Clearmind si tappa e muove: I5 → H5 → G6.
- T7 G1 passa.
- T7 [auto] Combattimento automatico: Nebros Clearmind (ranged) infligge 2 a Fiaran Rushblood (Salute 14/20).
- T7 [auto] Fiaran Rushblood restituisce 2 a Nebros Clearmind (Salute 4/20).
- T7 G2 dichiara la fine del turno: finestra di risposta di fine turno.
- T7 G1 passa.
- T7 G2 termina il turno. Risorse non spese perse (F1-45).
- T8 [auto] — Turno 8: G1. Le sue unità e le sue 3 carte risorsa si stappano.
- T8 [auto] G1 pesca una carta.
- T8 Fiaran Rushblood usa la sua abilità verso H6 (costo [Bomba]).
- T8 G2 passa.
- T8 Bomba di Fiaran: Croce su H6, 2 danni a Nebros Clearmind (Salute 2/20).
- T8 G1 gioca Thermal Surge (test) su Nebros Clearmind (costo 1[Bomba]).
- T8 G2 passa.
- T8 Thermal Surge (test): 3 danni a Nebros Clearmind (Salute -1/20).
- T8 [auto] Fine partita: vince G1. Nebros Clearmind è stato sconfitto (F1-54).

## Configurazione completa (copia)

```json
{
  "id": "P01-9x7",
  "name": "Duello dei Guildmaster — mappa 9x7",
  "basedOn": "P01",
  "description": "Come P01, sulla mappa 9x7 + 2.",
  "featureSet": "P01",
  "map": "mappa_9x7",
  "theme": "semplice",
  "partial": true,
  "builtIn": true,
  "choices": {},
  "numbers": {},
  "hypotheses": [
    "H1 Carte risorsa: una per turno; restano in gioco sul tavolo; si TAPPANO per pagare 1 risorsa del loro colore e si stappano all'inizio del proprio turno. Entrano stappate e producono subito (deciso il 14 nov; parametro per provarle tappate). Quelle rimaste pronte servono per istantanee e abilità nel turno avversario. 9 per mazzo.",
    "H2 Le carte risorsa non sono unità, non passano dalla pila e non possono essere attaccate.",
    "H3 20 PV a tutti e quattro i Guildmaster (le quattro carte spoiler riportano 20).",
    "H4 Lo spostamento in risposta (con scarto o con tap) usa il movimento normale dell'unità. Con lo scarto l'unità non si tappa e non conta come movimento obbligatorio.",
    "H26 Torre con punti vita: si colpisce col combattimento automatico (danno = Attacco) se non c'è un'unità nemica da colpire ed è a contatto o in linea di tiro; non restituisce danni. Per le caselle della Torre conta la casella d'arrivo, non quelle attraversate.",
    "H24 «Attacco» = un movimento nemico che porterebbe al combattimento automatico contro quell'unità, oppure una carta o un'abilità nemica che le infliggerebbe danni.",
    "H6 Il difensore in mischia restituisce danno solo se adiacente all'attaccante.",
    "H8 Una finestra di risposta dopo ogni movimento e ogni carta: risponde l'avversario; quando chi ha la priorità passa, si risolve la cima della pila. Uno spostamento in risposta non apre un secondo combattimento.",
    "H9 Si perde nel momento in cui si deve pescare da un mazzo vuoto.",
    "H11 Contatto in mischia anche in diagonale (parametro).",
    "H12 La Torre inerte blocca movimento e linea di vista come un muro.",
    "H13 La casella mostro è highground con un ostacolo inerte (mostri rinviati).",
    "H14 Le carte risorsa non contano per il limite di copie.",
    "H15 L'obbligo di movimento è soddisfatto solo dal movimento col tap; decade se il Guildmaster è tappato, sotto Root o senza caselle raggiungibili.",
    "H16 Un mazzo contiene solo carte della gilda del suo Guildmaster.",
    "H17 Root e i malus «fino al prossimo turno» durano fino alla fine del primo turno del proprietario del bersaglio che termina dopo la risoluzione.",
    "H18 Il percorso del movimento è il più breve, calcolato dal programma e scritto nel registro; nessuna regola di P01 dipende dal percorso.",
    "H19 Entrare, uscire o muoversi sull'highground non costa nulla e non dà bonus.",
    "H20 Mulligan iniziale (chiesto il 14 nov): una volta per giocatore, prima di scegliere la partenza; le carte scelte vanno in fondo al mazzo e se ne pescano altrettante meno una (procedura di BL-48, da confermare).",
    "H21 Croce (abilità di Fiaran): la casella scelta più le 4 adiacenti in orizzontale e verticale; colpisce tutte le unità, anche le proprie. La forma non è scritta nelle fonti lette.",
    "H22 Abilità dei Guildmaster: costano 1 risorsa della gilda, non tappano il Guildmaster, una volta per turno (anche in quello avversario), si usano come un'istantanea (esempio di Nebros nel documento fase 2) e passano dalla pila.",
    "H23 Senya: il nemico deve essere in linea di vista; l'unità amica curata è il suo Guildmaster (non ci sono altre unità).",
    "H10 Doppio profilo (N-05): adiacente si usa il valore in mischia, altrimenti quello a distanza. Il secondo profilo dei Guildmaster vale 1 (valore ipotizzato).",
    "H27 Territori: il territorio di un giocatore sono le caselle normali collegate alle partenze accanto alla sua Torre senza passare da muri o highground; ogni blocco di highground è una zona condivisa. La mappa non li definisce (D23). Servono per l'evocazione e per la linea di vista a zone.",
    "H28 Assalto (N-03): può dichiararlo qualsiasi unità, anche a distanza; l'unità si ferma accanto e gli scambi sono simultanei; chi vince occupa la casella; se muoiono entrambe resta vuota; se nessuna può fare danno si interrompe. Contro i Guildmaster solo con la variante «tutti».",
    "H29 Scacchi: Pedone = una casella in orizzontale o verticale; non si attraversano le unità (il Cavallo salta); i bonus al movimento non valgono; il ruolo dell'alleato è scritto sulla carta.",
    "H30 Edifici: sono le carte risorsa in gioco; si colpiscono senza linea di vista con carte e abilità che fanno solo danni; a 0 punti Struttura vanno negli scarti.",
    "H31 Mostri: stanno sulle caselle M; si colpiscono col combattimento automatico solo se non c'è un'unità nemica o una Torre da colpire; restituiscono danno solo a chi è a contatto; sconfitti restano come ostacolo; il beneficio è un'ipotesi fra tre.",
    "H32 Alleati: entrano dalla pila come le azioni normali; alla morte la carta va negli scarti; gli oggetti e le abilità restano del Guildmaster; le carte vedono dal Guildmaster. Con più nemici a portata sceglie chi attacca, altrimenti il primo in ordine (Guildmaster per primo).",
    "ND Veleno (F1-65): le fonti non dicono come si toglie un segnalino: per ora non si toglie mai (D31).",
    "ND Entrambi i Guildmaster sconfitti nello stesso scambio: esito non definito (D21); la partita finisce senza vincitore."
  ],
  "limits": [
    "Test parziale: sottoinsieme delle feature dell'inventario. Non è il regolamento definitivo.",
    "Alleati, Assalto, scacchi, mostri, edifici, risorse fuori dal mazzo e linea di vista a zone esistono solo come varianti, quasi tutte basate su ipotesi (H27–H32). Jungle senza regole: le mappe non hanno caselle Jungle.",
    "Zone personali non definite nella mappa (foglio Zone: «da definire»): i territori sono ricavati per ipotesi (H27). Il divieto di F1-38 fra le zone di evocazione non è applicato.",
    "Il foglio Note dell'Excel descrive una disposizione diversa dalle celle dei fogli Mappa: usate le celle (Torri in A1 e H8, non H1 e A8 come in F4b-11)."
  ],
  "deferred": [
    "Token per ruolo o per gilda; assegnazione libera dei pezzi degli scacchi (nota di F4C-01)",
    "Jungle con regole proprie; reazione dei mostri coi dadi (F4A-16)",
    "Torre da conquistare (F4C-05/06), danno della Torre a raggio (F3-14)",
    "Edifici come supporto per altre carte, mazzo strutture (F2-08, F4A-03, CS-05..09)",
    "Punti azione e moneta (F4A-04..15, F2-16)",
    "Parole chiave: Armor, Flying, Taunt, Unique",
    "Aree d'effetto diverse dalla Croce (F1-39/40)",
    "Magie continuative, esilio, ricerca nel mazzo, dadi",
    "Scelta manuale del percorso (H18): nessuna regola dipende dal percorso"
  ]
}
```
