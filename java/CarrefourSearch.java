import java.util.*;

public class CarrefourSearch {
    // Datos simulados de Carrefour (en un caso real, esto conectaría con una API o base de datos)
    // Simulated Carrefour data (in a real case, this would connect to an API or database)
    private static final List<Contacto> CONTACTS_DB = new ArrayList<>(Arrays.asList(
        new Contacto("Carrefour Market Plaza", "supermercado", "912345678", "info.plaza@carrefour.es", 
                     "Plaza Mayor, 12, 28012 Madrid", "Maria González", "Gerente"),
        new Contacto("Carrefour Express Chueca", "express", "918765432", "info.chueca@carrefour.es",
                     "Calle de San Andrés, 5, 28013 Madrid", "Juan López", "Supervisor"),
        new Contacto("Carrefour Hipercor Princesa", "hipercor", "914567890", "info.princesa@carrefour.es",
                     "Calle de la Princesa, 51, 28008 Madrid", "Laura Martínez", "Directora"),
        new Contacto("Carrefour Market Gran Vía", "supermercado", "917654321", "info.granvia@carrefour.es",
                     "Gran Vía, 52, 28013 Madrid", "Pedro Sánchez", "Gerente")
    ));

    public static void main(String[] args) {
        System.out.println("Carrefour Contact Data Search - Java Version");
        System.out.println("=".repeat(60));

        if (args.length == 0) {
            System.out.println("Uso: java CarrefourSearch <consulta> [--location <ciudad>] [--persona]");
            System.out.println("Prueba: java CarrefourSearch \"Plaza\"");
            return;
        }

        String query = args[0];
        String location = null;
        boolean searchPersona = false;

        for (int i = 1; i < args.length; i++) {
            if (args[i].equals("--location") || args[i].equals("-l")) {
                location = args[++i];
            } else if (args[i].equals("--persona") || args[i].equals("-p")) {
                searchPersona = true;
            }
        }

        if (searchPersona) {
            var resultados = searchReferencePersons(query);
            if (!resultados.isEmpty()) {
                System.out.println("\nPersonas de referencia que coinciden con '" + query + "':");
                System.out.println("=".repeat(60));
                for (var r : resultados) {
                    System.out.println("\nTienda: " + r.nombre);
                    System.out.println("Persona: " + r.personaReferencia);
                    System.out.println("Rol: " + r.rol);
                }
            } else {
                System.out.println("\nNo se encontraron personas de referencia con '" + query + "'");
            }
        } else {
            var resultados = searchContacts(query, location);
            if (!resultados.isEmpty()) {
                System.out.println("\nResultados de búsqueda para '" + query + "':");
                System.out.println("=".repeat(60));
                for (var r : resultados) {
                    System.out.println("\nTienda: " + r.nombre);
                    System.out.println("Tipo: " + r.tipo);
                    System.out.println("Teléfono: " + r.telefono);
                    System.out.println("Email: " + r.email);
                    System.out.println("Dirección: " + r.direccion);
                    System.out.println("Persona de referencia: " + r.personaReferencia);
                    System.out.println("Rol: " + r.rol);
                }
            } else {
                System.out.println("\nNo se encontraron resultados para '" + query + "'");
            }
        }
    }

    private static List<Contacto> searchContacts(String query, String location) {
        var resultados = new ArrayList<Contacto>();
        String queryLower = query.toLowerCase();

        for (var contacto : CONTACTS_DB) {
            if (contacto.nombre.toLowerCase().contains(queryLower) ||
                contacto.tipo.toLowerCase().contains(queryLower)) {
                if (location != null && !contacto.direccion.toLowerCase().contains(location.toLowerCase())) {
                    continue;
                }
                resultados.add(contacto);
            }
        }
        return resultados;
    }

    private static List<Contacto> searchReferencePersons(String nombre) {
        var resultados = new ArrayList<Contacto>();
        String nombreLower = nombre.toLowerCase();

        for (var contacto : CONTACTS_DB) {
            if (contacto.personaReferencia.toLowerCase().contains(nombreLower)) {
                resultados.add(contacto);
            }
        }
        return resultados;
    }

    // Registro para datos de contacto
    public static class Contacto {
        public String nombre;
        public String tipo;
        public String telefono;
        public String email;
        public String direccion;
        public String personaReferencia;
        public String rol;

        public Contacto(String nombre, String tipo, String telefono, String email,
                        String direccion, String personaReferencia, String rol) {
            this.nombre = nombre;
            this.tipo = tipo;
            this.telefono = telefono;
            this.email = email;
            this.direccion = direccion;
            this.personaReferencia = personaReferencia;
            this.rol = rol;
        }
    }
}
