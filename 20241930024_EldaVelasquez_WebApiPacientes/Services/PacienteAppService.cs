using _20241930024_EldaVelasquez_WebApiPacientes.Models;

namespace _20241930024_EldaVelasquez_WebApiPacientes.Services
{
    public interface IPacienteAppService
    {
        List<Paciente> ListarPacientes();
        Paciente ObtenerPorId(int id);
        void Agregar(Paciente paciente);
        void Modificar(Paciente paciente);
        void Eliminar(int id);
    }

    public class PacienteAppService : IPacienteAppService
    {
        private readonly IPacienteDomainService _domainService;
        private readonly List<Paciente> _pacientes;

        public PacienteAppService(IPacienteDomainService domainService)
        {
            _domainService = domainService;
            _pacientes = new List<Paciente>
            {
                new Paciente { Id = 1, NombreCompleto = "María Castillo", NumeroIdentidad = "0601199016346", FechaNacimiento = new DateTime(1995, 5, 17), Telefono = "99967766", Activo = true },
                new Paciente { Id = 2, NombreCompleto = "Elena Mondragon", NumeroIdentidad = "0401188554921", FechaNacimiento = new DateTime(1970, 6, 24), Telefono = "33224500", Activo = true },
                new Paciente { Id = 3, NombreCompleto = "Elias Ballesteros", NumeroIdentidad = "0301260001722", FechaNacimiento = new DateTime(2005, 2, 14), Telefono = "88636655", Activo = false }
            };
        }

        public List<Paciente> ListarPacientes() => _pacientes;

        public Paciente ObtenerPorId(int id) => _pacientes.FirstOrDefault(p => p.Id == id);

        public void Agregar(Paciente paciente)
        {
            _domainService.ValidarPaciente(paciente);
            _pacientes.Add(paciente);
        }

        public void Modificar(Paciente paciente)
        {
            _domainService.ValidarPaciente(paciente);
            var index = _pacientes.FindIndex(p => p.Id == paciente.Id);
            if (index != -1) _pacientes[index] = paciente;
        }

        public void Eliminar(int id)
        {
            var p = ObtenerPorId(id);
            if (p != null) _pacientes.Remove(p);
        }
    }
}