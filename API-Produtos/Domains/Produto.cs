using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_Produtos.Domains
{
    public class Produto
    {
        // anotação -> Key
        // serve para dizer que o atributo é uma chave primária mo banco de dados
        [Key]
        public int Id { get; set; }

        // anotação -> Required
        // Todos os campos precisam ser obrigatórios
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Marca { get; set; } = string.Empty;

        // decimal(10,2) -> Podemos ter até 10 números armazenados, semdo eles 2 números depois da virgula
        [Column(TypeName = "decimal(10,2)")]
        public int Preco { get; set; }

        public int QuantidadeEstoque { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
