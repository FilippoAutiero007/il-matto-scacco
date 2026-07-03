# DOCUMENTAZIONE TECNICA - IL MATTO SCACCO

## Indice
1. [Panoramica](#1-panoramica)
2. [Versione Senza Classi](#2-versione-senza-classi)
3. [Versione Con Classi](#3-versione-con-classi)
4. [Modalita di Gioco](#4-modalita-di-gioco)
5. [Classifica e Salvataggio](#5-classifica-e-salvataggio)
6. [Dettaglio Implementazione](#6-dettaglio-implementazione)
7. [Guida alla Compilazione](#7-guida-alla-compilazione)

---

## 1. Panoramica

**Il Matto Scacco** e un gioco di scacchi sviluppato in C# con Windows Forms per .NET Framework 4.6.1. Il progetto e stato realizzato in due versioni parallele:

| Caratteristica | Senza Classi | Con Classi |
|---|---|---|
| Architettura | Flat (tutto in Program.cs) | 3 livelli (BL/DL/Forms) |
| Risorse | Embedded nell'exe | Cartella Resources/ |
| Classifica | File PartiteFatte.txt | Database MySQL |
| Portabilita | Alta (singolo exe) | Media (richiede MySQL) |
| Dimensione exe | ~3.5 MB | ~2.1 MB |
| Manutenibilita | Bassa | Alta |

---

## 2. Versione Senza Classi

### Struttura file

```
Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi/
├── Program.cs                          # Logica di gioco completa (~1750 righe)
├── FrmMenu.cs / .Designer.cs           # Schermata principale
├── FrmModalitaGioco.cs / .Designer.cs  # Selezione modalita
├── FrmInserisciNomi.cs / .Designer.cs  # Inserimento nomi
├── FrmSpazioDiGioco.cs / .Designer.cs  # Tabellone di gioco (~720 righe)
├── FrmClassifica.cs / .Designer.cs     # Classifica
├── FrmArmadietto.cs / .Designer.cs     # Armadietto pezzi
├── FrmImpostazioni.cs / .Designer.cs   # Impostazioni
├── FrmPromozione.cs / .Designer.cs     # Promozione pedone
├── FrmVittoria.cs / .Designer.cs       # Vittoria
├── FrmTutorial.cs / .Designer.cs       # Tutorial
├── Resources/                          # Immagini embedded
└── Il_Matto_Scacco_Autiero_Boccoli.csproj
```

### Program.cs - Funzioni principali

#### Gestione Scacchiera
- `PopolaScacchieraPezzi()` - Inizializza la matrice 3D Scacchiera[8,8,3]
- `PopolaScacchieraPosizioni()` - Assegna coordinate (A1-H8) a ogni cella
- `PopolaScacchieraColori()` - Colori alternati (Bianco/Nero)
- `RicomponiPosizione(i, j)` - Converte indici array in notazione scacchiera
- `TrovaPosizioniInArray(pos, out riga, out col)` - Converte notazione in indici

#### Movimenti Pezzi
- `MossaDelPedonePossibile(da, a)` - Movimento pedone (avanti 1/2, cattura diagonale)
- `MossaDelCavalloPossibile(da, a)` - Movimento a L del cavallo
- `MossaDelAlfierePossibile(da, a)` - Movimento diagonale alfiere
- `MossaDellaTorrePossibile(da, a)` - Movimento rettilineo torre
- `MossaDellaReginaPossibile(da, a)` - Combinazione alfiere + torre
- `MossaDelRePossibile(da, a)` - Una casella in qualsiasi direzione
- `MossaDelPegasoPossibile(da, a)` - Movimento a L (come cavallo) - INNOVATIVA
- `MossaDelSoldatoPossibile(da, a)` - Cattura adiacente 8 direzioni - INNOVATIVA

#### Logica di Gioco
- `MossaPossibile(tipoPezzo, da, a)` - Dispatcher che chiama la funzione corretta
- `MangiaPezzo(da, a)` - Esecuzione cattura
- `MuoviPezzo(da, a)` - Spostamento pezzo sulla matrice
- `MossaArrocco(da, a)` - Gestione arrocco (corto e lungo)
- `ScaccoMatto(colore)` - Rilevamento scacco matto
- `PosizioneMinacciata(pos, colore, ...)` - Verifica se una posizione e minacciata
- `ControlloAPiu(pos, colore, ...)` - Controllo minacce ortogonali (Torre, Regina)
- `ContrlloAPer(pos, colore, ...)` - Controllo minacce diagonali (Alfiere, Regina, Pedone)
- `ControlloAElle(pos, colore, ...)` - Controllo minacce a L (Cavallo, Pegaso)
- `Stallo(colore)` - Rilevamento stallo (nessuna mossa legale senza scacco)

#### Salvataggio e Classifica
- `SalvaVincitoreSuFile(nomeVincitore)` - Scrive su PartiteFatte.txt
- `CaricaPartita(path)` - Carica partita salvata da file

### FrmSpazioDiGioco.cs - Tabellone

#### Gestione Interfaccia
- `CreaScachieraDiPanel()` - Crea griglia 8x8 di Panel per la scacchiera
- `Crea{Peppo}(riga, colonna)` - Posiziona i pezzi sulla scacchiera
- `PezzoMangiato(panel, pannelloPartenza)` - Logica cattura pezzo

#### Eventi Mouse
- `PannelloDiGioco_MouseDown(sender, e)` - Selezione pezzo, evidenziazione (Facilitata)
- `PannelloDiGioco_MouseUp(sender, e)` - Rilascio pezzo, esecuzione mossa

#### Modalita
- `ImpostaModalita(modalita)` - Imposta la modalita di gioco corrente
- `MostraSuggerimentiMosse(posizione)` - Evidenzia mosse possibili (Facilitata)
- `NascondiSuggerimentiMosse()` - Rimuove evidenziazioni
- `AvviaTimerTurno()` - Avvia timer 30 sec (Tempo)
- `FermoTimerTurno()` - Ferma timer
- `AggiornaTimer(sender, e)` - Decrementa contatore, fine turno se scaduto
- `PosizionaModificatori()` - Posiziona 4 caselle random (Dinamica)

#### File PartiteFatte.txt
Formato: `PartitaN,Giocatore1,Giocatore2,Vincitore`

Esempio:
```
Partita1,Luca,Marco,Luca
Partita2,Marco,Luca,Marco
```

### Flusso di gioco

```
FrmMenu
  │
  ▼
FrmModalitaGioco ──► Selezione modalita (Classica/Facilitata/Tempo/Dinamica/Innovativa)
  │
  ▼
FrmInserisciNomi ──► Inserimento nomi giocatori o caricamento partita
  │
  ▼
FrmSpazioDiGioco ──► Partita
  │                    │
  │                    ├─ Scacco Matto? ──► FrmVittoria ──► Salva su file
  │                    ├─ Stallo? ──► Pareggio
  │                    └─ Caricamento partita ──► Ripristina stato
  │
  ▼
FrmClassifica ──► Legge PartiteFatte.txt e mostra punteggi
```

---

## 3. Versione Con Classi

### Architettura a 3 livelli

```
┌─────────────────────────────────────────────────────┐
│  FORMS (UI Layer)                                   │
│  Windows Forms + Event handlers                     │
│  Dipende da: BL                                     │
├─────────────────────────────────────────────────────┤
│  BUSINESS LAYER (BL Layer)                          │
│  Regole di gioco, logica pezzi, validazione mosse   │
│  Dipende da: DL                                     │
├─────────────────────────────────────────────────────┤
│  DATA LAYER (DL Layer)                              │
│  Accesso dati (MySQL via MySqlConnector)            │
│  Dipende da: MySQL Server esterno                   │
└─────────────────────────────────────────────────────┘
```

### Business Layer

#### Set A (BLA/)
| Classe | Descrizione |
|--------|-------------|
| ClsScacchieraBLA | Logica inizializzazione scacchiera |
| ClsAlfiereBL | Movimento diagonale alfiere |
| ClsCavalloBL | Movimento a L cavallo |
| ClsTorreBL | Movimento rettilineo torre |
| ClsReginaBL | Movimento combinato regina |
| ClsReBL | Movimento re + arrocco |
| ClsPedoneBL | Movimento pedone + promozione |
| ClsCentauroBL | Pezzo speciale: Centauro |
| ClsFortezzaBL | Pezzo speciale: Fortezza |
| ClsGuardianoDelTempoBL | Pezzo speciale: GuardianoDelTempo |
| ClsImperatoreBL | Pezzo speciale: Imperatore |
| ClsIpnotistaBL | Pezzo speciale: Ipnotista |
| ClsPegasoBL | Pezzo speciale: Pegaso (movimento a L) |
| ClsReSpecialeBL | Pezzo speciale: ReSpeciale |

#### Set B (BLB/)
| Classe | Descrizione |
|--------|-------------|
| ClsScacchieraBL | Logica secondaria scacchiera |
| ClsAssassinaBL | Pezzo speciale: Assassina |
| ClsAvampostoBL | Pezzo speciale: Avamposto |
| ClsCuratriceBL | Pezzo speciale: Curatrice |
| ClsGiullareBL | Pezzo speciale: Giullare |
| ClsIllusionistaBL | Pezzo speciale: Illusionista |
| ClsOmbraBL | Pezzo speciale: Ombra |
| ClsPortabandieraBL | Pezzo speciale: Portabandiera |
| ClsSoldatoBL | Pezzo speciale: Soldato (cattura adiacente) |
| ClsVisionarioBL | Pezzo speciale: Visionario |

### Data Layer

#### Set A (DLA/)
| Classe | Descrizione |
|--------|-------------|
| ClsScacchieraDLA | Accesso DB per scacchiera |
| ClsAlfiereDL | Accesso DB per alfiere |
| ClsCavalloDL | Accesso DB per cavallo |
| ClsCentauroDL | Accesso DB per centauro |
| ClsPartitaDL | Accesso DB per partite |
| ClsPedoneDL | Accesso DB per pedone |

#### Set B (DLB/)
| Classe | Descrizione |
|--------|-------------|
| ClsScacchieraDL | Accesso DB per scacchiera |
| ClsCasellaDL | Accesso DB per caselle |
| ClsGiocatoreDL | Accesso DB per giocatori |
| ClsPezzoDL | Accesso DB per pezzi |
| ClsReBL (DLB) | Nota: Classe di business logic, non data layer |

### Database MySQL

**Connessione:** `localhost`, utente: `root`, password: `root`, database: `il_matto_scacco`

**Tabelle principali:**
- `Giocatori (Id_Giocatore, Nome)` - Anagrafica giocatori
- `Partite (Id_Partita, Giocatore1, Giocatore2, Vincitore, Data)` - Storico partite

### Differenze chiave rispetto alla versione Senza Classi

1. **Risorse esterne**: La versione con classi carica immagini e suoni dalla cartella `Resources/` a runtime usando `Image.FromFile()`. La versione senza classi ha tutto embedded nell'exe.

2. **Classifica via MySQL**: Usa `MySqlConnector.dll` per connettersi al database locale. La versione senza classi usa file di testo.

3. **Architettura estensibile**: Le classi BL possono essere facilmente estese per aggiungere nuovi pezzi speciali. La gerarchia e:
   - Ogni pezzo speciale ha una classe BL che ne implementa la logica di movimento
   - Ogni pezzo speciale ha una classe DL che ne gestisce il salvataggio su DB
   - I pezzi sono uniti tramite interfacce e classi base

4. **Vittoria per cattura Re**: Nella versione con classi, la partita termina quando un Re viene catturato (non tramite rilevamento scacco matto).

---

## 4. Modalita di Gioco

### Classica
Implementa gli scacchi standard:
- Movimenti pezzi secondo regole FIDE
- Arrocco (corto e lungo)
- Promozione pedone (Regina, Torre, Alfiere, Cavallo)
- Scacco matto / Stallo
- En passant (non implementato)

### Facilitata
Aggiunge evidenziazione delle mosse valide:
1. Giocatore clicca su un pezzo
2. Il sistema calcola tutte le destinazioni raggiungibili
3. Le caselle vengono evidenziate in GreenYellow
4. Giocatore clicca su una casella evidenziata per muovere
5. Se il giocatore clicca su un altro pezzo dello stesso colore, l'evidenziazione cambia

Implementazione:
```
MouseDown: PannelloDiGioco_MouseDown
  → Se modalita Facilitata e pezzo selezionato dello stesso colore:
    → NascondiSuggerimentiMosse() (rimuove vecchie evidenziazioni)
    → MostraSuggerimentiMosse(posizione) (calcola e mostra nuove)
```

### A Tempo
Limite di 30 secondi per mossa:
1. All'inizio del turno di un giocatore, parte un timer di 30 secondi
2. Un label rosso (`lblTimer`) mostra il countdown
3. Se il timer scade, il giocatore perde il turno
4. Il timer si azzera e riparte al cambio turno

Implementazione:
```
AvviaTimerTurno()
  → timerTurno.Interval = 1000
  → secondiRimanenti = 30
  → lblTimer.Visible = true

AggiornaTimer(sender, e) [evento Tick]
  → secondiRimanenti--
  → lblTimer.Text = "Tempo: " + secondiRimanenti + "s"
  → Se secondiRimanenti == 0:
    → FermoTimerTurno()
    → MessageBox("Tempo scaduto! Turno perso.")
    → CambioTurno()
```

### Dinamica
All'inizio della partita vengono generate 4 posizioni casuali sulla scacchiera (escluse le righe 0 e 7 per non coprire la disposizione iniziale). Ogni posizione ha un modificatore:

| Modificatore | Colore | Effetto |
|---|---|---|
| Ghiacciata | LightBlue | Il pezzo scivola (Messaggio informativo) |
| Trappola | Orange | Il pezzo rimane intrappolato (Messaggio informativo) |
| Fango | SandyBrown | Il pezzo rallenta (Messaggio informativo) |

I modificatori non si sovrappongono tra loro ne alla posizione iniziale dei pezzi.

### Innovativa
Sostituisce pezzi standard con versioni speciali:

| Pezzo Standard | Sostituito da | Quanti | Movimento |
|---|---|---|---|
| Cavallo | Pegaso | 1 per colore | Movimento a L (come cavallo) |
| Pedone | Soldato | 1 per colore | Cattura in tutte le 8 caselle adiacenti |

Il Pegaso e il Soldato sono posizionati nelle stesse case di partenza dei pezzi che sostituiscono.

---

## 5. Classifica e Salvataggio

### Senza Classi - File System
La classifica salva su `PartiteFatte.txt` nella cartella dell'eseguibile.

**Formato file:**
```
PartitaN,Giocatore1,Giocatore2,Vincitore
```

**Lettura classifica:**
```
FrmClassifica_Load:
  → Legge tutte le righe di PartiteFatte.txt
  → Per ogni riga: estrae i campi (id, g1, g2, vinc)
  → Conta le vittorie per ogni nome giocatore
  → Ordina per punteggio decrescente
  → Popola ListView con classifica
```

### Con Classi - Database MySQL
La classifica usa connessione a database MySQL.

**Connessione:** `Server=localhost;Database=il_matto_scacco;User=root;Password=root;`

**Schema tabelle:**
```sql
CREATE TABLE IF NOT EXISTS Giocatori (
  Id_Giocatore INT AUTO_INCREMENT PRIMARY KEY,
  Nome VARCHAR(255)
);

CREATE TABLE IF NOT EXISTS Partite (
  Id_Partita INT AUTO_INCREMENT PRIMARY KEY,
  Giocatore1 VARCHAR(255),
  Giocatore2 VARCHAR(255),
  Vincitore VARCHAR(255),
  Data DATETIME
);
```

---

## 6. Dettaglio Implementazione

### Struttura Dati Scacchiera (Senza Classi)

La scacchiera e rappresentata da un array tridimensionale:
```csharp
string[,,] Scacchiera = new string[8, 8, 3];
// [riga, colonna, 0] = Posizione (es. "A1")
// [riga, colonna, 1] = Tipo pezzo (es. "Pedone", "Cavallo", ...)
// [riga, colonna, 2] = Immagine pezzo (es. "PedoneBianco.PNG")
```

E due array paralleli:
```csharp
bool[,] ScacchieraColoriPezzi = new bool[8, 8];  // true = Bianco, false = Nero
Color[,] ScacchieraColori = new Color[8, 8];       // Colori caselle (per ripristino)
```

### Sistema di Coordinate
```
    A  B  C  D  E  F  G  H
8  [0,0] ...            [0,7]  ← riga 0 (Nero)
7  [1,0] ...            [1,7]
6  ...
...
2  ...
1  [7,0] ...            [7,7]  ← riga 7 (Bianco)
```

### Gestione Arrocco
L'arrocco e gestito tramite flag booleani:
- `ReBiancoMosso` / `ReNeroMosso` - Impedisce arrocco se il re e gia stato mosso
- `TorreBiancaDestraMossa` / `TorreNeraDestraMossa` - Arrocco corto (lato Re)
- `TorreBiancaSinistraMossa` / `TorreNeraSinistraMossa` - Arrocco lungo (lato Regina)

### Rilevamento Scacco Matto (Senza Classi)
```
ScaccoMatto(colore):
  → Trova posizione del Re del colore specificato
  → Verifica se la posizione e minacciata (PosizioneMinacciata)
  → Se non minacciata → non e scacco matto
  → Se minacciata:
    → Per ogni pezzo alleato:
      → Per ogni possibile destinazione:
        → Simula la mossa
        → Verifica se dopo la mossa il Re non e piu minacciato
        → Se esiste almeno una mossa che salva il Re → non e scacco matto
    → Se nessuna mossa salva il Re → SCACCO MATTO
```

---

## 7. Guida alla Compilazione

### Prerequisiti
1. Visual Studio 2017 o superiore (Community edition gratuita)
2. .NET Framework 4.6.1 SDK
3. (Solo con classi) MySQL Server + MySqlConnector NuGet package

### Compilare la Versione Senza Classi
```bash
# Con MSBuild
msbuild Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi\Il_Matto_Scacco_Autiero_Boccoli.csproj /p:Configuration=Debug

# Con Visual Studio
# Aprire Il_Matto_Scacco_Autiero_Boccoli.sln
# Tasto destro su Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi → Compila
```

### Compilare la Versione Con Classi
```bash
# Con MSBuild (ripristina prima i pacchetti NuGet)
nuget restore Il_Matto_Scacco_Autiero_Boccoli\Il_Matto_Scacco_Autiero_Boccoli.csproj
msbuild Il_Matto_Scacco_Autiero_Boccoli\Il_Matto_Scacco_Autiero_Boccoli.csproj /p:Configuration=Debug

# Con Visual Studio
# Aprire Il_Matto_Scacco_Autiero_Boccoli.sln
# Build → Compila soluzione
```

### Creare Build Portable
Dopo la compilazione, copiare i file da `bin\Debug\`:

**Senza Classi:**
- `Il_Matto_Scacco_Autiero_Boccoli.exe`
- `Il_Matto_Scacco_Autiero_Boccoli.exe.config`

**Con Classi:**
- `Il_Matto_Scacco_Autiero_Boccoli.exe` + `.config`
- `MySqlConnector.dll`, `System.Memory.dll`, etc.
- Cartella `Resources/` con tutti i PNG
