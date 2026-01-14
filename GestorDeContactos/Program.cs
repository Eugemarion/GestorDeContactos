using GestorDeContactos;

ContactoRepository repo = new ContactoRepository();

bool continuar = true;

while (continuar)
{
    Console.WriteLine("=== GESTOR DE CONTACTOS ===");
    Console.WriteLine("1. Crear contacto");
    Console.WriteLine("2. Listar contactos");
    Console.WriteLine("3. Buscar contacto");
    Console.WriteLine("4. Filtrar por etiqueta");
    Console.WriteLine("5. Editar contacto");
    Console.WriteLine("6. Eliminar contacto");
    Console.WriteLine("7. Salir");
    Console.Write("Opción: ");

    string opcion = Console.ReadLine();
    Console.WriteLine();

    switch (opcion)
    {
        case "1":
            CrearContacto(repo);
            break;
        case "2":
            ListarContactos(repo);
            break;
        case "3":
            BuscarContactos(repo);
            break;
        case "4":
            FiltrarPorEtiqueta(repo);
            break;
        case "5":
            EditarContacto(repo);
            break;
        case "6":
            EliminarContacto(repo);
            break;
        case "7":
            continuar = false;
            break;


        default:
            Console.WriteLine("Opción inválida.");
            break;
    }

    Console.WriteLine();
}

void CrearContacto(ContactoRepository repo)
{
    Console.Write("Nombre: ");
    string nombre = Console.ReadLine();

    Console.Write("Email: ");
    string email = Console.ReadLine();

    Console.Write("Teléfono (opcional): ");
    string telefono = Console.ReadLine();

    Console.Write("Etiqueta (opcional, ej: Trabajo/Amigos/Clientes): ");
    string etiqueta = Console.ReadLine();

    Contacto nuevo = new Contacto
    {
        Nombre = nombre ?? "",
        Email = email ?? "",
        Telefono = telefono ?? "",
        Etiqueta = etiqueta ?? "General",
        FechaCreacion = DateTime.Now
    };

    bool ok = repo.Agregar(nuevo);

    if (ok)
        Console.WriteLine("Contacto creado.");
    else
        Console.WriteLine("No se pudo crear. Verificá nombre/email y que el email no esté repetido.");
}

void ListarContactos(ContactoRepository repo)
{
    var contactos = repo.ObtenerTodos();

    if (contactos.Count == 0)
    {
        Console.WriteLine("No hay contactos.");
        return;
    }

    foreach (var c in contactos)
    {
        Console.WriteLine($"[{c.Id}] {c.Nombre} | {c.Email} | Tel: {(string.IsNullOrWhiteSpace(c.Telefono) ? "-" : c.Telefono)} | {c.Etiqueta}");
    }

}

void BuscarContactos(ContactoRepository repo)
{
    Console.Write("Texto a buscar: ");
    string texto = Console.ReadLine();

    var resultados = repo.Buscar(texto);

    if (resultados.Count == 0)
    {
        Console.WriteLine("No se encontraron coincidencias.");
        return;
    }

    foreach (var c in resultados)
    {
        Console.WriteLine($"[{c.Id}] {c.Nombre} | {c.Email} | {c.Etiqueta}");
    }
}

void FiltrarPorEtiqueta(ContactoRepository repo)
{
    var etiquetas = repo.ObtenerEtiquetas();

    if (etiquetas.Count == 0)
    {
        Console.WriteLine("No hay contactos.");
        return;
    }

    Console.WriteLine("Etiquetas disponibles:");
    foreach (var e in etiquetas)
        Console.WriteLine($"- {e}");

    Console.Write("Elegí una etiqueta: ");
    string etiqueta = Console.ReadLine();

    var resultados = repo.FiltrarPorEtiqueta(etiqueta);

    if (resultados.Count == 0)
    {
        Console.WriteLine("No hay contactos para esa etiqueta.");
        return;
    }

    foreach (var c in resultados)
    {
        Console.WriteLine($"[{c.Id}] {c.Nombre} | {c.Email}");
    }
}

void EditarContacto(ContactoRepository repo)
{
    Console.Write("ID del contacto a editar: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var actual = repo.ObtenerPorId(id);
    if (actual == null)
    {
        Console.WriteLine("No existe ese contacto.");
        return;
    }

    Console.WriteLine($"Editando: [{actual.Id}] {actual.Nombre} | {actual.Email} | {actual.Telefono} | {actual.Etiqueta}");

    Console.Write("Nuevo nombre (Enter para no cambiar): ");
    string nuevoNombre = Console.ReadLine();

    Console.Write("Nuevo email (Enter para no cambiar): ");
    string nuevoEmail = Console.ReadLine();

    Console.Write("Nuevo teléfono (Enter para no cambiar, escribí vacío para limpiar): ");
    string nuevoTelefono = Console.ReadLine();

    Console.Write("Nueva etiqueta (Enter para no cambiar): ");
    string nuevaEtiqueta = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nuevoNombre)) nuevoNombre = null;
    if (string.IsNullOrWhiteSpace(nuevoEmail)) nuevoEmail = null;
    if (nuevaEtiqueta != null && string.IsNullOrWhiteSpace(nuevaEtiqueta)) nuevaEtiqueta = null;

    bool ok = repo.Editar(id, nuevoNombre, nuevoEmail, nuevoTelefono, nuevaEtiqueta);

    Console.WriteLine(ok
        ? "Contacto actualizado."
        : "No se pudo actualizar (posible email duplicado).");
}

void EliminarContacto(ContactoRepository repo)
{
    Console.Write("ID del contacto a eliminar: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var c = repo.ObtenerPorId(id);
    if (c == null)
    {
        Console.WriteLine("No existe ese contacto.");
        return;
    }

    Console.Write($"¿Seguro que querés eliminar a \"{c.Nombre}\"? (s/n): ");
    string confirm = Console.ReadLine();

    if (confirm?.ToLower() != "s")
    {
        Console.WriteLine("Operación cancelada.");
        return;
    }

    bool ok = repo.Eliminar(id);
    Console.WriteLine(ok ? "Eliminado." : "No se pudo eliminar.");
}
