using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GdannyS5Online.Models;
using SQLite;

namespace GdannyS5Online.Utils
{
    public class PersonRepo
    {
        string dbRuta;
        private SQLiteConnection conn;
        public string mensaje { get; set; }

        public void init()
        {
            if (conn is not null)
                return;
            conn = new SQLiteConnection(dbRuta);
            conn.CreateTable<Persona>();
        }

        public PersonRepo(string ruta)
        {
            dbRuta = ruta;
        }

        //CRUD
        public void AddNewPerson(string _nombre)
        {
            int result = 0;
            try
            {
                // Insertar la persona
                init();
                if (string.IsNullOrEmpty(_nombre))
                    throw new Exception("EL NOMBRE ES REQUERIDO");

                Persona person = new() { Nombre = _nombre };
                result = conn.Insert(person);
                mensaje = String.Format("Dato Ingresado correctamente", result, _nombre);
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error: "+ex.Message);
            }
        }
        // MOSTRAR / LISTAR
        public List<Persona> GetAllPeople()
        {
            try
            {
                init();
                return conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error: " + ex.Message);
            }

            return new List<Persona>();
        }

        // UPDATE (Actualizar)
        public void UpdatePerson(int id, string nuevoNombre)
        {
            try
            {
                init();

                // Buscar la persona por ID
                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);

                if (persona == null)
                    throw new Exception("No se encontró la persona a actualizar");

                if (string.IsNullOrEmpty(nuevoNombre))
                    throw new Exception("El nuevo nombre no puede estar vacío");

                persona.Nombre = nuevoNombre;
                conn.Update(persona);

                mensaje = $"🔄 Persona con ID {id} actualizada correctamente.";
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al actualizar: {ex.Message}";
            }
        }

        // DELETE (Eliminar)
        public void DeletePerson(int id)
        {
            try
            {
                init();

                var persona = conn.Table<Persona>().FirstOrDefault(p => p.Id == id);

                if (persona == null)
                    throw new Exception("No se encontró la persona a eliminar");

                conn.Delete(persona);

                mensaje = $"🗑️ Persona con ID {id} eliminada correctamente.";
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al eliminar: {ex.Message}";
            }
        }
    }
}



  