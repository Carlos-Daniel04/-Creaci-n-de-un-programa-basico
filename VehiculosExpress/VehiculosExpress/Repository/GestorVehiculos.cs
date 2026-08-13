using Microsoft.EntityFrameworkCore;
using VehiculosExpress.Database;
using VehiculosExpress.Models;
using System.Collections.Generic;
using System.Linq;

namespace VehiculosExpress.Repository
{
    internal class VehiculosRepository
    {

        private readonly AppDbContext _context;
        public VehiculosRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AgregarVehiculo(Vehiculos vehiculo)
        {
            _context.Vehiculos.Add(vehiculo);
            _context.SaveChanges();
        }

        public List<Vehiculos> ObtenerVehiculos()
        {
            return _context.Vehiculos
                  .AsNoTracking()
                  .OrderBy(v => v.Id)
                  .ToList();
        }

        public void ActualizarVehiculo(int id, string marca, string modelo, string color, int anio)
        {
            var vehiculoExistente = _context.Vehiculos.Find(id);
            if (vehiculoExistente != null)
            {
                vehiculoExistente.Marca = marca;
                vehiculoExistente.Modelo = modelo;
                vehiculoExistente.Color = color;
                vehiculoExistente.Anio = anio;
                _context.SaveChanges();
            }
        }

        public void EliminarVehiculo(int id)
        {
            var vehiculo = _context.Vehiculos.Find(id);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                _context.SaveChanges();
            }
        }
    }
}
