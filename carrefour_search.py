#!/usr/bin/env python3
"""
Script de búsqueda de datos de contacto y personas de referencia de Carrefour.
Carrefour Contact Data and Reference Persons Search Script.
"""

import argparse
import sys
from typing import List, Dict, Optional


def search_contacts(query: str, location: Optional[str] = None) -> List[Dict]:
    """
    Busca datos de contacto de Carrefour basándose en la consulta y ubicación.
    
    Searches Carrefour contact data based on query and location.
    """
    # Datos simulados de Carrefour (en un caso real, esto conectaría con una API o base de datos)
    # Simulated Carrefour data (in a real case, this would connect to an API or database)
    contacts_db = [
        {
            "nombre": "Carrefour Market Plaza",
            "tipo": "supermercado",
            "telefono": "912345678",
            "email": "info.plaza@carrefour.es",
            "direccion": "Plaza Mayor, 12, 28012 Madrid",
            "persona_referencia": "Maria González",
            "rol": "Gerente"
        },
        {
            "nombre": "Carrefour Express Chueca",
            "tipo": "express",
            "telefono": "918765432",
            "email": "info.chueca@carrefour.es",
            "direccion": "Calle de San Andrés, 5, 28013 Madrid",
            "persona_referencia": "Juan López",
            "rol": "Supervisor"
        },
        {
            "nombre": "Carrefour Hipercor Princesa",
            "tipo": "hipercor",
            "telefono": "914567890",
            "email": "info.princesa@carrefour.es",
            "direccion": "Calle de la Princesa, 51, 28008 Madrid",
            "persona_referencia": "Laura Martínez",
            "rol": "Directora"
        },
        {
            "nombre": "Carrefour Market Gran Vía",
            "tipo": "supermercado",
            "telefono": "917654321",
            "email": "info.granvia@carrefour.es",
            "direccion": "Gran Vía, 52, 28013 Madrid",
            "persona_referencia": "Pedro Sánchez",
            "rol": "Gerente"
        },
    ]
    
    resultados = []
    query_lower = query.lower()
    
    for contacto in contacts_db:
        # Filtrar por nombre y tipo
        # Filter by name and type
        if query_lower in contacto["nombre"].lower() or query_lower in contacto["tipo"].lower():
            if location and location.lower() not in contacto["direccion"].lower():
                continue
            resultados.append(contacto)
    
    return resultados


def search_reference_persons(nombre: str) -> List[Dict]:
    """
    Busca personas de referencia por nombre.
    
    Searches for reference persons by name.
    """
    contacts_db = [
        {
            "nombre": "Carrefour Market Plaza",
            "persona_referencia": "Maria González",
            "rol": "Gerente"
        },
        {
            "nombre": "Carrefour Express Chueca",
            "persona_referencia": "Juan López",
            "rol": "Supervisor"
        },
        {
            "nombre": "Carrefour Hipercor Princesa",
            "persona_referencia": "Laura Martínez",
            "rol": "Directora"
        },
        {
            "nombre": "Carrefour Market Gran Vía",
            "persona_referencia": "Pedro Sánchez",
            "rol": "Gerente"
        },
    ]
    
    resultados = []
    nombre_lower = nombre.lower()
    
    for contacto in contacts_db:
        if nombre_lower in contacto["persona_referencia"].lower():
            resultados.append(contacto)
    
    return resultados


def main():
    parser = argparse.ArgumentParser(
        description="Script de búsqueda de datos de contacto y personas de referencia de Carrefour"
    )
    parser.add_argument(
        "query", help="Término de búsqueda (nombre de tienda, tipo, ubicación)"
    )
    parser.add_argument(
        "--location", "-l", help="Ubicación/ciudad filtrado opcional", default=None
    )
    parser.add_argument(
        "--persona", "-p", help="Buscar persona de referencia especifica", action="store_true"
    )
    
    args = parser.parse_args()
    
    if args.persona:
        resultados = search_reference_persons(args.query)
        if resultados:
            print(f"\nPersonas de referencia que coinciden con '{args.query}':")
            print("=" * 60)
            for r in resultados:
                print(f"Tienda: {r['nombre']}")
                print(f"Persona: {r['persona_referencia']}")
                print(f"Rol: {r['rol']}")
                print("-" * 60)
        else:
            print(f"\nNo se encontraron personas de referencia con '{args.query}'")
    else:
        resultados = search_contacts(args.query, args.location)
        if resultados:
            print(f"\nResultados de búsqueda para '{args.query}':")
            print("=" * 60)
            for r in resultados:
                print(f"Tienda: {r['nombre']}")
                print(f"Tipo: {r['tipo']}")
                print(f"Teléfono: {r['telefono']}")
                print(f"Email: {r['email']}")
                print(f"Dirección: {r['direccion']}")
                print(f"Persona de referencia: {r['persona_referencia']}")
                print(f"Rol: {r['rol']}")
                print("-" * 60)
        else:
            print(f"\nNo se encontraron resultados para '{args.query}'")


if __name__ == "__main__":
    main()