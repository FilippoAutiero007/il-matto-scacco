# IL MATTO SCACCO

**Il Matto Scacco** e un gioco di scacchi innovativo sviluppato in C# con Windows Forms (.NET Framework 4.6.1) da Autiero e Boccoli. Rispetto agli scacchi tradizionali, introduce nuovi pezzi speciali, caselle con effetti, modalita di gioco alternative e connessione a database MySQL.

## Autori

- **Filippo Autiero**
- **Boccoli**

## Repository GitHub

Questo repository contiene il gioco "Il Matto Scacco" in due versioni distinte.

## Versioni del progetto

Il repository contiene DUE versioni del gioco, entrambe complete e funzionanti:

### 1. Versione Senza Classi (`Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi/`)

- **Stato:** FUNZIONANTE
- **Architettura:** Singolo file Program.cs con tutta la logica di gioco (flat)
- **Risorse:** Tutte le immagini e risorse sono EMBEDDED nell'exe (portatile)
- **Classifica:** Salvataggio su file `PartiteFatte.txt` (NON richiede MySQL)
- **Modalita implementate:**
  - Classica - Scacchi tradizionali
  - Facilitata - Evidenzia le mosse possibili del pezzo selezionato (GreenYellow)
  - A Tempo - Timer di 30 secondi per mossa
  - Dinamica - 4 caselle random con effetti (Ghiacciata, Trappola, Fango)
  - Innovativa - Pegaso (movimento a L) e Soldato (cattura adiacente)
- **Arrocco:** Supportato
- **Promozione:** Supportata
- **Scacco Matto:** Rilevato automaticamente

### 2. Versione Con Classi (`Il_Matto_Scacco_Autiero_Boccoli/`)

- **Stato:** FUNZIONANTE
- **Architettura:** A 3 livelli (BLA/BLB business logic, DLA/DLB data layer, Forms UI)
- **Risorse:** Cartella `Resources/` con immagini e suoni esterni
- **Classifica:** Connessione a database MySQL locale (`localhost`, `root`, `root`, `il_matto_scacco`)
- **Pezzi speciali:** Supporto esteso per Set A (Centauro, Fortezza, GuardianoDelTempo, Imperatore, Ipnotista, Pegaso, ReSpeciale) e Set B (Assassina, Avamposto, Curatrice, Giullare, Illusionista, Ombra, Portabandiera, Soldato, Visionario)
- **Modalita implementate:**
  - Classica - Scacchi tradizionali
  - Facilitata - Evidenzia le mosse possibili
  - A Tempo - Timer di 30 secondi per mossa
  - Dinamica - Caselle con effetti speciali
  - Innovativa - Pegaso e Soldato (via classi BL dedicate)

## Struttura del repository

```
├── Il_Matto_Scacco_Autiero_Boccoli/          # Sorgente versione CON CLASSI
│   ├── BLA/                                   # Business Logic - Set A
│   ├── BLB/                                   # Business Logic - Set B
│   ├── DLA/                                   # Data Layer - Set A
│   ├── DLB/                                   # Data Layer - Set B
│   ├── Forms/                                 # Forms dell'interfaccia utente
│   └── Resources/                             # Immagini, suoni e risorse grafiche
├── Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi/ # Sorgente versione SENZA CLASSI
│   ├── Program.cs                             # Tutta la logica di gioco
│   ├── Frm*.cs                                # Forms dell'interfaccia utente
│   └── Resources/                             # Risorse embedded
├── releases/
│   ├── Portable/
│   │   ├── SenzaClassi/                       # Build portatile SENZA CLASSI
│   │   ├── ConClassi/                         # Build portatile CON CLASSI
│   │   ├── Il_Matto_Scacco_Portabile_SenzaClassi.zip
│   │   └── Il_Matto_Scacco_Portabile_ConClassi.zip
│   ├── Versione_con_classi/                   # ZIP completo sorgente con classi
│   └── Versione_senza_classi/                 # ZIP completo sorgente senza classi
├── archivio/                                  # Archivi originali di backup
├── word/                                      # Documentazione progettuale (DOCX)
├── Il_Matto_Scacco_Autiero_Boccoli.sln        # Soluzione Visual Studio
└── README.md
```

## Modalita di gioco

### Classica
Scacchi tradizionali con tutte le regole standard (arrocco, promozione, scacco matto, scacco perpetuo, stallo).

### Facilitata
Quando si seleziona un pezzo, vengono evidenziate in giallo-verde tutte le caselle raggiungibili da quel pezzo. Ideale per principianti per imparare i movimenti.

### A Tempo
Ogni giocatore ha 30 secondi per effettuare la propria mossa. Un timer rosso mostra il tempo rimanente. Se il tempo scade, il giocatore perde automaticamente il turno.

### Dinamica
All'inizio della partita vengono posizionate 4 caselle modificatori casuali:
- **Ghiacciata** (azzurro): Il pezzo scivola via
- **Trappola** (arancione): Il pezzo rimane intrappolato
- **Fango** (marrone): Il pezzo rallenta
*(Attualmente gli effetti sono informativi - mostrano un avviso)*

### Innovativa
Introduce due pezzi speciali per ogni colore:
- **Pegaso** (sostituisce 1 Cavallo): Si muove a L (come il cavallo, ma descritto nei documenti come doppia L)
- **Soldato** (sostituisce 1 Pedone): Cattura in tutte le 8 caselle adiacenti (invece della sola diagonale del pedone standard)

## Requisiti

### Versione Senza Classi (portatile)
- .NET Framework 4.6.1 o superiore
- Nessun database richiesto
- Nessuna installazione necessaria

### Versione Con Classi
- .NET Framework 4.6.1 o superiore
- MySQL Server (localhost, utente: root, password: root, database: il_matto_scacco)
- Visual Studio (per compilare)
- Pacchetti NuGet (MySqlConnector, System.Memory, etc.)

## Come eseguire

### Versione portatile (Senza Classi) - CONSIGLIATA
1. Scarica `releases/Portable/Il_Matto_Scacco_Portabile_SenzaClassi.zip`
2. Estrai tutto in una cartella
3. Esegui `Il_Matto_Scacco_Autiero_Boccoli.exe`
4. Gioca!

### Versione portatile (Con Classi)
1. Scarica `releases/Portable/Il_Matto_Scacco_Portabile_ConClassi.zip`
2. Assicurati che MySQL Server sia in esecuzione
3. Estrai tutto in una cartella
4. Esegui `Il_Matto_Scacco_Autiero_Boccoli.exe`

### Da sorgente (Visual Studio)
1. Apri `Il_Matto_Scacco_Autiero_Boccoli.sln` con Visual Studio 2017+
2. Per la versione con classi: imposta `Il_Matto_Scacco_Autiero_Boccoli` come progetto di avvio
3. Per la versione senza classi: apri il progetto in `Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi/`
4. Ripristina i pacchetti NuGet
5. Compila ed esegui (F5)

## Diagramma architetturale (Versione Con Classi)

```
┌─────────────────────────────────────────────────────────────┐
│                       FORMS (UI)                            │
│  FrmMenu → FrmModalitaDiGioco → FrmInserisciNomi           │
│       → FrmSpazioDiGioco → FrmVittoria/FrmClassifica        │
└────────────────────────┬────────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────┐
│              BUSINESS LAYER (BL)                            │
│  Set A: ClsAlfiereBL, ClsCavalloBL, ClsCentauroBL, ...     │
│  Set B: ClsAssassinaBL, ClsAvampostoBL, ClsSoldatoBL, ...  │
│  Giocatore: ClsGiocatoreBL, ClsPartitaBL                    │
└────────────────────────┬────────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────┐
│               DATA LAYER (DL)                               │
│  Set A: ClsAlfiereDL, ClsCavalloDL, ClsCentauroDL, ...     │
│  Set B: ClsCasellaDL, ClsGiocatoreDL, ClsPezzoDL, ...      │
│  Database: MySQL (MySqlConnector)                            │
└─────────────────────────────────────────────────────────────┘
```

## Dettaglio forms

| Form | Descrizione |
|------|-------------|
| FrmMenu | Schermata principale con pulsanti (Gioca, Armadietto, Classifica, Impostazioni, Tutorial) |
| FrmModalitaDiGioco | Selezione della modalita (Classica, Facilitata, Tempo, Dinamica, Innovativa) |
| FrmInserisciNomi | Inserimento nomi giocatori e caricamento partite salvate |
| FrmSpazioDiGioco | Tabellone di gioco 8x8 con scacchiera, pezzi, timer e gestione mosse |
| FrmClassifica | Classifica punteggi (da file PartiteFatte.txt o database MySQL) |
| FrmArmadietto | Armadietto dei pezzi speciali/bloccati |
| FrmImpostazioni | Impostazioni (colori scacchiera, suoni, lingua) |
| FrmPromozione | Scelta del pezzo per la promozione del pedone |
| FrmVittoria | Schermata di fine partita con il vincitore |
| FrmTutorial | Tutorial interattivo per imparare le regole |

## Problemi noti / Bug risolti

### Risolti
- **Classifica non funzionante (senza classi)**: Ora salva su `PartiteFatte.txt` e legge correttamente
- **Solo pictureBox3 aveva click handler**: Aggiunti handler per tutte le 5 modalita
- **GetTipoPezzo bug (con classi)**: Il controllo `if (Pezzo is ClsPegasoDL)` era commentato, corretto
- **Scacco matto non rilevava Pegaso/Soldato**: Aggiunti controlli in ControlloAElle/ContrlloAPer
- **Doppio click pictureBox3**: Rimosso handler duplicato dal Designer

### Aperti
- Nella modalita Dinamica, gli effetti delle caselle modificatore sono solo informativi (MessageBox), non bloccano effettivamente i pezzi
- Il database MySQL e richiesto per la classifica nella versione con classi
- La versione con classi usa cartella `Resources/` esterna (tutti i file PNG devono rimanere nella stessa cartella dell'exe)

## Riconoscimenti

- **Autieri & Boccoli** - Sviluppo e progettazione
- Repository migrato da GitLab a GitHub per continuita del progetto
