using AnalisisRendimientoDeportivo.Interfaces;
using AnalisisRendimientoDeportivo.Models;

namespace AnalisisRendimientoDeportivo.Services
{
    public class AtletaService : IAtletaService
    {
       private static List<Atleta> _atletas = new List<Atleta> // la velocidad aca no se toma en cuenta, solo se toma en cuenta en CalcularVelocidadPromedio
{
    new Atleta
    { id = Guid.NewGuid(), nombre = "Tomas Garces", distancia = 100, tiempo = 10, velocidad = 0},
    new Atleta
    { id = Guid.NewGuid(), nombre = "Manuela Rivera", distancia = 200, tiempo = 20, velocidad = 0}
};


        public List<Atleta> GetAll() => _atletas;

        public Atleta GetById(Guid id) => _atletas.FirstOrDefault(a => a.id == id);

        public Atleta Create(Atleta newAtleta)
        {
            newAtleta.id = Guid.NewGuid();

            _atletas.Add(newAtleta);
            return newAtleta;
        }
        
        public bool Update(Guid id, Atleta editedAtleta)
        {
            var atletaExiste = GetById(id);
            if (atletaExiste == null) return false;

            atletaExiste.nombre = editedAtleta.nombre;
            atletaExiste.distancia = editedAtleta.distancia;
            atletaExiste.tiempo = editedAtleta.tiempo;

            atletaExiste.velocidad = 0;

            return true;
        }

        public bool Delete(Guid id)
        {
            var existe = GetById(id);
            if (existe == null) return false;

            _atletas.Remove(existe);
            return true;
        }

        public double? CalcularVelocidadPromedio(Guid id)
        {
            var atleta = GetById(id);
            if (atleta == null) return null;
            if (atleta.tiempo == 0) return null;

            return atleta.distancia / atleta.tiempo;
        }
    }
}

