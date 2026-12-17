using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Services
{
    public class TurismoService
    {
        private readonly AgenciaTurismoContext _context;

        public TurismoService(AgenciaTurismoContext context)
        {
            _context = context;
        }

        // CLIENTES

        public bool AdicionarCliente(Cliente cliente)
        {
            bool emailExistente = _context.Clientes
                .Any(c => c.Email == cliente.Email);

            if (emailExistente)
            {
                return false;
            }

            var novoCliente = new Cliente
            {
                Nome = cliente.Nome.Trim(),
                Email = cliente.Email.Trim()
            };

            _context.Clientes.Add(novoCliente);
            _context.SaveChanges();

            return true;
        }

        public List<Cliente> ListarClientes()
        {
            return _context.Clientes
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToList();
        }

        public Cliente? BuscarClientePorId(int id)
        {
            return _context.Clientes
                .Find(id);
        }

        // PACOTES TURÍSTICOS

        public void AdicionarPacote(PacoteTuristico pacote)
        {
            _context.PacotesTuristicos.Add(pacote);
            _context.SaveChanges();
        }

        public List<PacoteTuristico> ListarPacotes()
        {
            return _context.PacotesTuristicos
                .AsNoTracking()
                .Include(p => p.Destinos)
                .OrderBy(p => p.Id)
                .ToList();
        }

        // RESERVAS

        public string? AdicionarReserva(
            Reserva reserva,
            string nomeCliente,
            string emailCliente)
        {
            using var transaction =
                _context.Database.BeginTransaction();

            var cliente = _context.Clientes
                .FirstOrDefault(c => c.Email == emailCliente);

            if (cliente == null)
            {
                return "Cliente não encontrado. Cadastre o cliente primeiro.";
            }

            if (!string.Equals(
                cliente.Nome,
                nomeCliente,
                StringComparison.OrdinalIgnoreCase))
            {
                return "O nome não corresponde ao cliente cadastrado.";
            }

            var pacote = _context.PacotesTuristicos
                .Find(reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                return "Pacote não encontrado.";
            }

            if (pacote.DataInicio.Date <= DateTime.Today)
            {
                return "O pacote precisa ter uma data futura.";
            }

            bool reservaExistente = _context.Reservas.Any(r =>
                r.ClienteId == cliente.Id &&
                r.PacoteTuristicoId == pacote.Id &&
                r.DataReserva.Date == pacote.DataInicio.Date);

            if (reservaExistente)
            {
                return "O cliente já possui uma reserva para este pacote nessa data.";
            }

            int reservasAtuais = _context.Reservas.Count(r =>
                r.PacoteTuristicoId == pacote.Id);

            reserva.CapacityReached += mensagem =>
            {
                Console.WriteLine($"ALERTA: {mensagem}");
            };

            if (!reserva.VerificarCapacidade(
                reservasAtuais, pacote.CapacidadeMaxima))
            {
                return "Capacidade máxima do pacote atingida.";
            }

            reserva.ClienteId = cliente.Id;
            reserva.DataReserva = pacote.DataInicio.Date;

            _context.Reservas.Add(reserva);
            _context.SaveChanges();

            transaction.Commit();

            return null;
        }

        public List<Reserva> ListarReservas()
        {
            return _context.Reservas
                .AsNoTracking()
                .Include(r => r.Cliente)
                .Include(r => r.PacoteTuristico)
                .OrderBy(r => r.Id)
                .ToList();
        }
    }
}