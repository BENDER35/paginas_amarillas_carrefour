# Carrefour Contact Search Script

## Deskribapena
Carrefour contactu-aren eta persona-reference Daten sbiltzeneko scriptua.
Windows (.NET) eta Linux (Java) operationalgarentzat compatibol.

## Euspezapena
- Nastearen edo soilketaren arabera bilatu
- Udaharreno/eltzearenILTERako filtroa
- Persona-reference sbiltzen
- Hametara-platforma: Windows (.NET) eta Linux (Java)

## Hasiera
### .NET bidea (Windows):
```bash
cd CarrefourSearch
dotnet run -- "<galdetagailua>" [--location "<udaberria>"] [--persona]
```

### Java bidea (Linux):
```bash
cd java
javac CarrefourSearch.java
java CarrefourSearch "<galdetagailua>" [--location "<udaberria>"] [--persona]
```

## Adibideak

### Naste sbiltzen:
- `dotnet run -- "Plaza"` edo `java CarrefourSearch "Plaza"`
- "Plaza" naizketan bidea ikusten da

### Udaharreno bidea:
- `dotnet run -- "Plaza" --location "Madrid"` edo `java CarrefourSearch "Plaza" --location "Madrid"`

### Persona-reference sbiltzen:
- `dotnet run -- "Maria" --persona` edo `java CarrefourSearch "Maria" --persona`

## Projekts eleburua
```
/paginas_amarillas_carrefour/
│
├── carrefour_search.py    # Python soluzioaren oinarrizko jarraipena
├── dotnet/               # Windows baptzearentzat .NET
│   └── CarrefourSearch/  # C# .NET projets
│
├── java/                 # Linux baptzearentzat Java
│   └── CarrefourSearch.java
│
├── README.md             # Deskribapen Spaildunaren araberakoa
├── README.en.md          # Ingeles deskribapen hori
├── README.eu.md          # Euskera deskribapen hori
└── README.bs.md          # Bable (Asturianu) deskribapen hori
```