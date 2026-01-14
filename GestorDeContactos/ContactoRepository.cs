using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorDeContactos
{
    internal class ContactoRepository
    {
        private List<Contacto> _contactos = new List<Contacto>();
        private int _ultimoId = 0;

        // Normaliza email: trim + lowercase
        private string NormalizarEmail(string email)
        {
            return (email ?? "").Trim().ToLower();
        }

        public bool EmailExiste(string email)
        {
            string e = NormalizarEmail(email);
            return _contactos.Any(c => NormalizarEmail(c.Email) == e);
        }

        public bool Agregar(Contacto contacto)
        {
            
            if (string.IsNullOrWhiteSpace(contacto.Nombre)) return false;
            if (string.IsNullOrWhiteSpace(contacto.Email)) return false;

            if (EmailExiste(contacto.Email)) return false;

            _ultimoId++;
            contacto.Id = _ultimoId;

            
            contacto.Nombre = contacto.Nombre.Trim();
            contacto.Email = NormalizarEmail(contacto.Email);
            contacto.Telefono = (contacto.Telefono ?? "").Trim();
            contacto.Etiqueta = string.IsNullOrWhiteSpace(contacto.Etiqueta) ? "General" : contacto.Etiqueta.Trim();

            _contactos.Add(contacto);
            return true;
        }

        public List<Contacto> ObtenerTodos()
        {
            return _contactos;
        }

        public List<Contacto> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return new List<Contacto>();

            texto = texto.Trim().ToLower();

            return _contactos
                .Where(c =>
                    c.Nombre.ToLower().Contains(texto) ||
                    c.Email.ToLower().Contains(texto) ||
                    (c.Telefono ?? "").ToLower().Contains(texto) ||
                    (c.Etiqueta ?? "").ToLower().Contains(texto)
                )
                .ToList();
        }

        public List<string> ObtenerEtiquetas()
        {
            return _contactos
                .Select(c => string.IsNullOrWhiteSpace(c.Etiqueta) ? "General" : c.Etiqueta)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(e => e)
                .ToList();
        }

        public List<Contacto> FiltrarPorEtiqueta(string etiqueta)
        {
            if (string.IsNullOrWhiteSpace(etiqueta))
                return new List<Contacto>();

            return _contactos
                .Where(c => (c.Etiqueta ?? "General")
                    .Equals(etiqueta, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Contacto? ObtenerPorId(int id)
        {
            return _contactos.FirstOrDefault(c => c.Id == id);
        }

        public bool Eliminar(int id)
        {
            var contacto = _contactos.FirstOrDefault(c => c.Id == id);
            if (contacto == null) return false;

            _contactos.Remove(contacto);
            return true;
        }

        public bool Editar(int id, string? nuevoNombre, string? nuevoEmail, string? nuevoTelefono, string? nuevaEtiqueta)
        {
            var c = _contactos.FirstOrDefault(x => x.Id == id);
            if (c == null) return false;

            // Nombre
            if (!string.IsNullOrWhiteSpace(nuevoNombre))
                c.Nombre = nuevoNombre.Trim();

            // Teléfono
            if (nuevoTelefono != null) 
                c.Telefono = nuevoTelefono.Trim();

            // Etiqueta
            if (!string.IsNullOrWhiteSpace(nuevaEtiqueta))
                c.Etiqueta = nuevaEtiqueta.Trim();

            // Email 
            if (!string.IsNullOrWhiteSpace(nuevoEmail))
            {
                string normalizadoNuevo = NormalizarEmail(nuevoEmail);
                string normalizadoActual = NormalizarEmail(c.Email);

                if (normalizadoNuevo != normalizadoActual && EmailExiste(normalizadoNuevo))
                    return false; // duplicado

                c.Email = normalizadoNuevo;
            }

            return true;
        }


    }
}
