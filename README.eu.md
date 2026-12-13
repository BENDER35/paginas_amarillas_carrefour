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

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
