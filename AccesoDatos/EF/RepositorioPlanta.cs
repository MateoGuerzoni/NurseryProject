using System;
using System.Collections.Generic;
using System.Text;
using Dominio.InterfacesRepositorio;
using Dominio.Modelos;
using AccesoDatos.EF;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using AccesoDatos.json;

namespace AccesoDatos.EF
{
    public class RepositorioPlanta : IRepositorioPlanta
    {
        ViveroContext _db;
        public RepositorioPlanta(ViveroContext db)
        {
            _db = db;
        }

        public bool Add(Planta obj)
        {
            try
            {
                _db.Planta.Add(obj);
                return _db.SaveChanges() >= 1;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<Planta> FindAll()
        {
            try
            {
                return _db.Planta.ToList();
            }
            catch (Exception e)
            {
                throw new Exception($"Error en FindAll {e.Message}");
            }
        }

        public bool Remove(int id)
        {
            throw new NotImplementedException();
        }

        public Planta FindById(int id)
        {
            //Planta unaP = _db.Planta
            //.FirstOrDefault(a => a.PlantaId == id);
            Planta unaP = _db.Planta
            .Include(a => a.fichaCuidados)
            .Include(a => a.tipo)
            .FirstOrDefault(a => a.PlantaId == id);
            return unaP;
        }

        public bool Update(Planta obj)
        {
            throw new NotImplementedException();
        }
        public IEnumerable<Planta> FindByNombre(string nombre)
        {
            if (nombre != null)
            {
                try
                {
                    return _db.Planta
                        .Where(tip => tip.nombreCientifico.ToUpper().Trim()
                            .Contains(nombre.ToUpper().Trim())
                            ||
                            tip.nombreVulgar.ToUpper().Trim()
                            .Contains(nombre.ToUpper().Trim())).ToList();
                }
                catch (Exception e)
                {
                    throw new Exception($"Error en FindByNombre {e.Message}");
                }
            } else
            {
                return null;
            }
        }

        public IEnumerable<Planta> FindByTipo(int id)
        {
            if (id > 0)
            {
                try
                {
                    return _db.Planta
                    .Where(unaP => unaP.tipo.TipoId.Equals(id)).ToList();
                } catch(Exception e)
                {
                    throw new Exception($"Error en FindByTipo {e.Message}");

                }

            } else
            {
                return null;
            }

        }

        public IEnumerable<Planta> FindByAmbiente(string ambiente)
        {
            if (ambiente != null)
            {
                try
                {
                    return _db.Planta
                .Where(unaP => unaP.ambiente.ToUpper().Trim()
                .Contains(ambiente.ToUpper().Trim())).ToList();
                }
                catch (Exception e)
                {
                    throw new Exception($"Error en FindByAmbiente {e.Message}");

                }
                    
            }
            else
            {
                return null;
            }
        }
        public IEnumerable<Planta> FindByAltura(int alturaMax, int alturaMin)
        {
            if (alturaMax > 0 || alturaMin > 0)
            {
                try
                {
                    return _db.Planta
                    .Where(unaP => unaP.alturaMaxima <= alturaMax && unaP.alturaMaxima >= alturaMin).ToList();
                }
                catch (Exception e)
                {
                    throw new Exception($"Error en FindByAltura {e.Message}");

                }
            }
            else
            {
                return null;
            }
        }

    }
}
