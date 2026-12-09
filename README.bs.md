# Carrefour Contact Search Script

## Definición
Script pa busqueda de datos de contactu y personaxes de referencia de Carrefour.
Compatible con Windows (.NET) y Linux (Java).

## Característiques
- Búsqueda pol nome de tienda o tipu
- Filtru por ubidá/Ciudá
- Búsqueda de personaxes de referencia
- Plataforma cruzada: Windows (.NET) y Linux (Java)

## Uso

### Versión .NET (Windows)
```bash
cd CarrefourSearch
dotnet run -- "<consulta>" [--location "<ciudá>"] [--persona]
```

### Versión Java (Linux)
```bash
cd java
javac CarrefourSearch.java
java CarrefourSearch "<consulta>" [--location "<ciudá>"] [--persona]
```

## Exemplos

### Búsqueda pol tienda:
- `dotnet run -- "Plaza"` o `java CarrefourSearch "Plaza"`
- Busca tiendas col "Plaza" pol nome

### Búsqueda col ubidá:
- `dotnet run -- "Plaza" --location "Madrid"` o `java CarrefourSearch "Plaza" --location "Madrid"`

### Búsqueda de persona de referencia:
- `dotnet run -- "Maria" --persona` o `java CarrefourSearch "Maria" --persona`

## Estructura del Proiyecto
```
/paginas_amarillas_carrefour/
│
├── carrefour_search.py    # Versión Python (base)
├── dotnet/               # Proiyecto .NET pa Windows
│   └── CarrefourSearch/  # Proiyecto C# .NET
│
├── java/                 # Proiyecto Java pa Linux
│   └── CarrefourSearch.java
│
├── README.md             # Documentación en Xpañol
├── README.en.md          # Documentación en Inglé
├── README.eu.md          # Documentación en Euskera
└── README.bs.md          # Documentación en Bable (Asturianu)
```