# Carrefour Contact Search Script

## Descripción
Script para buscar datos de contacto y personas de referencia de Carrefour.Compatible con Windows (.NET) y Linux (Java).

## Características
- Búsqueda por nombre de tienda o tipo
- Filtrado por ubicación/ciudad
- Búsqueda de personas de referencia
- Multiplataforma: Windows (.NET) y Linux (Java)

## Uso

### Versión .NET (Windows)
```bash
cd CarrefourSearch
dotnet run -- "<consulta>" [--location "<ciudad>"] [--persona]
```

### Versión Java (Linux)
```bash
cd java
javac CarrefourSearch.java
java CarrefourSearch "<consulta>" [--location "<ciudad>"] [--persona]
```

## Ejemplos

### Búsqueda por tienda:
- `dotnet run -- "Plaza"` o `java CarrefourSearch "Plaza"`
- Busca tiendas con "Plaza" en el nombre

### Búsqueda con ubicación:
- `dotnet run -- "Plaza" --location "Madrid"` o `java CarrefourSearch "Plaza" --location "Madrid"`

### Búsqueda de persona de referencia:
- `dotnet run -- "Maria" --persona` o `java CarrefourSearch "Maria" --persona`

## Estructura del Proyecto
```
/paginas_amarillas_carrefour/
│
├── carrefour_search.py    # Versión Python (base)
├── dotnet/               # Proyecto .NET para Windows
│   └── CarrefourSearch/  # Proyecto C# .NET
│
├── java/                 # Proyecto Java para Linux
│   └── CarrefourSearch.java
│
├── README.md             # Esta documentación (Español)
├── README.en.md          # English documentation
├── README.eu.md          # Euskera documentation
└── README.bs.md          # Bable (Asturiano) documentation
```