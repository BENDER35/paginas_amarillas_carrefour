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

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.
