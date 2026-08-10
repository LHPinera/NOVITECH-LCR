using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpvLeeTag.Classes
{
    public class Entity
    {
    }
    public class Vehiculos
    {
        public int Veh_Id { get; set; }
        public decimal Veh_Ent_Exp { get; set; }
        public string Veh_Ofc_Exp { get; set; }
        public string Veh_FecExp { get; set; }
        public string Veh_Placa { get; set; }
        public string Veh_TarCirculacion { get; set; }
        public int Mar_Id { get; set; }
        public int SubMar_Id { get; set; }
        public string Veh_Version { get; set; }
        public string Veh_Clase { get; set; }
        public int Tip_Id { get; set; }
        public int Uso_Id { get; set; }
        public decimal Veh_Modelo { get; set; }
        public int Col_Id { get; set; }
        public string Veh_Niv { get; set; } = null;
        public string Veh_Motor { get; set; }
        public string Veh_RegFedVeh { get; set; }
        public int Veh_NumPuertas { get; set; }
        public string Veh_Observaciones { get; set; }
        public string Veh_CveShcp { get; set; }
        public string Veh_Cve_Aduana { get; set; }
        public string Veh_NomAduana { get; set; }
        public string Veh_NumPatente { get; set; }
        public string Veh_NumPedimento { get; set; }
        public string Veh_FecPedimento { get; set; }
        public string Veh_CveImportador { get; set; }
        public string Veh_TagId { get; set; }
        public string Veh_FolioCi { get; set; }
        public int Cons_Id_AsignadaActiva { get; set; }
        public string Veh_FecInscripcion { get; set; }
        public string Veh_Marca { get; set; }
        public string Veh_SubMarca { get; set; }
        public string Veh_UsoVeh { get; set; }
        public string Veh_TipVeh { get; set; }
        public string Veh_Color { get; set; }
        public string Veh_Padron { get; set; }
        public string Veh_Nrpv { get; set; }
    }
    public class Constancia
    {
        public int ConsId { get; set; }
        public int VehId { get; set; }
        public string ConsNrpv { get; set; }
        public DateTime ConsFecAct { get; set; }
        public int ConsTipMov { get; set; }
        public decimal ConsFolioCi { get; set; }
        public string ConsTagid { get; set; }
        public bool ConsActivo { get; set; }
        public DateTime ConsFecMov { get; set; }
        public int UsuId { get; set; }
        public int DomId { get; set; }
        public int DatId { get; set; }
        public int EdoId { get; set; }
        public string VehPlaca { get; set; }
        public int ConsEvdoRepuve { get; set; }
        public int ConsCiclo { get; set; }
        public string ConsCadCustodia { get; set; }
        public int MovRpvId { get; set; }
        public int CenId { get; set; }
        public string VehTarCirculacion { get; set; }
        public int InsId { get; set; }
    }
}
