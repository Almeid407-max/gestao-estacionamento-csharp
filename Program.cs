using System;
using System.Collections.Generic;

namespace GestaoEstacionamento
{

    public abstract class Veiculo
    {
        public string Placa { get; protected set; }
        public string Marca { get; protected set; }
        public string Modelo { get; protected set; }
        public DateTime HorarioEntrada { get; set; }
        public DateTime HorarioSaida { get; set; }

        // Lista que gerou o erro de compilação (agora ela reconhece a interface abaixo)
        public List<IServicoAdicional> ServicosContratados { get; private set; } = new List<IServicoAdicional>();

        public Veiculo(string placa, string marca, string modelo, DateTime entrada)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            HorarioEntrada = entrada;
        }

        public void AdicionarServico(IServicoAdicional servico)
        {
            ServicosContratados.Add(servico);
            servico.ExecutarServico(this); 
        }

        public virtual double CalcularCobrancaTotal()
        {
            TimeSpan tempo = HorarioSaida - HorarioEntrada;
            int horasTotais = (int)Math.Ceiling(tempo.TotalHours);
            double custoEstacionamento = horasTotais <= 0 ? 0 : CalcularCobranca(); 

            double custoServicos = 0;
            foreach (var servico in ServicosContratados)
            {
                custoServicos += servico.CalcularPreco();
            }

            return custoEstacionamento + custoServicos;
        }

        public abstract double CalcularCobranca(); 
    }

    public class Carro : Veiculo
    {
        public Carro(string placa, string marca, string modelo, DateTime entrada) 
            : base(placa, marca, modelo, entrada) { }

        public override double CalcularCobranca()
        {
            int horasTotais = (int)Math.Ceiling((HorarioSaida - HorarioEntrada).TotalHours);
            if (horasTotais <= 0) return 0;

            double valorPrimeiraHora = 12.00;
            double valorHoraAdicional = 3.00;

            return valorPrimeiraHora + (Math.Max(0, horasTotais - 1) * valorHoraAdicional);
        }
    }

    public class Moto : Veiculo
    {
        public Moto(string placa, string marca, string modelo, DateTime entrada) 
            : base(placa, marca, modelo, entrada) { }

        public override double CalcularCobranca()
        {
            int horasTotais = (int)Math.Ceiling((HorarioSaida - HorarioEntrada).TotalHours);
            if (horasTotais <= 0) return 0;

            double valorPrimeiraHora = 7.00;
            double valorHoraAdicional = 3.00;

            return valorPrimeiraHora + (Math.Max(0, horasTotais - 1) * valorHoraAdicional);
        }
    }

    public interface IServicoAdicional
    {
        string Descricao { get; }
        double CalcularPreco();
        void ExecutarServico(Veiculo veiculo);
    }

    public class ServicoLavagem : IServicoAdicional
    {
        public string Descricao => "Lavagem Ecológica Simples";
        public double CalcularPreco() => 35.00;

        public void ExecutarServico(Veiculo veiculo)
        {
            Console.WriteLine($"[SERVIÇO] Executando '{Descricao}' na placa {veiculo.Placa}...");
        }
    }

    public class ServicoPolimento : IServicoAdicional
    {
        public string Descricao => "Polimento Técnico de Pintura";
        public double CalcularPreco() => 120.00;

        public void ExecutarServico(Veiculo veiculo)
        {
            Console.WriteLine($"[SERVIÇO] Executando '{Descricao}' na placa {veiculo.Placa}...");
        }
    }

    public class ServicoCargaEletrica : IServicoAdicional
    {
        private int _kwhConsumidos;
        public string Descricao => "Recarga de Bateria Elétrica";

        public ServicoCargaEletrica(int kwhConsumidos)
        {
            _kwhConsumidos = kwhConsumidos;
        }

        public double CalcularPreco() => _kwhConsumidos * 2.50;

        public void ExecutarServico(Veiculo veiculo)
        {
            Console.WriteLine($"[SERVIÇO] Carregando bateria da placa {veiculo.Placa} ({_kwhConsumidos} kWh)...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE ESTACIONAMENTO COM SERVIÇOS VIP ===\n");

            DateTime entrada = DateTime.Now.Date.AddHours(10); 
            DateTime saida = DateTime.Now.Date.AddHours(14);   

            // Criando e testando um Carro com serviços agregados
            Carro meuCarro = new Carro("VIP-2026", "Audi", "e-tron", entrada);

            Console.WriteLine("--- Contratando Serviços Extras ---");
            meuCarro.AdicionarServico(new ServicoLavagem());
            meuCarro.AdicionarServico(new ServicoCargaEletrica(40)); 

            meuCarro.HorarioSaida = saida;
            double totalFinal = meuCarro.CalcularCobrancaTotal();

            Console.WriteLine("\n--- FECHAMENTO DA CONTA ---");
            Console.WriteLine($"Veículo: {meuCarro.Marca} {meuCarro.Modelo} | Placa: {meuCarro.Placa}");
            Console.WriteLine($"Total Geral a Pagar (Estadia + Serviços): {totalFinal:C}");
        }
    }
}