namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
    private string c = @"Server=localhost;DataBase=TurnosDB;Integrated Security=True;TrustServerCertificate=True;";

    public List<Turno> ObtenerTurnos()
    {
        List <Turno> turnos = new List <Turnos>();
        using (SqlConnection conexion = new SqlConnection(c))
        {
            string query = "SELECT * FROM Turnos";
            turnos = conexion.Query<Turno>(query).ToList();
        }
        return turnos;
    }

    public void AgregarTurno(Turno t)
    {
        string query = "INSERT INTO Turnos (NombreCliente, Servicio, FechaHora, Estado) VALUES (nombre, servicio, fechaHora, estado)";
        using (SqlConnection conexion = new SqlConnection(c))
        {
            conexion.Execute(query, new {nombre = t.NombreCliente, servicio = t.Servicio, fechaHora = t.FechaHora, estado = t.Estado});
        }
    }


    
    public void CambiarEstado(int id, string nuevoEstado)
    {
        
        string query = "UPDATE Turnos SET Estado=@pNuevoEstado WHERE Id=@pId";
        using (SqlConnection conexion = new SqlConnection(c))
        {
            conexion.Execute(query, new {pNuevoEstado = nuevoEstado, pId=id});
        }
    }
    
}