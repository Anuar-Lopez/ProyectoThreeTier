using System;
using System.Data;
using Capadatos;

namespace CapaNegocio
{
    public class BLLUsuario
    {
        DALUsuario objeto = new DALUsuario();

        public DataTable View()
        {
            return objeto.ReadAllUsuario();
        }

        public void Create(string usuario, string contrasena, int intentos, double nivelSeg, DateTime fechaReg)
        {
            objeto.CreateUsuario(usuario, contrasena, intentos, nivelSeg, fechaReg);
        }

        public void Update(string usuario, string contrasena, int intentos, double nivelSeg, DateTime fechaReg, int id)
        {
            objeto.UpdateUsuario(usuario, contrasena, intentos, nivelSeg, fechaReg, id);
        }

        public void Delete(int id)
        {
            objeto.DeleteUsuario(id);
        }
    }
}