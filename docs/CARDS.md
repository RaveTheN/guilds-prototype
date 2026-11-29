# Catalogo delle carte — Guilds prototipo

Generato da `dotnet test` a partire da `data/cards/`. Non modificare a mano: cambia `tools/gen_content.py` e rilancia.

Le carte con «(test)» nel nome sono **carte di test proposte**, non canon; le altre vengono dal foglio «Cards - new version.xlsx» o sono proposte approvate (l'origine è scritta su ogni carta). Il testo è generato dagli effetti eseguibili, quindi coincide con la logica.

## Gilda blu

### Nebros Clearmind
- ID e versione: `gm_nebros@v1` — Guildmaster — costo — — Attacco 2, Salute 20, ranged
- Testo effettivo: A distanza. Attacco 2, Salute 20. Secondo profilo, solo con la variante «doppio profilo»: in mischia Attacco 1.
Abilità, una volta per turno, anche in risposta (costo: 1 risorsa blu): Sposta un'unità in linea di vista fino a 2 caselle.
- Origine: adattamento — reference/Guild References/Spoilers - blue/Nebros Clearmind
- Serve a testare: Ciclo base e abilità propria del Guildmaster, una volta per turno
- Motivazione dei valori: Attacco 2, Salute 20, portata e abilità presi dalla carta spoiler. Costo dell'abilità: 1 risorsa della gilda (il simbolo prima dei due punti).
- Regole richieste: type.Guildmaster, target.none, range.ranged, ability.activated, effect.reposition
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1
- Modello del token: models/nebros.obj

### Essenza blu
- ID e versione: `res_blue@v1` — Risorsa — costo —
- Testo effettivo: Resta in gioco. All'inizio del tuo turno produce 1 risorsa blu.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Modello di risorse F2-09 (ipotesi H1)
- Motivazione dei valori: 1 risorsa a turno: il minimo che fa funzionare F2-09
- Regole richieste: type.Resource, target.none
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Blink Step (test)
- ID e versione: `b_blink_step@v1` — Azione istantanea — costo 1[Fiamma]
- Testo effettivo: Istantanea. Sposta un'unità in linea di vista fino a 2 caselle.
- Origine: adattamento — Core set - fase 4: Blink Step, sposta un'unità (testo originale basato su regole boardless)
- Serve a testare: Spostamento in risposta con carte, anche del nemico: rompe contatto o linea di vista (F2-19)
- Motivazione dei valori: 2 caselle come l'abilità stampata di Nebros; 2 risorse perché può annullare un combattimento
- Regole richieste: type.Instant, target.any, cost.resources, effect.reposition
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Dardo arcano (test)
- ID e versione: `b_arcane_dart@v1` — Azione istantanea — costo 1[Fiamma]
- Testo effettivo: Istantanea. Infligge 2 danni a un'unità nemica in linea di vista.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Danno diretto istantaneo e ricontrollo del bersaglio (F3-11)
- Motivazione dei valori: 2 danni a velocità istantanea per 2 risorse
- Regole richieste: type.Instant, target.enemy, cost.resources, effect.damage
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Gelo (test)
- ID e versione: `b_frost@v1` — Azione — costo [Fiamma]
- Testo effettivo: Un'unità nemica in linea di vista ottiene -2 Movimento fino alla fine del prossimo turno del suo proprietario.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Controllo del movimento avversario senza bloccarlo (confronto con Root)
- Motivazione dei valori: Il nemico muove di 1 nel suo prossimo turno
- Regole richieste: type.Action, target.enemy, cost.resources, effect.mod, stat.move, duration.targetNextTurn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Runic Staff (test)
- ID e versione: `b_runic_staff@v1` — Oggetto — costo 1[Fiamma]
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Il Guildmaster ottiene +1 Movimento.
- Origine: adattamento — Core set - fase 4: Runic Staff, oggetto (testo originale basato su regole boardless)
- Serve a testare: Oggetto di posizionamento per un Guildmaster a distanza
- Motivazione dei valori: +1 movimento permanente
- Regole richieste: type.Item, target.none, cost.resources, effect.mod, stat.move, duration.permanent
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Golem runico (test)
- ID e versione: `b_rune_golem@v1` — Alleato — costo 1[Fiamma] — Attacco 2, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 4. Con i ruoli degli scacchi muove come: Torre.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato in mischia che fa da scudo a un Guildmaster a distanza (le unità nemiche bloccano la linea di vista, F1-37)
- Motivazione dei valori: 2/4 per 2 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Apprendista arcano (test)
- ID e versione: `b_apprentice@v1` — Alleato — costo [Fiamma] — Attacco 1, Salute 2, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 2. Con i ruoli degli scacchi muove come: Alfiere.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Secondo tiratore: scelta del bersaglio con più nemici a portata
- Motivazione dei valori: 1/2 per 1 risorsa
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Sentinella di brina (test)
- ID e versione: `b_frost_sentinel@v1` — Alleato — costo 2[Fiamma] — Attacco 2, Salute 5, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 5. Con i ruoli degli scacchi muove come: Pedone.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato difensivo costoso
- Motivazione dei valori: 2/5 per 3 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Adepta della scintilla (test)
- ID e versione: `b_spark_adept@v1` — Alleato — costo 1[Fiamma] — Attacco 2, Salute 2, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 2. Con i ruoli degli scacchi muove come: Regina.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato a distanza con attacco pieno
- Motivazione dei valori: 2/2 per 2 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Tower's Watch
- ID e versione: `b_towers_watch@v1` — Alleato — costo [Fiamma] — Attacco 2, Salute 6, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 6. Con i ruoli degli scacchi muove come: Alfiere. Flying: attraversa muri, alture e unità e può fermarsi sui muri; la possono attaccare solo le unità con Flying o a distanza (chi è in mischia le restituisce i danni se è lei ad attaccarlo da vicino). Taunt: se chi attacca la vede, le unità senza Taunt adiacenti a lei non possono essere attaccate.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Taunt e Flying
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.taunt, keyword.flying
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Senet, Hand of the Dean
- ID e versione: `b_senet@v1` — Alleato — costo 1[Fiamma] — Attacco 1, Salute 5, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 5. Con i ruoli degli scacchi muove come: Torre. Unique: una sola in campo. Quando infligge danni in mischia a un'unità non Guildmaster, la rimuove dal gioco.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Rimozione dal gioco con i danni in mischia
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.unique, keyword.exiler
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Acyrem, Dragon Keeper of the Tower
- ID e versione: `b_acyrem@v1` — Alleato — costo 3[Fiamma] — Attacco 2, Salute 6, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 6. Con i ruoli degli scacchi muove come: Regina. Unique: una sola in campo. Flying: attraversa muri, alture e unità e può fermarsi sui muri; la possono attaccare solo le unità con Flying o a distanza (chi è in mischia le restituisce i danni se è lei ad attaccarlo da vicino).
Abilità (tap + [Fiamma][Fiamma]): Scegli una casella libera in linea retta: si sposta lì e infligge 2 danni a ogni unità nemica sul percorso (se non può muoversi fa solo i danni).
- Origine: adattamento — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Unique, Flying e carica in linea retta
- Motivazione dei valori: Valori del foglio. Decisione di Peppe del 28 nov 2026: il costo «AC, EC» è Tap + UU; se è bloccato da Root o Frost non si sposta ma fa i danni lo stesso.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.unique, keyword.flying, ability.activated, effect.dash
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Ordan, Shield of the Dean
- ID e versione: `b_ordan@v1` — Alleato — costo 1[Fiamma] — Attacco 1, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 4. Con i ruoli degli scacchi muove come: Pedone. Unique: una sola in campo. Taunt: se chi attacca la vede, le unità senza Taunt adiacenti a lei non possono essere attaccate. Stealth: entra con un segnalino; il primo attacco contro di lei toglie il segnalino e non fa danni. Subisce al loro posto i danni destinati alle tue unità adiacenti.
- Origine: adattamento — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Taunt, Stealth e danni deviati su di sé
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: 1/4 invece di 1/8; prende sempre i danni delle unità amiche adiacenti, senza chiedere. Il nome è una proposta.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.unique, keyword.taunt, keyword.stealth, keyword.guardian
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Arknum's Librarian
- ID e versione: `b_arknums_librarian@v1` — Alleato — costo [Fiamma] — Attacco 1, Salute 6, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 6. Con i ruoli degli scacchi muove come: Pedone.
Abilità (3): Guarda le prime 3 carte del tuo mazzo: una in mano, le altre in fondo al mazzo.
- Origine: adattamento — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Guardare le prime carte del mazzo e sceglierne una
- Motivazione dei valori: Valori del foglio. Le due carte non scelte vanno in fondo al mazzo.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, ability.activated, effect.peek
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Vortex Adept
- ID e versione: `b_vortex_adept@v1` — Alleato — costo 1[Fiamma] — Attacco 2, Salute 4, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 4. Con i ruoli degli scacchi muove come: Alfiere.
Abilità (3): Questa unità e tutte le unità non Guildmaster adiacenti tornano in mano ai proprietari.
- Origine: adattamento — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Ritorno in mano di più unità
- Motivazione dei valori: Valori del foglio. Il nome è una proposta.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, ability.activated, effect.bounceAround
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Tower's Mender
- ID e versione: `b_towers_mender@v1` — Alleato — costo [Fiamma] — Attacco 1, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 4. Con i ruoli degli scacchi muove come: Cavallo.
ENTRA: cura 2 a tutte le tue unità nella sua linea di vista.
- Origine: adattamento — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Innesco ENTERS: cura a tutte le unità amiche in linea di vista
- Motivazione dei valori: Valori del foglio. Il nome è una proposta.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.healLos
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Stormcaller Novice
- ID e versione: `b_stormcaller_novice@v1` — Alleato — costo 2[Fiamma] — Attacco 2, Salute 3, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 3. Con i ruoli degli scacchi muove come: Torre.
ENTRA: infligge 1 danno a tutte le unità nemiche nella sua linea di vista.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Innesco ENTERS: danni a tutte le unità nemiche in vista
- Motivazione dei valori: 2/3 per 3 risorse; speculare a Tower's Mender.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, effect.damageLos
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Digging in the Tome
- ID e versione: `b_digging_in_the_tome@v1` — Azione — costo [Fiamma]
- Testo effettivo: Pesca 2 carte. Poi metti una carta della tua mano in cima o in fondo al mazzo.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Pesca e carta rimessa in cima o in fondo al mazzo
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.none, cost.resources, effect.draw, effect.tuck
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Imponent Recall
- ID e versione: `b_imponent_recall@v1` — Azione — costo [Fiamma]
- Testo effettivo: Scegli due caselle adiacenti: le unità nemiche non Guildmaster che ci stanno tornano in mano ai proprietari.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Ritorno in mano da due caselle adiacenti
- Motivazione dei valori: Costo ed effetto del foglio. La prima casella deve contenere un'unità nemica non Guildmaster in linea di vista.
- Regole richieste: type.Action, target.none, cost.resources, effect.bounceCells
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Unexpected Reverse
- ID e versione: `b_unexpected_reverse@v1` — Azione — costo [Fiamma]
- Testo effettivo: Scegli due caselle in linea di vista entro 5 caselle dal tuo Guildmaster: le unità che ci stanno si scambiano di posto.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Scambio di posto fra due caselle
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.none, cost.resources, effect.swap
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Frost
- ID e versione: `b_frost2@v1` — Azione — costo [Fiamma]
- Testo effettivo: Assegnala a un'unità in linea di vista (non il Guildmaster avversario): non può attaccare né muoversi finché questa carta resta su di lei.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Blocco permanente di movimento e attacco
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: dura finché non viene rimossa; non si può assegnare al Guildmaster avversario.
- Regole richieste: type.Action, target.any, cost.resources, effect.mod, stat.frozen, duration.permanent, keyword.notEnemyGm
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Time Conundrum
- ID e versione: `b_time_conundrum@v1` — Azione — costo 1[Fiamma]
- Testo effettivo: Solo come prima azione che giochi nel turno. Tappa tutte le tue risorse tranne 2. Dopo questo turno ne giochi un altro.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Turno extra
- Motivazione dei valori: Vale il testo più a destra del foglio. Decisione di Peppe del 28 nov 2026: deve essere la prima azione giocata nel turno; prima si può fare altro.
- Regole richieste: type.Action, target.none, cost.resources, effect.extraTurn, keyword.first
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Countermove
- ID e versione: `b_countermove@v1` — Azione istantanea — costo 1[Fiamma]
- Testo effettivo: Istantanea. Neutralizza l'azione o l'unità che l'avversario sta giocando: va negli scarti senza effetto.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Neutralizzare una carta in pila
- Motivazione dei valori: Costo ed effetto del foglio. È un'istantanea: deve poter rispondere.
- Regole richieste: type.Instant, target.none, cost.resources, effect.counter
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Fireball
- ID e versione: `b_fireball@v1` — Azione — costo 9[Fiamma]
- Testo effettivo: Il tuo Guildmaster infligge 20 danni a un'unità in linea di vista.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Costo fuori scala
- Motivazione dei valori: Costo ed effetto del foglio. Con 10 carte risorsa nel mazzo serve averle tutte in gioco.
- Regole richieste: type.Action, target.any, cost.resources, effect.damage, keyword.champion
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Dismissal
- ID e versione: `b_dismissal@v1` — Azione — costo 1[Fiamma]
- Testo effettivo: Un'unità non Guildmaster in linea di vista torna in mano al suo proprietario.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Wizards
- Serve a testare: Ritorno in mano di un'unità
- Motivazione dei valori: Costo ed effetto del foglio. Il nome è una proposta.
- Regole richieste: type.Action, target.any, cost.resources, effect.bounce, keyword.nonGm
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

## Gilda verde

### Senya Windseeker
- ID e versione: `gm_senya@v1` — Guildmaster — costo — — Attacco 2, Salute 20, ranged
- Testo effettivo: A distanza. Attacco 2, Salute 20. Secondo profilo, solo con la variante «doppio profilo»: in mischia Attacco 1.
Abilità, una volta per turno, anche in risposta (costo: 1 risorsa verde): Infligge 1 danni a un'unità nemica in linea di vista. Cura 1 a una tua unità in linea di vista (qui: il tuo Guildmaster).
- Origine: adattamento — reference/Guild References/Spoiler - green/Senya Windseeker
- Serve a testare: Ciclo base e abilità propria del Guildmaster, una volta per turno
- Motivazione dei valori: Attacco 2, Salute 20, portata e abilità presi dalla carta spoiler. Costo dell'abilità: 1 risorsa della gilda (il simbolo prima dei due punti).
- Regole richieste: type.Guildmaster, target.none, range.ranged, ability.activated, effect.damage, effect.healOwn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1
- Modello del token: models/senya.obj

### Essenza verde
- ID e versione: `res_green@v1` — Risorsa — costo —
- Testo effettivo: Resta in gioco. All'inizio del tuo turno produce 1 risorsa verde.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Modello di risorse F2-09 (ipotesi H1)
- Motivazione dei valori: 1 risorsa a turno: il minimo che fa funzionare F2-09
- Regole richieste: type.Resource, target.none
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Field Dressing (test)
- ID e versione: `g_field_dressing@v1` — Azione — costo 1[Arco]
- Testo effettivo: Cura 4 a una tua unità in linea di vista (mai oltre la Salute massima).
- Origine: adattamento — Core set - fase 4: Field Dressing, cura (testo originale basato su regole boardless)
- Serve a testare: Cure fino al massimo (F1-67) contro danni persistenti (F1-34)
- Motivazione dei valori: 4 = due attacchi base annullati per 2 risorse
- Regole richieste: type.Action, target.own, cost.resources, effect.heal
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Regrowth (test)
- ID e versione: `g_regrowth@v1` — Azione istantanea — costo [Arco]
- Testo effettivo: Istantanea. Cura 2 a una tua unità in linea di vista (mai oltre la Salute massima).
- Origine: adattamento — Core set - fase 4: Regrowth, cura (testo originale basato su regole boardless)
- Serve a testare: Cura a velocità istantanea
- Motivazione dei valori: 2 = un attacco base
- Regole richieste: type.Instant, target.own, cost.resources, effect.heal
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Hunter's Net (test)
- ID e versione: `g_hunters_net@v1` — Azione — costo 1[Arco]
- Testo effettivo: Un'unità nemica in linea di vista non può muoversi fino alla fine del prossimo turno del suo proprietario.
- Origine: adattamento — Core set - fase 4: Hunter's Net, Root (CS-21) (testo originale basato su regole boardless)
- Serve a testare: Root contro movimento obbligatorio: l'obbligo decade e il nemico non attacca
- Motivazione dei valori: 2 risorse: nega un intero turno di movimento e quindi di combattimento
- Regole richieste: type.Action, target.enemy, cost.resources, effect.root
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Hunter's Bow (test)
- ID e versione: `g_hunters_bow@v1` — Oggetto — costo 1[Arco]
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Il Guildmaster ottiene +1 Attacco.
- Origine: adattamento — Core set - fase 4: Hunter's Bow, oggetto (testo originale basato su regole boardless)
- Serve a testare: Oggetto d'attacco su un Guildmaster a distanza
- Motivazione dei valori: +1 permanente
- Regole richieste: type.Item, target.none, cost.resources, effect.mod, stat.attack, duration.permanent
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Segugio (test)
- ID e versione: `g_hound@v1` — Alleato — costo [Arco] — Attacco 2, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Cavallo.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato veloce con Swift; col ruolo Cavallo salta gli ostacoli
- Motivazione dei valori: 2/2 per 1 risorsa: colpisce subito ma muore a un attacco base
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Arciere dei boschi (test)
- ID e versione: `g_wood_archer@v1` — Alleato — costo 1[Arco] — Attacco 2, Salute 2, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 2. Con i ruoli degli scacchi muove come: Alfiere.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato a distanza con attacco pieno
- Motivazione dei valori: 2/2 per 2 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Orso dei boschi (test)
- ID e versione: `g_bear@v1` — Alleato — costo 2[Arco] — Attacco 3, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 4. Con i ruoli degli scacchi muove come: Pedone.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato grosso in mischia: Assalto e scambi ripetuti
- Motivazione dei valori: 3/4 per 3 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Esploratrice (test)
- ID e versione: `g_scout@v1` — Alleato — costo [Arco] — Attacco 1, Salute 1, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 1. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Regina.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato minimo a distanza con Swift: muore a qualsiasi danno
- Motivazione dei valori: 1/1 per 1 risorsa
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Anointer's Apprentice
- ID e versione: `g_anointers_apprentice@v1` — Alleato — costo [Arco] — Attacco 1, Salute 6, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 6. Con i ruoli degli scacchi muove come: Pedone. Puoi evocarla anche su una casella adiacente a una tua unità.
ENTRA: cura 2 a una tua unità adiacente, a tua scelta.
Abilità (tap): Cura 1 a un'unità in linea di vista (mai oltre la Salute massima).
Abilità ([Arco]): Cura 1 a un'unità in linea di vista (mai oltre la Salute massima).
- Origine: adattamento — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Evocazione accanto a una tua unità, cura all'ingresso, due abilità attivate
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: le due abilità costano Tap e G. Con più unità amiche ferite adiacenti, il giocatore sceglie quale curare all'ingresso.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.healAdjacent, keyword.nearFriend, ability.activated, effect.heal
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Borders Explorer
- ID e versione: `g_borders_explorer@v1` — Alleato — costo [Arco] — Attacco 1, Salute 4, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 4. Con i ruoli degli scacchi muove come: Alfiere. Reposition: la prima volta che infligge danni in un turno si stappa.
Abilità (tap): Infligge 1 danni a un'unità in linea di vista.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Reposition e abilità che tappa l'unità
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.reposition, ability.activated, effect.damage
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Uspral, Dragon Keeper of the Hamlet
- ID e versione: `g_uspral@v1` — Alleato — costo 3[Arco] — Attacco 4, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 4, Salute 4. Con i ruoli degli scacchi muove come: Regina. Perilous 3: quando attacca o difende infligge 3 danni prima dello scambio. Unique: una sola in campo. Flying: attraversa muri, alture e unità e può fermarsi sui muri; la possono attaccare solo le unità con Flying o a distanza (chi è in mischia le restituisce i danni se è lei ad attaccarlo da vicino).
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Unique, Flying e Perilous 3
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.unique, keyword.flying
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Nagan, Noxious Dagger
- ID e versione: `g_nagan@v1` — Alleato — costo 1[Arco] — Attacco 2, Salute 5, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 5. Attacca sia in mischia sia a distanza. Con i ruoli degli scacchi muove come: Torre. Unique: una sola in campo.
Abilità ([Arco][Arco]): Questa unità ottiene Venomous fino alla fine del prossimo turno.
- Origine: adattamento — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Attacco in mischia e a distanza; Venomous temporaneo
- Motivazione dei valori: Valori del foglio. Melee/Ranged: attacca a distanza e restituisce in mischia, Attacco 2 in entrambi i casi (approvato il 28 nov).
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.unique, keyword.dual, ability.activated, effect.mod, stat.venomous, duration.nextTurn
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Outpost Guard
- ID e versione: `g_outpost_guard@v1` — Alleato — costo [Arco] — Attacco 2, Salute 6, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 6. Con i ruoli degli scacchi muove come: Pedone. Movimento +2. Taunt: se chi attacca la vede, le unità senza Taunt adiacenti a lei non possono essere attaccate.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Taunt a distanza con movimento +2
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.taunt
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Hamlet's Harvester
- ID e versione: `g_hamlets_harvester@v1` — Alleato — costo [Arco] — Attacco 1, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 2. Con i ruoli degli scacchi muove come: Pedone.
Abilità (tap): Aggiungi 1 risorsa.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Abilità che produce una risorsa
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, ability.activated, effect.addResource
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Hamlet's Trailhound
- ID e versione: `g_hamlets_trailhound@v1` — Alleato — costo [Arco] — Attacco 2, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Cavallo. Movimento +1.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Unità verde veloce in mischia
- Motivazione dei valori: 2/2 per 1 risorsa, movimento 4.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Wildwind Falconer
- ID e versione: `g_wildwind_falconer@v1` — Alleato — costo 1[Arco] — Attacco 1, Salute 3, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 3. Con i ruoli degli scacchi muove come: Alfiere.
ENTRA: pesca una carta.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Innesco ENTERS: pesca una carta
- Motivazione dei valori: 1/3 per 2 risorse.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, effect.draw
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Arrest the Advance
- ID e versione: `g_arrest_the_advance@v1` — Azione — costo [Arco]
- Testo effettivo: Scegli una direzione: ogni unità nemica è spinta in quella direzione finché può, al massimo 4 caselle.
- Origine: adattamento — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Spinta di tutte le unità nemiche in una direzione
- Motivazione dei valori: Costo del foglio. Lettura approvata il 28 nov: una delle 8 direzioni; ogni unità nemica, Guildmaster compreso, è spinta finché può, al massimo 4 caselle.
- Regole richieste: type.Action, target.none, cost.resources, effect.push
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Inspiring Faith
- ID e versione: `g_inspiring_faith@v1` — Azione — costo [Arco]
- Testo effettivo: Una tua unità in linea di vista ottiene +2 Attacco fino a fine turno. Anche una seconda tua unità in linea di vista ottiene +2 Attacco fino a fine turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Due bersagli amici
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.own, cost.resources, effect.mod, stat.attack, duration.turn, effect.modMore
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Call the Wildwind
- ID e versione: `g_call_the_wildwind@v1` — Azione — costo 2[Arco]
- Testo effettivo: Scegli una casella in linea di vista: cura 3 a tutte le tue unità nel quadrato 3×3 attorno e le stappa.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Cura ad area 3×3 e Unexhaust
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.none, cost.resources, effect.healSquare
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Reinforcement Scales
- ID e versione: `g_reinforcement_scales@v1` — Oggetto — costo [Arco]
- Testo effettivo: Oggetto: assegnalo a una tua unità. L'unità ottiene +3 Salute.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Oggetto assegnato a un'unità qualsiasi, non solo al Guildmaster
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Item, target.own, cost.resources, effect.mod, stat.health, duration.permanent
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Enlarge
- ID e versione: `g_enlarge@v1` — Azione istantanea — costo 1[Arco]
- Testo effettivo: Istantanea. Una tua unità in linea di vista ottiene +3 Attacco fino a fine turno. Una tua unità in linea di vista ottiene +3 Salute fino a fine turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Hunters
- Serve a testare: +3/+3 a velocità istantanea
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Instant, target.own, cost.resources, effect.mod, stat.attack, duration.turn, stat.health
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Chromatic Doubling
- ID e versione: `g_chromatic_doubling@v1` — Azione — costo 1[Arco]
- Testo effettivo: Raddoppia le risorse non spese che hai già prodotto, colore per colore (prima tappa le carte risorsa col tasto T accanto a ognuna).
- Origine: adattamento — Cards - new version.xlsx, foglio Hunters
- Serve a testare: Carte risorsa tappate a mano e pool delle risorse
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: raddoppia le risorse non spese già prodotte, colore per colore.
- Regole richieste: type.Action, target.none, cost.resources, effect.doublePool
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Hunter's Net
- ID e versione: `g_hunters_net2@v1` — Azione — costo 1[Arco]
- Testo effettivo: Un'unità nemica in linea di vista non può muoversi fino alla fine del prossimo turno del suo proprietario.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Root, già nel motore
- Motivazione dei valori: Come la carta di prova con lo stesso nome.
- Regole richieste: type.Action, target.enemy, cost.resources, effect.root
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Regrowth
- ID e versione: `g_regrowth2@v1` — Azione istantanea — costo [Arco]
- Testo effettivo: Istantanea. Cura 3 a una tua unità in linea di vista (mai oltre la Salute massima).
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Cura istantanea su un bersaglio
- Motivazione dei valori: 3 punti per 1 risorsa.
- Regole richieste: type.Instant, target.own, cost.resources, effect.heal
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

## Gilda neutra

### Lane Runner
- ID e versione: `n_lane_runner@v1` — Alleato — costo 1 — Attacco 1, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Pedone.
ENTRA: aggiungi 1 risorsa generica al pool, fino a fine turno (paga solo la parte generica dei costi).
DISTRUTTA: torna in mano al proprietario.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Neutral
- Serve a testare: Risorsa generica all'ingresso e ritorno in mano quando è distrutta
- Motivazione dei valori: Valori del foglio. «Add {1}» (notazione dei fogli precedenti) = 1 risorsa generica nel pool, subito. Neutra e letta così: confermato da Peppe il 29 nov 2026.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.addGeneric, effect.returnHand, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Onyx lotus
- ID e versione: `n_onyx_lotus@v1` — Oggetto — costo 0
- Testo effettivo: Artefatto: resta sul tuo tavolo, pronto. Tap e sacrificalo: aggiungi 3 risorse al pool, nei colori che scegli, fino a fine turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Neutral
- Serve a testare: Risorse in colori scelti dal giocatore, una volta sola
- Motivazione dei valori: Costo e testo del foglio. Resta sul tavolo finché non lo sacrifichi, anche nel turno in cui entra; i tre colori si scelgono in quel momento (confermato da Peppe il 29 nov 2026).
- Regole richieste: type.Item, target.none, effect.anyColors
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Red ring
- ID e versione: `n_ring_red@v1` — Oggetto — costo 0
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Unique: puoi averne uno solo in gioco. Tap: aggiunge 1 risorsa rossa. Si tappa l'oggetto, non l'unità: anche da solo per pagare, come una carta risorsa, e si stappa all'inizio del tuo turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Neutral
- Serve a testare: Risorsa rosso in un mazzo di un'altra gilda
- Motivazione dei valori: Costo e testo del foglio («Artifact - attachment»). Decisione di Peppe del 29 nov 2026: va assegnato al Guildmaster ed è Unique. Si tappa l'anello, non il Guildmaster (D60, stessa data), anche da solo quando si paga una carta.
- Regole richieste: type.Item, target.none, effect.produce, keyword.unique
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Yellow ring
- ID e versione: `n_ring_yellow@v1` — Oggetto — costo 0
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Unique: puoi averne uno solo in gioco. Tap: aggiunge 1 risorsa gialla. Si tappa l'oggetto, non l'unità: anche da solo per pagare, come una carta risorsa, e si stappa all'inizio del tuo turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Neutral
- Serve a testare: Risorsa giallo in un mazzo di un'altra gilda
- Motivazione dei valori: Costo e testo del foglio («Artifact - attachment»). Decisione di Peppe del 29 nov 2026: va assegnato al Guildmaster ed è Unique. Si tappa l'anello, non il Guildmaster (D60, stessa data), anche da solo quando si paga una carta.
- Regole richieste: type.Item, target.none, effect.produce, keyword.unique
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Green ring
- ID e versione: `n_ring_green@v1` — Oggetto — costo 0
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Unique: puoi averne uno solo in gioco. Tap: aggiunge 1 risorsa verde. Si tappa l'oggetto, non l'unità: anche da solo per pagare, come una carta risorsa, e si stappa all'inizio del tuo turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Neutral
- Serve a testare: Risorsa verde in un mazzo di un'altra gilda
- Motivazione dei valori: Costo e testo del foglio («Artifact - attachment»). Decisione di Peppe del 29 nov 2026: va assegnato al Guildmaster ed è Unique. Si tappa l'anello, non il Guildmaster (D60, stessa data), anche da solo quando si paga una carta.
- Regole richieste: type.Item, target.none, effect.produce, keyword.unique
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Blue ring
- ID e versione: `n_ring_blue@v1` — Oggetto — costo 0
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Unique: puoi averne uno solo in gioco. Tap: aggiunge 1 risorsa blu. Si tappa l'oggetto, non l'unità: anche da solo per pagare, come una carta risorsa, e si stappa all'inizio del tuo turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Neutral
- Serve a testare: Risorsa blu in un mazzo di un'altra gilda
- Motivazione dei valori: Costo e testo del foglio («Artifact - attachment»). Decisione di Peppe del 29 nov 2026: va assegnato al Guildmaster ed è Unique. Si tappa l'anello, non il Guildmaster (D60, stessa data), anche da solo quando si paga una carta.
- Regole richieste: type.Item, target.none, effect.produce, keyword.unique
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

## Gilda rossa

### Fiaran Rushblood
- ID e versione: `gm_fiaran@v1` — Guildmaster — costo — — Attacco 2, Salute 20, melee
- Testo effettivo: Corpo a corpo. Attacco 2, Salute 20. Secondo profilo, solo con la variante «doppio profilo»: a distanza Attacco 1.
Abilità, una volta per turno, anche in risposta (costo: 1 risorsa rossa): Scegli una casella in linea di vista: infligge 2 danni a tutte le unità in una Croce (quella casella e le 4 adiacenti in orizzontale e verticale).
- Origine: adattamento — reference/Guild References/Spoilers - red/Fiaran Rushblood
- Serve a testare: Ciclo base e abilità propria del Guildmaster, una volta per turno
- Motivazione dei valori: Attacco 2, Salute 20, portata e abilità presi dalla carta spoiler. Costo dell'abilità: 1 risorsa della gilda (il simbolo prima dei due punti).
- Regole richieste: type.Guildmaster, target.none, range.melee, ability.activated, effect.damageCross
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1
- Modello del token: models/fiaran.obj

### Essenza rossa
- ID e versione: `res_red@v1` — Risorsa — costo —
- Testo effettivo: Resta in gioco. All'inizio del tuo turno produce 1 risorsa rossa.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Modello di risorse F2-09 (ipotesi H1)
- Motivazione dei valori: 1 risorsa a turno: il minimo che fa funzionare F2-09
- Regole richieste: type.Resource, target.none
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Thermal Surge (test)
- ID e versione: `r_thermal_surge@v1` — Azione — costo 1[Bomba]
- Testo effettivo: Infligge 3 danni a un'unità in linea di vista.
- Origine: adattamento — Core set - fase 4: Thermal Surge, 3 danni a un'unità (testo originale basato su regole boardless)
- Serve a testare: Danni diretti (F2-29) e bersaglio in linea di vista
- Motivazione dei valori: 3 danni per 2 risorse: più di un attacco base (2), ma solo a velocità normale
- Regole richieste: type.Action, target.any, cost.resources, effect.damage
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Furia della Fucina (test)
- ID e versione: `r_fury@v1` — Azione istantanea — costo [Bomba]
- Testo effettivo: Istantanea. Il tuo Guildmaster ottiene +2 Attacco fino a fine turno.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Modificatore di attacco (F1-68) giocato prima o in risposta al proprio movimento
- Motivazione dei valori: +2 raddoppia il danno del combattimento automatico per un turno
- Regole richieste: type.Instant, target.self, cost.resources, effect.mod, stat.attack, duration.turn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Rincorsa (test)
- ID e versione: `r_rush@v1` — Azione — costo [Bomba]
- Testo effettivo: Il tuo Guildmaster ottiene +2 Movimento fino a fine turno.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Modificatore di movimento (F1-22): raggiungere il contatto in mischia
- Motivazione dei valori: Da 3 a 5 caselle per un turno: velocità, identità rossa
- Regole richieste: type.Action, target.self, cost.resources, effect.mod, stat.move, duration.turn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Flame Gauntlet (test)
- ID e versione: `r_flame_gauntlet@v1` — Oggetto — costo 1[Bomba]
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Il Guildmaster ottiene +1 Attacco.
- Origine: adattamento — Core set - fase 4: Flame Gauntlet, oggetto (testo originale basato su regole boardless)
- Serve a testare: Oggetti assegnati al Guildmaster (F1-11/12)
- Motivazione dei valori: +1 permanente per 2 risorse; cumulabile (F1-12)
- Regole richieste: type.Item, target.none, cost.resources, effect.mod, stat.attack, duration.permanent
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Recluta della Fucina (test)
- ID e versione: `r_forge_recruit@v1` — Alleato — costo 1[Bomba] — Attacco 2, Salute 3, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 3. Con i ruoli degli scacchi muove come: Torre.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato in mischia robusto: evocazione, obbligo di movimento con più unità, Assalto
- Motivazione dei valori: 2/3 per 2 risorse: regge un attacco base
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Bombarolo (test)
- ID e versione: `r_bomber@v1` — Alleato — costo [Bomba] — Attacco 1, Salute 2, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Alfiere.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato a distanza con Swift (F1-62)
- Motivazione dei valori: 1/2 per 1 risorsa: fragile ma agisce subito
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Portascudo (test)
- ID e versione: `r_shieldbearer@v1` — Alleato — costo 1[Bomba] — Attacco 1, Salute 5, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 5. Con i ruoli degli scacchi muove come: Pedone.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato difensivo: molta Salute, poco Attacco; blocca passaggi e linee di vista
- Motivazione dei valori: 1/5 per 2 risorse: regge due attacchi base
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Lanciere di fiamma (test)
- ID e versione: `r_fire_lancer@v1` — Alleato — costo 2[Bomba] — Attacco 3, Salute 3, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 3. Con i ruoli degli scacchi muove come: Regina.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato costoso con Attacco superiore a quello di un Guildmaster
- Motivazione dei valori: 3/3 per 3 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Excitable Quick-Stepper
- ID e versione: `r_excitable_quickstepper@v1` — Alleato — costo [Bomba] — Attacco 3, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Cavallo.
DISTRUTTA: infligge 2 danni a tutte le unità adiacenti.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Swift e innesco DESTROYED: 2 danni a tutte le unità adiacenti, anche amiche
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.damageAdjacent, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Quick-Stepper of the Foundry
- ID e versione: `r_foundry_quickstepper@v1` — Alleato — costo [Bomba] — Attacco 2, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 4. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Torre. Movimento +2.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Swift con movimento 5
- Motivazione dei valori: Valori del foglio. Movimento 5 = +2 sul movimento base 3.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Merkham, Dragon Keeper of the Foundry
- ID e versione: `r_merkham@v1` — Alleato — costo 3[Bomba] — Attacco 3, Salute 5, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 5. Con i ruoli degli scacchi muove come: Regina. Unique: una sola in campo. Flying: attraversa muri, alture e unità e può fermarsi sui muri; la possono attaccare solo le unità con Flying o a distanza (chi è in mischia le restituisce i danni se è lei ad attaccarlo da vicino).
Abilità (3): Scegli una direzione ortogonale: infligge 1 danno a tutte le unità su quella riga, fino al primo muro.
- Origine: adattamento — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Unique, Flying e abilità attivata su una riga
- Motivazione dei valori: Valori del foglio. Riga (scelta approvata il 28 nov): una delle 4 direzioni ortogonali da Merkham, fino al primo muro, colpisce anche le unità amiche.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.unique, keyword.flying, ability.activated, effect.damageLine
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Zavi-Kher, Fiery Elementalist
- ID e versione: `r_zavi_kher@v1` — Alleato — costo 1[Bomba] — Attacco 1, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 4. Con i ruoli degli scacchi muove come: Alfiere. Unique: una sola in campo.
ATTACCA: crea in una casella adiacente, a tua scelta, un token 2/1 in mischia con Swift e movimento 2; è sacrificato a fine turno.
- Origine: adattamento — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Unique e innesco ATTACKS che crea un token
- Motivazione dei valori: Valori del foglio. La casella del token la sceglie il giocatore fra quelle libere adiacenti.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.token, keyword.unique
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Jittery Coppersmith
- ID e versione: `r_jittery_coppersmith@v1` — Alleato — costo [Bomba] — Attacco 3, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 2. Con i ruoli degli scacchi muove come: Pedone. Perilous 2: quando attacca o difende infligge 2 danni prima dello scambio.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Perilous 2: danni prima dello scambio
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Foundry Grenadier
- ID e versione: `r_foundry_grenadier@v1` — Alleato — costo 1[Bomba] — Attacco 2, Salute 3, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 2, Salute 3. Con i ruoli degli scacchi muove come: Alfiere. Reposition: la prima volta che infligge danni in un turno si stappa.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Prima unità rossa a distanza; Reposition
- Motivazione dei valori: 2/3 per 2 risorse.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.reposition
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Slagplate Brute
- ID e versione: `r_slagplate_brute@v1` — Alleato — costo 2[Bomba] — Attacco 3, Salute 5, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 5. Con i ruoli degli scacchi muove come: Pedone. Movimento -1. Armor 1: ogni danno che subisce è ridotto di 1.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Armor 1 (la colonna Armor del foglio è vuota) e movimento ridotto
- Motivazione dei valori: 3/5 per 3 risorse, movimento 2.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Scrap Scavenger
- ID e versione: `r_scrap_scavenger@v1` — Alleato — costo [Bomba] — Attacco 1, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 2. Con i ruoli degli scacchi muove come: Pedone.
DISTRUTTA: all'inizio del tuo prossimo turno aggiungi 1 risorsa.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Innesco DESTROYED che dà una risorsa al turno successivo
- Motivazione dei valori: 1/2 per 1 risorsa.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.resourceNext
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Fire Elemental
- ID e versione: `r_fire_elemental@v1` — Alleato — costo 0 — Attacco 2, Salute 1, melee
- Testo effettivo: Token: non sta nei mazzi, non conta per il limite di miniature ed è sacrificato a fine turno. Corpo a corpo. Attacco 2, Salute 1. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Pedone. Movimento -1.
- Origine: adattamento — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Token creato da Zavi-Kher: non sta nei mazzi
- Motivazione dei valori: 2/1 con Swift e movimento 2, dal testo di Zavi-Kher. Il nome è una proposta.
- Regole richieste: type.Ally, target.none, range.melee, keyword.token, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Pocket Bomb
- ID e versione: `r_pocket_bomb@v1` — Azione istantanea — costo [Bomba]
- Testo effettivo: Istantanea. Il tuo Guildmaster infligge 2 danni a un'unità nemica in linea di vista.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Fast Action - Champion: il danno viene dal Guildmaster
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Instant, target.enemy, cost.resources, effect.damage, keyword.champion
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Determined Charge
- ID e versione: `r_determined_charge@v1` — Azione istantanea — costo [Bomba]
- Testo effettivo: Istantanea. Una tua unità in linea di vista ottiene +2 Attacco fino a fine turno. Una tua unità in linea di vista ottiene Swift fino a fine turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Swift dato a un'unità già in campo
- Motivazione dei valori: Costo ed effetto del foglio. Bersaglio: una tua unità (il foglio non lo dice).
- Regole richieste: type.Instant, target.own, cost.resources, effect.mod, stat.attack, duration.turn, stat.swift
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Wounding Explosion
- ID e versione: `r_wounding_explosion@v1` — Azione — costo 2[Bomba]
- Testo effettivo: Scegli una casella in linea di vista: il tuo Guildmaster infligge 3 danni a tutte le unità nel quadrato 3×3 attorno. Le unità danneggiate non si stappano nel loro prossimo turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Area Small Square (3×3) e unità che non si stappano
- Motivazione dei valori: Costo ed effetto del foglio. Decisione di Peppe del 28 nov 2026: Small Square = 3×3.
- Regole richieste: type.Action, target.none, cost.resources, effect.damageSquare, keyword.champion
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Rage
- ID e versione: `r_rage@v1` — Azione istantanea — costo [Bomba]
- Testo effettivo: Istantanea. Raddoppia l'Attacco di un'unità in linea di vista fino a fine turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Raddoppio dell'Attacco
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Instant, target.any, cost.resources, effect.double
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Motivational Effort
- ID e versione: `r_motivational_effort@v1` — Azione — costo 2[Bomba]
- Testo effettivo: Pesca 3 carte. Poi scarta 2 carte. All'inizio del tuo prossimo turno aggiungi 2 risorse.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Pesca, scarto a scelta e risorse al turno successivo
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.none, cost.resources, effect.draw, effect.discard, effect.resourceNext
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Scraps Trickfire
- ID e versione: `r_scraps_trickfire@v1` — Azione — costo [Bomba]
- Testo effettivo: Il tuo Guildmaster infligge 2 danni a un'unità nemica in linea di vista. Flashback: puoi rigiocarla dagli scarti pagando 2 risorse della gilda rossa; poi esce dal gioco.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Artificers
- Serve a testare: Flashback: rigiocata dagli scarti e poi rimossa dal gioco
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.enemy, cost.resources, effect.damage, keyword.champion
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Emergency Plating
- ID e versione: `r_emergency_plating@v1` — Azione istantanea — costo [Bomba]
- Testo effettivo: Istantanea. Una tua unità in linea di vista ottiene Armor 2 fino a fine turno.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Armor temporaneo
- Motivazione dei valori: Armor 2 per un turno a 1 risorsa.
- Regole richieste: type.Instant, target.own, cost.resources, effect.mod, stat.armor, duration.turn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Overdrive
- ID e versione: `r_overdrive@v1` — Azione istantanea — costo 1[Bomba]
- Testo effettivo: Istantanea. Stappa una tua unità in linea di vista: può muovere e attaccare di nuovo.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Unexhaust: l'unità stappata può muovere e attaccare di nuovo
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: un'unità stappata può attaccare di nuovo.
- Regole richieste: type.Instant, target.own, cost.resources, effect.unexhaust
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

## Gilda gialla

### Dalia Shadowstep
- ID e versione: `gm_dalia@v1` — Guildmaster — costo — — Attacco 2, Salute 20, melee
- Testo effettivo: Corpo a corpo. Attacco 2, Salute 20. Secondo profilo, solo con la variante «doppio profilo»: a distanza Attacco 1. Venomous: quando infligge danni a un'unità le mette un segnalino veleno; un'unità avvelenata subisce 1 danno all'inizio del turno del suo proprietario.
Abilità, una volta per turno, anche in risposta (costo: 1 risorsa gialla): Infligge 1 danni a un'unità in linea di vista.
- Origine: adattamento — reference/Guild References/Spoilers - Yellow/Dalia Shadowstep
- Serve a testare: Ciclo base e abilità propria del Guildmaster, una volta per turno
- Motivazione dei valori: Attacco 2, Salute 20, portata e abilità presi dalla carta spoiler. Costo dell'abilità: 1 risorsa della gilda (il simbolo prima dei due punti).
- Regole richieste: type.Guildmaster, target.none, range.melee, keyword.venomous, ability.activated, effect.damage
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1
- Modello del token: models/daalia.obj

### Essenza gialla
- ID e versione: `res_yellow@v1` — Risorsa — costo —
- Testo effettivo: Resta in gioco. All'inizio del tuo turno produce 1 risorsa gialla.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Modello di risorse F2-09 (ipotesi H1)
- Motivazione dei valori: 1 risorsa a turno: il minimo che fa funzionare F2-09
- Regole richieste: type.Resource, target.none
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Smoke Step (test)
- ID e versione: `y_smoke_step@v1` — Azione istantanea — costo [Stivale]
- Testo effettivo: Istantanea. Sposta il tuo Guildmaster fino a 2 caselle.
- Origine: adattamento — Core set - fase 4: Smoke Step, schivata gratuita (testo originale basato su regole boardless)
- Serve a testare: Spostamento in risposta con una carta nel turno avversario, quando l'unità è tappata
- Motivazione dei valori: Costa 1 invece di 0: quattro schivate gratuite toglierebbero senso al test
- Regole richieste: type.Instant, target.self, cost.resources, effect.reposition
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Toxic Shiv (test)
- ID e versione: `y_toxic_shiv@v1` — Azione istantanea — costo [Stivale]
- Testo effettivo: Istantanea. Infligge 1 danni a un'unità nemica in linea di vista.
- Origine: adattamento — Core set - fase 4: Toxic Shiv, 1 danno + veleno (testo originale basato su regole boardless)
- Serve a testare: Danno istantaneo economico
- Motivazione dei valori: Il veleno è rinviato: resta solo il danno
- Regole richieste: type.Instant, target.enemy, cost.resources, effect.damage
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Polvere accecante (test)
- ID e versione: `y_blinding_dust@v1` — Azione istantanea — costo [Stivale]
- Testo effettivo: Istantanea. Un'unità nemica in linea di vista ottiene -2 Attacco fino a fine turno.
- Origine: nuova proposta — carta di test proposta
- Serve a testare: Risposta al movimento che riduce il danno del combattimento automatico
- Motivazione dei valori: -2 azzera un attacco base per un turno
- Regole richieste: type.Instant, target.enemy, cost.resources, effect.mod, stat.attack, duration.turn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Venom Blades (test)
- ID e versione: `y_venom_blades@v1` — Oggetto — costo 1[Stivale]
- Testo effettivo: Oggetto: assegnalo al tuo Guildmaster. Il Guildmaster ottiene +1 Attacco.
- Origine: adattamento — Core set - fase 4: Venom Blades, oggetto (testo originale basato su regole boardless)
- Serve a testare: Oggetto d'attacco su un Guildmaster in mischia
- Motivazione dei valori: +1 permanente; il veleno è rinviato
- Regole richieste: type.Item, target.none, cost.resources, effect.mod, stat.attack, duration.permanent
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Tagliaborse (test)
- ID e versione: `y_cutpurse@v1` — Alleato — costo [Stivale] — Attacco 1, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Cavallo.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato economico con Swift
- Motivazione dei valori: 1/2 per 1 risorsa
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Lanciacoltelli (test)
- ID e versione: `y_knife_thrower@v1` — Alleato — costo 1[Stivale] — Attacco 1, Salute 3, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 3. Secondo profilo, solo con la variante «doppio profilo»: in mischia Attacco 2. Con i ruoli degli scacchi muove come: Alfiere.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato con doppio profilo (N-05): a distanza 1, in mischia 2
- Motivazione dei valori: 1/3 per 2 risorse; in mischia vale 2 solo con la variante «doppio profilo»
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Guardaspalle (test)
- ID e versione: `y_bodyguard@v1` — Alleato — costo 1[Stivale] — Attacco 1, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 4. Con i ruoli degli scacchi muove come: Pedone.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato difensivo economico
- Motivazione dei valori: 1/4 per 2 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.melee
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Sicario (test)
- ID e versione: `y_assassin@v1` — Alleato — costo 2[Stivale] — Attacco 3, Salute 2, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Regina.
- Origine: nuova proposta — alleato di test proposto (nessuna fonte ne fissa i valori)
- Serve a testare: Alleato fragile con Swift e Attacco alto: colpisce subito
- Motivazione dei valori: 3/2 per 3 risorse
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.swift
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Fogswamps Runner
- ID e versione: `y_fogswamps_runner@v1` — Alleato — costo [Stivale] — Attacco 2, Salute 4, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 4. Con i ruoli degli scacchi muove come: Cavallo. Stealth: entra con un segnalino; il primo attacco contro di lei toglie il segnalino e non fa danni. Venomous: quando infligge danni a un'unità le mette un segnalino veleno; un'unità avvelenata subisce 1 danno all'inizio del turno del suo proprietario.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Stealth e Venomous
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.stealth, keyword.venomous
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Deadly Roofdroppers
- ID e versione: `y_deadly_roofdroppers@v1` — Alleato — costo 2[Stivale] — Attacco 3, Salute 3, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 3, Salute 3. Con i ruoli degli scacchi muove come: Torre. Puoi evocarla accanto a un'unità nemica non Guildmaster e non gialla: quell'unità è distrutta (se sono più d'una, scegli tu).
- Origine: adattamento — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Evocazione accanto a un nemico, che viene distrutto
- Motivazione dei valori: Valori del foglio. Se entra accanto a più nemici validi, il giocatore sceglie quale distruggere.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.ambush
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Rhaltar, the Untamed One
- ID e versione: `y_rhaltar@v1` — Alleato — costo 3[Stivale] — Attacco 2, Salute 6, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 6. Con i ruoli degli scacchi muove come: Regina. Unique: una sola in campo. Flying: attraversa muri, alture e unità e può fermarsi sui muri; la possono attaccare solo le unità con Flying o a distanza (chi è in mischia le restituisce i danni se è lei ad attaccarlo da vicino). Stealth: entra con un segnalino; il primo attacco contro di lei toglie il segnalino e non fa danni. Quando attacca il Guildmaster avversario, l'avversario scarta una carta a caso.
ENTRA: infligge 4 danni al tuo Guildmaster.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Unique, Stealth, Flying, innesco ENTERS e scarto a caso
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, effect.damageOwnGm, keyword.unique, keyword.stealth, keyword.flying, keyword.mugger
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Fogswamps Stalker
- ID e versione: `y_fogswamps_stalker@v1` — Alleato — costo [Stivale] — Attacco 1, Salute 2, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 2. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Alfiere. Stealth: entra con un segnalino; il primo attacco contro di lei toglie il segnalino e non fa danni. Venomous: quando infligge danni a un'unità le mette un segnalino veleno; un'unità avvelenata subisce 1 danno all'inizio del turno del suo proprietario.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Stealth, Swift e Venomous a distanza
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.stealth, keyword.swift, keyword.venomous
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Masked Abomination
- ID e versione: `y_masked_abomination@v1` — Alleato — costo [Stivale] — Attacco 1, Salute 8, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 1, Salute 8. Con i ruoli degli scacchi muove come: Pedone. Movimento -1. Taunt: se chi attacca la vede, le unità senza Taunt adiacenti a lei non possono essere attaccate. Venomous: quando infligge danni a un'unità le mette un segnalino veleno; un'unità avvelenata subisce 1 danno all'inizio del turno del suo proprietario.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Taunt e Venomous con movimento ridotto
- Motivazione dei valori: Valori del foglio.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.venomous, keyword.taunt
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Thieflings Lead
- ID e versione: `y_thieflings_lead@v1` — Alleato — costo 1[Stivale] — Attacco 1, Salute 3, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 3. Swift: può agire nel turno in cui entra. Con i ruoli degli scacchi muove come: Cavallo. Movimento +2. Quando entra in una casella adiacente al Guildmaster avversario puoi scegliere di non attaccare: se lo fai, aggiungi 1 risorsa del colore dell'avversario.
- Origine: adattamento — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Risorsa del colore avversario rinunciando all'attacco
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: al posto di «exhaust», puoi scegliere di non attaccare; se lo fai, aggiungi 1 risorsa del tipo dell'avversario.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, keyword.swift, keyword.thief
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Gutter Informant
- ID e versione: `y_gutter_informant@v1` — Alleato — costo [Stivale] — Attacco 1, Salute 2, ranged
- Testo effettivo: Alleato: evocalo su una casella libera. A distanza. Attacco 1, Salute 2. Con i ruoli degli scacchi muove come: Alfiere.
ENTRA: l'avversario scarta una carta a caso.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Innesco ENTERS: scarto a caso dell'avversario
- Motivazione dei valori: 1/2 per 1 risorsa.
- Regole richieste: type.Ally, target.none, cost.resources, range.ranged, effect.discardRandom
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Crippling Lurker
- ID e versione: `y_crippling_lurker@v1` — Alleato — costo 1[Stivale] — Attacco 2, Salute 3, melee
- Testo effettivo: Alleato: evocalo su una casella libera. Corpo a corpo. Attacco 2, Salute 3. Con i ruoli degli scacchi muove come: Pedone. Stealth: entra con un segnalino; il primo attacco contro di lei toglie il segnalino e non fa danni. Quando infligge danni a un'unità, quella ottiene Movimento -2 fino alla fine del prossimo turno del suo proprietario.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Stealth e rallentamento di chi viene danneggiato
- Motivazione dei valori: 2/3 per 2 risorse; Movimento -2 fino alla fine del prossimo turno del proprietario.
- Regole richieste: type.Ally, target.none, cost.resources, range.melee, keyword.stealth, keyword.crippler
- Preset compatibili: P02, P02a, P02b, P02c, P03, P03b, P01l-copia1

### Pickpocketing
- ID e versione: `y_pickpocketing@v1` — Azione — costo [Stivale]
- Testo effettivo: Guarda la mano dell'avversario e scegli una carta: l'avversario la scarta.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Guardare la mano avversaria e scegliere la carta da far scartare
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.none, cost.resources, effect.pickDiscard
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Invipoison
- ID e versione: `y_invipoison@v1` — Azione — costo [Stivale]
- Testo effettivo: Infligge 1 danni a un'unità in linea di vista. Un'unità in linea di vista ottiene Swift fino a fine turno. Un'unità in linea di vista ottiene +4 Movimento fino a fine turno. Un'unità in linea di vista ottiene +2 Attacco fino a fine turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Danno e potenziamenti sulla stessa unità
- Motivazione dei valori: Costo ed effetto del foglio. I bonus durano fino a fine turno (il foglio non lo dice).
- Regole richieste: type.Action, target.any, cost.resources, effect.damage, effect.mod, stat.swift, duration.turn, stat.move, stat.attack
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Unexpected Comeback
- ID e versione: `y_unexpected_comeback@v1` — Azione — costo [Stivale]
- Testo effettivo: Scegli un'unità nei tuoi scarti: torna in campo sotto il tuo controllo con 1 danno permanente.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Ritorno in campo di un'unità dagli scarti
- Motivazione dei valori: Decisione di Peppe del 28 nov 2026: rientra con 1 danno permanente (un segnalino). Segue le regole normali di evocazione.
- Regole richieste: type.Action, target.none, cost.resources, effect.reanimate
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Steely Knife Backstab
- ID e versione: `y_steely_knife_backstab@v1` — Azione — costo 1[Stivale]
- Testo effettivo: Distruggi un'unità non Guildmaster adiacente al tuo Guildmaster. Stappa il tuo Guildmaster: può muovere e attaccare di nuovo.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Distruzione senza danni e Unexhaust del Guildmaster
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.any, cost.resources, effect.destroy, effect.unexhaust, keyword.nonGm, keyword.nearGm
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Consuming Visions
- ID e versione: `y_consuming_visions@v1` — Azione — costo 2[Stivale]
- Testo effettivo: Costo aggiuntivo: infliggi X danni al tuo Guildmaster. Pesca X+1 carte.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Costo aggiuntivo in Salute del Guildmaster
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.none, cost.resources, effect.drawX
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Obnoxious Volley
- ID e versione: `y_obnoxious_volley@v1` — Azione — costo 2[Stivale]
- Testo effettivo: Fino a 3 unità in linea di vista ricevono un segnalino veleno; quelle che ne avevano già subiscono 2 danni per ogni segnalino che avevano.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Fino a 3 bersagli e segnalini veleno
- Motivazione dei valori: Costo ed effetto del foglio.
- Regole richieste: type.Action, target.any, cost.resources, effect.volley
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Taint
- ID e versione: `y_taint@v1` — Azione — costo [Stivale]
- Testo effettivo: Infligge 1 danni a un'unità in linea di vista di un'altra tua unità. Una tua unità che vede il bersaglio ottiene Venomous fino alla fine del prossimo turno.
- Origine: fonte esistente — Cards - new version.xlsx, foglio Rogues
- Serve a testare: Linea di vista da un'altra tua unità, che ottiene Venomous
- Motivazione dei valori: Costo ed effetto del foglio. Scegli tu quale tua unità, fra quelle che vedono il bersaglio, ottiene Venomous.
- Regole richieste: type.Action, target.any, cost.resources, effect.damage, effect.modMore, stat.venomous, duration.nextTurn, keyword.seenByAlly
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

### Blinding Powder
- ID e versione: `y_blinding_powder@v1` — Azione istantanea — costo [Stivale]
- Testo effettivo: Istantanea. Un'unità nemica in linea di vista ottiene -2 Attacco fino a fine turno.
- Origine: nuova proposta — proposta del 28 nov 2026 per arrivare a 8 unità e 8 azioni per gilda, approvata da Peppe
- Serve a testare: Unica istantanea gialla del set: riduce un attacco in risposta
- Motivazione dei valori: -2 Attacco per un turno a 1 risorsa.
- Regole richieste: type.Instant, target.enemy, cost.resources, effect.mod, stat.attack, duration.turn
- Preset compatibili: P01-9x7, P01, P01b, P01d, P01e, P01g, P01h, P01i, P01j, P01k, P01l, P01m, P01n, P01o, P02, P02a, P02b, P02c, P03, P03a, P03b, P04, P05, P05a, P06, P07, P01l-copia1

## Mazzi

- **Mazzo blu di prova (Wizards)** (`deck_blue` v1), Guildmaster Nebros Clearmind: 9× Essenza blu, 4× Blink Step (test), 4× Dardo arcano (test), 4× Gelo (test), 4× Runic Staff (test)
- **Mazzo blu con alleati (Wizards)** (`deck_blue_alleati` v1), Guildmaster Nebros Clearmind: 9× Essenza blu, 2× Blink Step (test), 2× Dardo arcano (test), 2× Gelo (test), 2× Runic Staff (test), 2× Golem runico (test), 2× Apprendista arcano (test), 2× Sentinella di brina (test), 2× Adepta della scintilla (test)
- **Mazzo blu carte nuove (Wizards)** (`deck_blue_nuove_alleati` v1), Guildmaster Nebros Clearmind: 10× Essenza blu, 1× Tower's Watch, 1× Senet, Hand of the Dean, 1× Acyrem, Dragon Keeper of the Tower, 1× Ordan, Shield of the Dean, 1× Arknum's Librarian, 1× Vortex Adept, 1× Tower's Mender, 1× Stormcaller Novice, 1× Digging in the Tome, 1× Imponent Recall, 1× Unexpected Reverse, 1× Frost, 1× Time Conundrum, 1× Countermove, 1× Fireball, 1× Dismissal
- **Mazzo verde di prova (Hunters)** (`deck_green` v1), Guildmaster Senya Windseeker: 9× Essenza verde, 4× Field Dressing (test), 4× Regrowth (test), 4× Hunter's Net (test), 4× Hunter's Bow (test)
- **Mazzo verde con alleati (Hunters)** (`deck_green_alleati` v1), Guildmaster Senya Windseeker: 9× Essenza verde, 2× Field Dressing (test), 2× Regrowth (test), 2× Hunter's Net (test), 2× Hunter's Bow (test), 2× Segugio (test), 2× Arciere dei boschi (test), 2× Orso dei boschi (test), 2× Esploratrice (test)
- **Mazzo verde carte nuove (Hunters)** (`deck_green_nuove_alleati` v1), Guildmaster Senya Windseeker: 10× Essenza verde, 1× Anointer's Apprentice, 1× Borders Explorer, 1× Uspral, Dragon Keeper of the Hamlet, 1× Nagan, Noxious Dagger, 1× Outpost Guard, 1× Hamlet's Harvester, 1× Hamlet's Trailhound, 1× Wildwind Falconer, 1× Arrest the Advance, 1× Inspiring Faith, 1× Call the Wildwind, 1× Reinforcement Scales, 1× Enlarge, 1× Chromatic Doubling, 1× Hunter's Net, 1× Regrowth
- **Mazzo rosso di prova (Artificers)** (`deck_red` v1), Guildmaster Fiaran Rushblood: 9× Essenza rossa, 4× Thermal Surge (test), 4× Furia della Fucina (test), 4× Rincorsa (test), 4× Flame Gauntlet (test)
- **Mazzo rosso con alleati (Artificers)** (`deck_red_alleati` v1), Guildmaster Fiaran Rushblood: 9× Essenza rossa, 2× Thermal Surge (test), 2× Furia della Fucina (test), 2× Rincorsa (test), 2× Flame Gauntlet (test), 2× Recluta della Fucina (test), 2× Bombarolo (test), 2× Portascudo (test), 2× Lanciere di fiamma (test)
- **Mazzo rosso carte nuove (Artificers)** (`deck_red_nuove_alleati` v1), Guildmaster Fiaran Rushblood: 10× Essenza rossa, 1× Excitable Quick-Stepper, 1× Quick-Stepper of the Foundry, 1× Merkham, Dragon Keeper of the Foundry, 1× Zavi-Kher, Fiery Elementalist, 1× Jittery Coppersmith, 1× Foundry Grenadier, 1× Slagplate Brute, 1× Scrap Scavenger, 1× Pocket Bomb, 1× Determined Charge, 1× Wounding Explosion, 1× Rage, 1× Motivational Effort, 1× Scraps Trickfire, 1× Emergency Plating, 1× Overdrive
- **Mazzo giallo di prova (Rogues)** (`deck_yellow` v1), Guildmaster Dalia Shadowstep: 9× Essenza gialla, 4× Smoke Step (test), 4× Toxic Shiv (test), 4× Polvere accecante (test), 4× Venom Blades (test)
- **Mazzo giallo con alleati (Rogues)** (`deck_yellow_alleati` v1), Guildmaster Dalia Shadowstep: 9× Essenza gialla, 2× Smoke Step (test), 2× Toxic Shiv (test), 2× Polvere accecante (test), 2× Venom Blades (test), 2× Tagliaborse (test), 2× Lanciacoltelli (test), 2× Guardaspalle (test), 2× Sicario (test)
- **Mazzo giallo carte nuove (Rogues)** (`deck_yellow_nuove_alleati` v1), Guildmaster Dalia Shadowstep: 10× Essenza gialla, 1× Fogswamps Runner, 1× Deadly Roofdroppers, 1× Rhaltar, the Untamed One, 1× Fogswamps Stalker, 1× Masked Abomination, 1× Thieflings Lead, 1× Gutter Informant, 1× Crippling Lurker, 1× Pickpocketing, 1× Invipoison, 1× Unexpected Comeback, 1× Steely Knife Backstab, 1× Consuming Visions, 1× Obnoxious Volley, 1× Taint, 1× Blinding Powder
- **Blu a muzzo** (`deck_blue-mio1` v1), Guildmaster Nebros Clearmind: 2× Tower's Watch, 2× Senet, Hand of the Dean, 1× Ordan, Shield of the Dean, 1× Arknum's Librarian, 1× Vortex Adept, 1× Tower's Mender, 1× Stormcaller Novice, 1× Unexpected Reverse, 1× Frost, 1× Fireball, 1× Dismissal, 1× Blink Step (test), 1× Dardo arcano (test), 1× Gelo (test), 1× Runic Staff (test), 1× Golem runico (test), 1× Apprendista arcano (test), 1× Sentinella di brina (test), 1× Adepta della scintilla (test), 3× Countermove, 2× Time Conundrum, 3× Imponent Recall, 4× Digging in the Tome, 20× Essenza blu, 2× Acyrem, Dragon Keeper of the Tower
