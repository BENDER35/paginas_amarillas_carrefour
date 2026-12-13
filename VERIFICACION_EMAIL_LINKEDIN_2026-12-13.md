# Verificación email + LinkedIn — paginas_amarillas_carrefour (v1.1.0, 2026-12-13)

Actualización masiva de la serie `paginas_amarillas_*`: búsqueda por correo y LinkedIn, verificación de correos e importación desde `sc_env_can (open)/enviados.json`.

- LinkedIn corporativo asignado: `https://www.linkedin.com/company/carrefour`
- Filas con LinkedIn tras la actualización: 0
- Correos con MX correcto en esta pasada: 0
- Correos importados desde enviados.json: 0

## Ficheros de datos

- Base creada desde el código: 4 correos (info.chueca@carrefour.es, info.granvia@carrefour.es, info.plaza@carrefour.es, info.princesa@carrefour.es)

## Avisos

- Los contactos incrustados en carrefour_search.py son simulados (info.plaza@carrefour.es etc.). Marcados como simulados; sustituir por datos oficiales.
- Base de datos creada extrayendo los correos que ya constaban en el codigo (sin anadir ninguno nuevo).

## Idiomas de documentación

- es: `README.md`
- en: `README.en.md`
- eu: `README.eu.md`
- ast: `README.ast.md`

## Búsqueda por correo / LinkedIn

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```


Nota: `email_verificacion` = `ok_mx` (sintaxis + MX), `sintaxis_ok_sin_mx`, `sintaxis_invalida` o `sin_correo_publicado`. La titularidad de los correos importados desde enviados.json se infiere del localpart/dominio y debe confirmarse en la fuente oficial. No se han añadido perfiles personales de LinkedIn sin verificación concluyente.
