using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace trilha_net_fundamentos_desafio.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        private List<string> veiculos = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void AdicionarVeiculo()
        {

            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string placa = Console.ReadLine();
            veiculos.Add(placa);

        }

        public void RemoverVeiculo()
        {

            string placa = "";
            Console.WriteLine("Difite a placa do Veículo que está saindo");
            placa = Console.ReadLine();

            if(veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine("Digita a quantidade de horas que o veículo permaneceu estacionado: ");

                int horas = 0;
                decimal valorTotal = 0;

                string horasString = Console.ReadLine();
                horas = int.Parse(horasString);

                valorTotal = precoInicial + precoPorHora * horas;

                veiculos.Remove(placa);

                Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
            }
            else
            {
                Console.WriteLine("Desculpa, esse veículo não está estacionado aqui. Confire se digitou a plana corretamente");
            }
        }

        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veículos estacionados");

                int contadorVeiculos = 1;
                foreach(string listar in veiculos)
                {
                    Console.WriteLine($" Posição: {contadorVeiculos} - Placa: {listar}");
                    contadorVeiculos++;
                }
                
            }
            else
            {
                Console.WriteLine("Não há veiculos estacionados");
            }
        }
    }
}

