# IL MATTO SCACCO

**Il Matto Scacco** is a custom chess game built in C# with Windows Forms (.NET Framework 4.6.1) by Filippo Autiero and Boccoli. Alongside traditional chess, it introduces special pieces, effect tiles, alternative game modes, and MySQL leaderboard support.

## Authors

- **Filippo Autiero**
- **Boccoli**

## Project Versions

This repository includes two complete, working versions of the game:

### 1. Flat Version (`Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi/`)
- **Status:** Working
- **Architecture:** Single `Program.cs` game loop + `Frm*.cs` forms
- **Resources:** Embedded inside the `.exe` (portable)
- **Leaderboard:** Saved locally to `PartiteFatte.txt` (no MySQL required)
- **Modes:** Classic, Facilitated (highlights legal moves), Timed (30s/move), Dynamic (4 random effect tiles: Ice, Trap, Mud), Innovative (Pegasus L-move & Soldier adjacent capture)
- **Rules:** Supports castling, pawn promotion, and automatic checkmate detection

### 2. Class-Based Version (`Il_Matto_Scacco_Autiero_Boccoli/`)
- **Status:** Working
- **Architecture:** 3-tier (`BLA`/`BLB` business logic, `DLA`/`DLB` data layer, `Forms` UI)
- **Resources:** External `Resources/` folder (images and audio)
- **Leaderboard:** Local MySQL database (`localhost`, user `root`, password `root`, db `il_matto_scacco`)
- **Special Pieces:** Extended support for Set A (`Centauro`, `Fortezza`, `GuardianoDelTempo`, `Imperatore`, `Ipnotista`, `Pegaso`, `ReSpeciale`) and Set B (`Assassina`, `Avamposto`, `Curatrice`, `Giullare`, `Illusionista`, `Ombra`, `Portabandiera`, `Soldato`, `Visionario`)

## Repository Structure

```
├── Il_Matto_Scacco_Autiero_Boccoli/            # Class-based source code (3-tier)
├── Il_Matto_Scacco_Autiero_Boccoli_SenzaClassi/# Flat source code (embedded resources)
├── releases/                                   # Portable builds & source archives
├── word/                                       # Project documentation (DOCX)
├── Il_Matto_Scacco_Autiero_Boccoli.sln         # Visual Studio solution
└── README.md
```

## Requirements

- Windows OS with .NET Framework 4.6.1+
- Visual Studio 2017+ (to build from source) and NuGet packages (`MySqlConnector`, `System.Memory`, etc.)
- MySQL Server (required only for the class-based version leaderboard)

## How to Run

### Portable Version (No-Classes — Recommended)
1. Download `releases/Portable/Il_Matto_Scacco_Portabile_SenzaClassi.zip`
2. Extract all files into a folder
3. Run `Il_Matto_Scacco_Autiero_Boccoli.exe`

### Portable Version (Class-Based)
1. Ensure MySQL Server is running locally
2. Download and extract `releases/Portable/Il_Matto_Scacco_Portabile_ConClassi.zip`
3. Run `Il_Matto_Scacco_Autiero_Boccoli.exe`

### From Source (Visual Studio)
1. Open `Il_Matto_Scacco_Autiero_Boccoli.sln`
2. Select either project as the startup project, restore NuGet packages, and press **F5** to build and run.
