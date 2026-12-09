# Carrefour Contact Search Script

## Description
Script for searching Carrefour contact data and reference persons.
Compatible with Windows (.NET) and Linux (Java).

## Features
- Search by store name or type
- Location/city filtering
- Reference person search
- Cross-platform: Windows (.NET) and Linux (Java)

## Usage

### .NET Version (Windows)
```bash
cd CarrefourSearch
dotnet run -- "<query>" [--location "<city>"] [--persona]
```

### Java Version (Linux)
```bash
cd java
javac CarrefourSearch.java
java CarrefourSearch "<query>" [--location "<city>"] [--persona]
```

## Examples

### Store search:
- `dotnet run -- "Plaza"` or `java CarrefourSearch "Plaza"`
- Searches for stores with "Plaza" in the name

### Search with location:
- `dotnet run -- "Plaza" --location "Madrid"` or `java CarrefourSearch "Plaza" --location "Madrid"`

### Reference person search:
- `dotnet run -- "Maria" --persona` or `java CarrefourSearch "Maria" --persona`

## Project Structure
```
/paginas_amarillas_carrefour/
│
├── carrefour_search.py    # Python version (base)
├── dotnet/               # .NET project for Windows
│   └── CarrefourSearch/  # C# .NET project
│
├── java/                 # Java project for Linux
│   └── CarrefourSearch.java
│
├── README.md             # Spanish documentation
├── README.en.md          # English documentation
├── README.eu.md          # Euskera documentation
└── README.bs.md          # Bable (Asturian) documentation
```