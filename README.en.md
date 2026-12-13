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

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
