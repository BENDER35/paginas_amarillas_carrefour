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

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`carrefour_search.py`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-carrefour.cmd` / `windows/paginas-amarillas-carrefour.ps1`, o el proyecto .NET: `dotnet/CarrefourSearch/CarrefourSearch.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-carrefour.ps1 --list` · `windows\paginas-amarillas-carrefour.cmd` |
| Android (APK) | `android/paginas-amarillas-carrefour.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-carrefour.sh` | `bash termux/paginas-amarillas-carrefour.sh --install` · `bash termux/paginas-amarillas-carrefour.sh --list` · `bash termux/paginas-amarillas-carrefour.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas_amarillas_carrefour · GitLab: https://gitlab.com/BENDER_5000/paginas_amarillas_carrefour
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
