using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_de_Cursos_MVC__Correcao_.Models
{
    public abstract class Curso
    {
        [Key]
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public int Horas { get; set; }

        public Curso() {}

        public Curso(string nomeConstrutor, int horasConstrutor)
        {
            Nome = nomeConstrutor;
            Horas = horasConstrutor;
        }

        public abstract double CalcularPreco();
    }
}