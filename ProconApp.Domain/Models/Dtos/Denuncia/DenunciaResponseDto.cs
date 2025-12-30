using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Pessoa;

public class DenunciaResponseDto
{
    public Guid? IdDenuncia { get; set; }
    public string? Codigo { get; set; }
    public string? AnoBase { get; set; }
    public Guid IdPessoa { get; set; }
    public Guid? IdEmpresa { get; set; }
    public Guid? IdControleDenuncia { get; set; }
    public Guid? IdUsuario { get; set; }
    public DateTime? DataAtualizacao { get; set; }
    public string? Denuncia_Fato { get; set; }
    public DateTime? DataCadastro { get; set; }

    #region Relacionamentos
    public List<string> GrupoReclamantesDenuncia { get; set; } = new();
    public List<string> GrupoReclamadasDenuncia { get; set; } = new();
    public List<string> GrupoArtigosDenuncia { get; set; } = new();

    public List<string> GrupoReclamadasDenunciaCnpj { get; set; } = new();
    public List<string> GrupoReclamantesDenunciaCpf { get; set; } = new();

    public List<PessoaSimplesDto> GrupoReclamantesDenunciaSimples { get; set; } = new();
    public List<PessoaSimplesDto> GrupoReclamadasDenunciaSimples { get; set; } = new();
    public List<ArtigoSimplesDto> GrupoArtigosDenunciaSimples { get; set; } = new();

    public PessoaFisicaResponseDto? Reclamante { get; set; }
    public PessoaJuridicaResponseDto? Empresa { get; set; }
    public ControleDenunciaResponseDto? ControleDenuncia { get; set; }

    public string? Usuario { get; set; }
    #endregion
}
