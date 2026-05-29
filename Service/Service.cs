using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class Service
    {
        private readonly DataBase.DataBase _dataBase;

        public Service(string connectionString)
        {
            _dataBase = new DataBase.DataBase(connectionString);
        }

        // Aquí puedes agregar métodos para interactuar con la base de datos a través de _dataBase
        public IEnumerable<Personas> GetAll()
        {
            return _dataBase.GetAll();
        }

        public Personas GetById(int id)
        {
            return _dataBase.GetByID(id);
        }

        public Task<bool> Save(Personas persona)
        {
            return _dataBase.Save(persona);
        }

        public Task<bool> Delete(int id)
        {
            return _dataBase.Delete(id);
        }

        public Task<bool> Update(Personas persona)
        {
            return _dataBase.Update(persona);
        }
    }
}
