# IL MATTO SCACCO

**Il Matto Scacco** e un gioco di scacchi innovativo sviluppato in C# con Windows Forms (.NET Framework) da Autiero e Boccoli. Rispetto agli scacchi tradizionali, introduce nuovi pezzi speciali, caselle con effetti, modalita di gioco alternative e connessione a database MySQL.

## Autori

- **Filippo Autiero**
- **Boccoli**

## Repository GitHub

Questo repository e stato migrato da GitLab a GitHub. Contiene il sorgente del gioco con le classi (versione BLA/BLB/DLA/DLB).

## Stato del progetto

- **Versione con classi (questa repo):** NON funzionante. Il codice e strutturato con una architettura a 3 livelli (BLA/BLB business logic, DLA/DLB data layer) ma il gioco non e completo e non parte.
- **Versione senza classi (archivio):** FUNZIONANTE. Il gioco si avvia e si puo giocare, ma **la classifica (leaderboard) non funziona** a causa di problemi di connessione al database MySQL.
- **Versione Portable (releases/Portable/):** Build eseguibile pronta all'uso, stessa situazione della versione senza classi.

## Struttura del repository

```
├── Il_Matto_Scacco_Autiero_Boccoli/    # Sorgente C# del progetto
│   ├── BLA/                            # Business Logic - Set A (Alfiere, Cavallo, Centauro, ...)
│   ├── BLB/                            # Business Logic - Set B (Assassina, Avamposto, ...)
│   ├── DLA/                            # Data Layer - Set A
│   ├── DLB/                            # Data Layer - Set B
│   ├── Frm*.cs                         # Forms dell'interfaccia utente
│   └── Resources/                      # Immagini e risorse grafiche
├── releases/
│   ├── Portable/                       # Build eseguibile portatile
│   ├── Versione_con_classi/            # ZIP con documentazione e DB (versione con classi)
│   └── Versione_senza_classi/          # ZIP della versione funzionante senza classi
├── archivio/                           # Altri archivi e versioni di backup
├── Il_Matto_Scacco_Autiero_Boccoli.sln # File di soluzione Visual Studio
├── packages.config                     # Dipendenze NuGet
└── README.md
```

## Pezzi speciali

### Set A
Centauro, Fortezza, GuardianoDelTempo, Imperatore, Ipnotista, Pegaso, ReSpeciale

### Set B
Assassina, Avamposto, Curatrice, Giullare, Illusionista, Ombra, Portabandiera, Soldato, Visionario

## Modalita di gioco

- Classica
- Dinamica
- Innovativa
- A tempo
- Facilitata

## Requisiti

- .NET Framework (specificato nel file .sln)
- MySQL Server (per la classifica e salvataggio dati)
- Visual Studio (per compilare il progetto)

## Come eseguire

1. Aprire `Il_Matto_Scacco_Autiero_Boccoli.sln` con Visual Studio.
2. Ripristinare i pacchetti NuGet.
3. Compilare ed eseguire (F5).

Per la versione funzionante, estrarre `releases/Versione_senza_classi/` ed eseguire il .exe.

## Problemi noti

- La classifica (FrmClassifica) non si connette al database MySQL.
- La versione con classi (BLA/BLB/DLA/DLB) non e completa e non si avvia correttamente.
- Il progetto originale era ospitato su GitLab ed e stato spostato su GitHub per continuita.
