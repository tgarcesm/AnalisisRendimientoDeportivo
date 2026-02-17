using AnalisisRendimientoDeportivo.Models;

namespace AnalisisRendimientoDeportivo.Interfaces
{
    public interface IAtletaService
    {

        // Operaciones CRUD
        List<Atleta> GetAll();
        Atleta? GetById(Guid id);
        Atleta Create(Atleta atleta);
        bool Update(Guid id, Atleta atleta);
        bool Delete(Guid id);

        // Velocidad promedio

        double? CalcularVelocidadPromedio(Guid id);
    }
}






