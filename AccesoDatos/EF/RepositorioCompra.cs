using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using AccesoDatos.EF;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.EF
{
    public class RepositorioCompra : IRepositorioCompra
    {
        ViveroContext _db;

        public RepositorioCompra(ViveroContext db)
        {
            _db = db;
        }
        public bool Add(Compra obj)
        {
            foreach(ItemCompra unItemCompra in obj.plantasCompradas.ToList<ItemCompra>())
            {
                unItemCompra.planta = _db.Planta
                                        .Include(a => a.fichaCuidados)
                                        .Include(a => a.tipo)
                                         .FirstOrDefault(a => a.PlantaId == unItemCompra.PlantaId);
            }
            obj.precioTotal = obj.calcularTotal();
            _db.Compra.Add(obj);
            return _db.SaveChanges() >= 1;
        }

        public IEnumerable<Compra> FindAll()
        {
            try
            {
                List<Compra> unaListaCompras = _db.Compra.Include(a => a.plantasCompradas).ToList();

                foreach (Compra unaCompra in unaListaCompras)
                {
                    foreach (ItemCompra unItemCompra in unaCompra.plantasCompradas)
                    {
                        unItemCompra.planta = _db.Planta
                                              .Include(a => a.fichaCuidados)
                                                .Include(a => a.tipo)
                                                .FirstOrDefault(a => a.PlantaId == unItemCompra.PlantaId);
                    }
                }

                return unaListaCompras;
            }
            catch (Exception e)
            {
                throw new Exception($"Error en FindAll {e.Message}");
            }
        }

        public Compra FindById(int id)
        {
            Compra unaC = _db.Compra
            .FirstOrDefault(a => a.CompraId == id);
            return unaC;
        }

        public IEnumerable<Compra> FindByTipoPlanta(int unTipoId)
        {
            List<Compra> unaListaCompras = _db.Compra.Include(a => a.plantasCompradas).ToList();
            List<Compra> unaListaAuxCompras = new List<Compra>(); 
            try
            {
                foreach(Compra unaCompra in unaListaCompras)
                {
                    foreach(ItemCompra unItemCompra in unaCompra.plantasCompradas)
                    {
                        unItemCompra.planta = _db.Planta
                                                 .Include(a => a.fichaCuidados)
                                                 .Include(a => a.tipo)
                                                 .FirstOrDefault(a => a.PlantaId == unItemCompra.PlantaId);
                        
                        if (!unaListaAuxCompras.Contains(unaCompra)) if (unItemCompra.planta.tipo.TipoId == unTipoId) unaListaAuxCompras.Add(unaCompra);
                    }
                    
                }
                return unaListaAuxCompras;
            }
            catch
            {
                return unaListaAuxCompras;
            }
        }

        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(Compra obj)
        {
            throw new NotImplementedException();
        }
    }
}
