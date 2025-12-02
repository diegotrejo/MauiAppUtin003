using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;

namespace MauiAppUtin003
{
    public class Personas
    {
        private string connectionString;
        private string databaseName;
        private SqliteConnection connection;

        public Personas(string dbName)
        {
            databaseName = Path.Combine(FileSystem.AppDataDirectory, dbName);
            connectionString = $"Data Source={databaseName}";
            connection = new SqliteConnection(connectionString);
            connection.Open();

            // Crear la tabla si no existe
            connection.Execute(
                "CREATE TABLE IF NOT EXISTS Personas (" +
                "Id INTEGER PRIMARY KEY, " +
                "Nombre TEXT, " +
                "Apellido TEXT, " +
                "Edad INTEGER, " +
                "Direccion TEXT )"
            );
        }

        public Persona Create( int id, string nombre, string apellido, int edad, string direccion)
        {
            var persona = new Persona
            {
                Id = id,
                Nombre = nombre,
                Apellido = apellido,
                Edad = edad,
                Direccion = direccion
            };

            // aqui va el codigo para crear una persona en la base de datos
            int recordsAffected = connection.Execute(
                "INSERT INTO Personas (Id, Nombre, Apellido, Edad, Direccion) " +
                "VALUES (@Id, @Nombre, @Apellido, @Edad, @Direccion)",
                persona);

            if (recordsAffected == 0)
                throw new Exception("No se pudo insertar la persona en la base de datos.");

            return persona;
        }

        public List<Persona> Read()
        {
            // aqui va el codigo para leer las personas de la base de datos
            var personas = connection.Query<Persona>(
                "SELECT Id, Nombre, Apellido, Edad, Direccion FROM Personas ORDER BY Apellido, Nombres"
            ).ToList();

            return personas;
        }

        public Persona ReadById(int id)
        {
            // aqui va el codigo para leer una persona de la base de datos
            var persona = connection.QueryFirstOrDefault<Persona>(
                "SELECT Id, Nombre, Apellido, Edad, Direccion FROM Personas WHERE Id = @Id",
                new { Id = id }
            );
            return persona;
        }

        public void Update(Persona persona)
        {
            // aqui va el codigo para actualizar una persona en la base de datos
            int recordsAffected = connection.Execute(
                "UPDATE Personas SET Nombre = @Nombre, Apellido = @Apellido, Edad = @Edad, Direccion = @Direccion " +
                "WHERE Id = @Id",
                persona);
            if (recordsAffected == 0)
                throw new Exception("No se pudo actualizar la persona en la base de datos.");
        }

        public void Delete(int id)
        {
            // aqui va el codigo para eliminar una persona de la base de datos
            int recordsAffected = connection.Execute(
                "DELETE FROM Personas WHERE Id = @Id",
                new { Id = id });
            if (recordsAffected == 0)
                throw new Exception("No se pudo eliminar la persona de la base de datos.");
        }
    }
}
