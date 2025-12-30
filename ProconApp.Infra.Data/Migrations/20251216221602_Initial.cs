using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProconApp.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ACORDOS",
                columns: table => new
                {
                    IDACORDO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMEACORDO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ACORDOS", x => x.IDACORDO);
                });

            migrationBuilder.CreateTable(
                name: "ATENDIMENTOSTATOS",
                columns: table => new
                {
                    IDATENDIMENTOSTATUS = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMESTATUS = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATENDIMENTOSTATOS", x => x.IDATENDIMENTOSTATUS);
                });

            migrationBuilder.CreateTable(
                name: "CONTROLEATA",
                columns: table => new
                {
                    IDCONTROLEATA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CODIGO = table.Column<int>(type: "int", nullable: false),
                    ANOBASE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTROLEATA", x => x.IDCONTROLEATA);
                });

            migrationBuilder.CreateTable(
                name: "CONTROLEATENDIMENTO",
                columns: table => new
                {
                    IDCONTROLEATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CODIGO = table.Column<int>(type: "int", nullable: false),
                    ANOBASE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTROLEATENDIMENTO", x => x.IDCONTROLEATENDIMENTO);
                });

            migrationBuilder.CreateTable(
                name: "CONTROLEDENUNCIA",
                columns: table => new
                {
                    IDCONTROLEDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CODIGO = table.Column<int>(type: "int", nullable: false),
                    ANOBASE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTROLEDENUNCIA", x => x.IDCONTROLEDENUNCIA);
                });

            migrationBuilder.CreateTable(
                name: "CONTROLENOTIFICACAO",
                columns: table => new
                {
                    IDCONTROLENOTIFICACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CODIGO = table.Column<int>(type: "int", nullable: false),
                    ANOBASE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTROLENOTIFICACAO", x => x.IDCONTROLENOTIFICACAO);
                });

            migrationBuilder.CreateTable(
                name: "CONTROLERECLAMACAO",
                columns: table => new
                {
                    IDCONTROLERECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CODIGO = table.Column<int>(type: "int", nullable: false),
                    ANOBASE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTROLERECLAMACAO", x => x.IDCONTROLERECLAMACAO);
                });

            migrationBuilder.CreateTable(
                name: "LOCAIS",
                columns: table => new
                {
                    IDLOCAIS = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMELOCALIZACAO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOCAIS", x => x.IDLOCAIS);
                });

            migrationBuilder.CreateTable(
                name: "NIVEL",
                columns: table => new
                {
                    IDNIVEL = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMENIVEL = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NIVEL", x => x.IDNIVEL);
                });

            migrationBuilder.CreateTable(
                name: "RESULTADO",
                columns: table => new
                {
                    IDRESULTADO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMERESULTADO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RESULTADO", x => x.IDRESULTADO);
                });

            migrationBuilder.CreateTable(
                name: "SETORES",
                columns: table => new
                {
                    IDSETOR = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMESETOR = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SETORES", x => x.IDSETOR);
                });

            migrationBuilder.CreateTable(
                name: "SEXO",
                columns: table => new
                {
                    IDSEXO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOMESEXO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SEXO", x => x.IDSEXO);
                });

            migrationBuilder.CreateTable(
                name: "PESSOA",
                columns: table => new
                {
                    IDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NOME = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DTCADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DTATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TELEFONE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    EMAIL = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    IDSEXO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IDUSUARIOCADASTRO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    STATUS = table.Column<int>(type: "int", nullable: true),
                    TIPO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    PROFISSAO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    RG = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    EXPEDITOR = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CPF = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    CNPJ = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    INSCRICAOESTADUAL = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    INSCRICAOMUNICIPAL = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PESSOA", x => x.IDPESSOA);
                    table.ForeignKey(
                        name: "FK_PESSOA_SEXO_IDSEXO",
                        column: x => x.IDSEXO,
                        principalTable: "SEXO",
                        principalColumn: "IDSEXO");
                });

            migrationBuilder.CreateTable(
                name: "ENDERECO",
                columns: table => new
                {
                    IDENDERECO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LOGRADOURO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    NUMERO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    COMPLEMENTO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    BAIRRO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    CEP = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    LOCALIDADE = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    UF = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    IDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ENDERECO", x => x.IDENDERECO);
                    table.ForeignKey(
                        name: "FK_ENDERECO_PESSOA_IDPESSOA",
                        column: x => x.IDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "USUARIOS",
                columns: table => new
                {
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LOGIN = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    SENHA = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STATUS = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS", x => x.IDUSUARIO);
                    table.ForeignKey(
                        name: "FK_USUARIOS_PESSOA_IDPESSOA",
                        column: x => x.IDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DENUNCIA",
                columns: table => new
                {
                    IDDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTROLEDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DENUNCIA_FATO = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DENUNCIA", x => x.IDDENUNCIA);
                    table.ForeignKey(
                        name: "FK_DENUNCIA_CONTROLEDENUNCIA_IDCONTROLEDENUNCIA",
                        column: x => x.IDCONTROLEDENUNCIA,
                        principalTable: "CONTROLEDENUNCIA",
                        principalColumn: "IDCONTROLEDENUNCIA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DENUNCIA_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FAILEDLOGINATTEMPTS",
                columns: table => new
                {
                    IDFAILEDLOGINATTEMPT = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LOGIN = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    IPACESSO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    USERAGENT = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATAHORA = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MENSAGEM = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FAILEDLOGINATTEMPTS", x => x.IDFAILEDLOGINATTEMPT);
                    table.ForeignKey(
                        name: "FK_FAILEDLOGINATTEMPTS_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO");
                });

            migrationBuilder.CreateTable(
                name: "FOTOS",
                columns: table => new
                {
                    IDFOTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FOTONOME = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    FILEURL = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FOTOS", x => x.IDFOTO);
                    table.ForeignKey(
                        name: "FK_FOTOS_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO");
                });

            migrationBuilder.CreateTable(
                name: "GRUPONIVEL",
                columns: table => new
                {
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDNIVEL = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPONIVEL", x => new { x.IDUSUARIO, x.IDNIVEL });
                    table.ForeignKey(
                        name: "FK_GRUPONIVEL_NIVEL_IDNIVEL",
                        column: x => x.IDNIVEL,
                        principalTable: "NIVEL",
                        principalColumn: "IDNIVEL",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPONIVEL_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPOSETORES",
                columns: table => new
                {
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDSETOR = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOSETORES", x => new { x.IDUSUARIO, x.IDSETOR });
                    table.ForeignKey(
                        name: "FK_GRUPOSETORES_SETORES_IDSETOR",
                        column: x => x.IDSETOR,
                        principalTable: "SETORES",
                        principalColumn: "IDSETOR",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOSETORES_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LOGINHISTORY",
                columns: table => new
                {
                    IDLOGINHISTORY = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IPACESSO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    USERAGENT = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATAHORAACESSO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SUCESSO = table.Column<bool>(type: "bit", nullable: false),
                    MENSAGEM = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOGINHISTORY", x => x.IDLOGINHISTORY);
                    table.ForeignKey(
                        name: "FK_LOGINHISTORY_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PESSOA_HISTORICO",
                columns: table => new
                {
                    IDHISTORICOPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DATAALTERACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OBSERVACOES = table.Column<string>(type: "VARCHAR(255)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PESSOA_HISTORICO", x => x.IDHISTORICOPESSOA);
                    table.ForeignKey(
                        name: "FK_PessoaHistorico_Pessoa",
                        column: x => x.IDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PessoaHistorico_Usuario",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPORECLAMADASDENUNCIA",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMADA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPORECLAMADASDENUNCIA", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMADASDENUNCIA_DENUNCIA_IDDENUNCIA",
                        column: x => x.IDDENUNCIA,
                        principalTable: "DENUNCIA",
                        principalColumn: "IDDENUNCIA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMADASDENUNCIA_PESSOA_IDRECLAMADA",
                        column: x => x.IDRECLAMADA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPORECLAMANTESDENUNCIA",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMANTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPORECLAMANTESDENUNCIA", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESDENUNCIA_DENUNCIA_IDDENUNCIA",
                        column: x => x.IDDENUNCIA,
                        principalTable: "DENUNCIA",
                        principalColumn: "IDDENUNCIA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESDENUNCIA_PESSOA_IDRECLAMANTE",
                        column: x => x.IDRECLAMANTE,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ARTIGO",
                columns: table => new
                {
                    IDARTIGO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TITULO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    TEXTO = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    SUBTITULO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    ATENDIMENTOIDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ARTIGO", x => x.IDARTIGO);
                });

            migrationBuilder.CreateTable(
                name: "ATENDIMENTO",
                columns: table => new
                {
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTROLEATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTOSTATUS = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FATO = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PRAZO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PROTOCOLO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    ARTIGOIDARTIGO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATENDIMENTO", x => x.IDATENDIMENTO);
                    table.ForeignKey(
                        name: "FK_ATENDIMENTO_ARTIGO_ARTIGOIDARTIGO",
                        column: x => x.ARTIGOIDARTIGO,
                        principalTable: "ARTIGO",
                        principalColumn: "IDARTIGO");
                    table.ForeignKey(
                        name: "FK_ATENDIMENTO_ATENDIMENTOSTATOS_IDATENDIMENTOSTATUS",
                        column: x => x.IDATENDIMENTOSTATUS,
                        principalTable: "ATENDIMENTOSTATOS",
                        principalColumn: "IDATENDIMENTOSTATUS",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ATENDIMENTO_CONTROLEATENDIMENTO_IDCONTROLEATENDIMENTO",
                        column: x => x.IDCONTROLEATENDIMENTO,
                        principalTable: "CONTROLEATENDIMENTO",
                        principalColumn: "IDCONTROLEATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATENDIMENTO_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPOARTIGOSDENUNCIA",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDARTIGO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOARTIGOSDENUNCIA", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPOARTIGOSDENUNCIA_ARTIGO",
                        column: x => x.IDARTIGO,
                        principalTable: "ARTIGO",
                        principalColumn: "IDARTIGO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOARTIGOSDENUNCIA_DENUNCIA",
                        column: x => x.IDDENUNCIA,
                        principalTable: "DENUNCIA",
                        principalColumn: "IDDENUNCIA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ATENDIMENTO_HISTORICO",
                columns: table => new
                {
                    IDHISTORICOATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAALTERACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TIPOALTERACAO = table.Column<string>(type: "VARCHAR(50)", unicode: false, maxLength: 250, nullable: false),
                    OBSERVACOES = table.Column<string>(type: "VARCHAR(255)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATENDIMENTO_HISTORICO", x => x.IDHISTORICOATENDIMENTO);
                    table.ForeignKey(
                        name: "FK_AtendimentoHistorico_Atendimento",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AtendimentoHistorico_Usuario",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPORECLAMANTESATENDIMENTOPJ",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMANTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPORECLAMANTESATENDIMENTOPJ", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTOPJ_ATENDIMENTO_IDATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTOPJ_PESSOA_IDRECLAMANTE",
                        column: x => x.IDRECLAMANTE,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RECLAMACAO",
                columns: table => new
                {
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTROLERECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DESCRICAO = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DATARECLAMACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DATAAUDIENCIA = table.Column<DateTime>(type: "DATE", nullable: true),
                    HORA = table.Column<TimeSpan>(type: "TIME", nullable: true),
                    FINALIZAR = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RECLAMACAO", x => x.IDRECLAMACAO);
                    table.ForeignKey(
                        name: "FK_RECLAMACAO_ATENDIMENTO_IDATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RECLAMACAO_CONTROLERECLAMACAO_IDCONTROLERECLAMACAO",
                        column: x => x.IDCONTROLERECLAMACAO,
                        principalTable: "CONTROLERECLAMACAO",
                        principalColumn: "IDCONTROLERECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RECLAMACAO_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DENUNCIA_HISTORICO",
                columns: table => new
                {
                    IDHISTORICODENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OBSERVACOES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    RECLAMANTEIDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EMPRESAIDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CONTROLEDENUNCIAIDCONTROLEDENUNCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GRUPOARTIGOSDENUNCIAID = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DENUNCIA_HISTORICO", x => x.IDHISTORICODENUNCIA);
                    table.ForeignKey(
                        name: "FK_DENUNCIA_HISTORICO_CONTROLEDENUNCIA_CONTROLEDENUNCIAIDCONTROLEDENUNCIA",
                        column: x => x.CONTROLEDENUNCIAIDCONTROLEDENUNCIA,
                        principalTable: "CONTROLEDENUNCIA",
                        principalColumn: "IDCONTROLEDENUNCIA");
                    table.ForeignKey(
                        name: "FK_DENUNCIA_HISTORICO_GRUPOARTIGOSDENUNCIA_GRUPOARTIGOSDENUNCIAID",
                        column: x => x.GRUPOARTIGOSDENUNCIAID,
                        principalTable: "GRUPOARTIGOSDENUNCIA",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_DENUNCIA_HISTORICO_PESSOA_EMPRESAIDPESSOA",
                        column: x => x.EMPRESAIDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA");
                    table.ForeignKey(
                        name: "FK_DENUNCIA_HISTORICO_PESSOA_RECLAMANTEIDPESSOA",
                        column: x => x.RECLAMANTEIDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA");
                    table.ForeignKey(
                        name: "FK_DenunciaHistorico_Denuncia",
                        column: x => x.IDDENUNCIA,
                        principalTable: "DENUNCIA",
                        principalColumn: "IDDENUNCIA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DenunciaHistorico_Usuario",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ATAAUDIENCIA",
                columns: table => new
                {
                    IDATA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTROLEATA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDACORDO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDSETORES = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FATO = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    PRAZO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DIAS = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    DATAFINAL = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HORA = table.Column<TimeSpan>(type: "TIME", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATAAUDIENCIA", x => x.IDATA);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIA_ACORDOS_IDACORDO",
                        column: x => x.IDACORDO,
                        principalTable: "ACORDOS",
                        principalColumn: "IDACORDO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIA_CONTROLEATA_IDCONTROLEATA",
                        column: x => x.IDCONTROLEATA,
                        principalTable: "CONTROLEATA",
                        principalColumn: "IDCONTROLEATA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIA_RECLAMACAO_IDRECLAMACAO",
                        column: x => x.IDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIA_SETORES_IDSETORES",
                        column: x => x.IDSETORES,
                        principalTable: "SETORES",
                        principalColumn: "IDSETOR",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIA_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRUPOARTIGOSATENDIMENTO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDARTIGO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOARTIGOSATENDIMENTO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPOARTIGOSATENDIMENTO_ARTIGO",
                        column: x => x.IDARTIGO,
                        principalTable: "ARTIGO",
                        principalColumn: "IDARTIGO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOARTIGOSATENDIMENTO_ATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOARTIGOSATENDIMENTO_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GrupoReclamadas",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMADA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PESSOAJURIDICAIDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupoReclamadas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GrupoReclamadas_PESSOA_PESSOAJURIDICAIDPESSOA",
                        column: x => x.PESSOAJURIDICAIDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA");
                    table.ForeignKey(
                        name: "FK_GrupoReclamadas_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GRUPORECLAMADASATENDIMENTO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMADA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPORECLAMADASATENDIMENTO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMADASATENDIMENTO_ATENDIMENTO_IDATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMADASATENDIMENTO_PESSOA_IDRECLAMADA",
                        column: x => x.IDRECLAMADA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMADASATENDIMENTO_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GrupoReclamantes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMANTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PESSOAFISICAIDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupoReclamantes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GrupoReclamantes_PESSOA_PESSOAFISICAIDPESSOA",
                        column: x => x.PESSOAFISICAIDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA");
                    table.ForeignKey(
                        name: "FK_GrupoReclamantes_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GRUPORECLAMANTESATENDIMENTO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMANTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPORECLAMANTESATENDIMENTO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTO_ATENDIMENTO_IDATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTO_PESSOA_IDRECLAMANTE",
                        column: x => x.IDRECLAMANTE,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTO_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GRUPORECLAMANTESATENDIMENTOFISICO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMANTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPORECLAMANTESATENDIMENTOFISICO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTOFISICO_ATENDIMENTO_IDATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTOFISICO_PESSOA_IDRECLAMANTE",
                        column: x => x.IDRECLAMANTE,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPORECLAMANTESATENDIMENTOFISICO_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GrupoReclamantesPJ",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMANTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PESSOAPJIDPESSOA = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupoReclamantesPJ", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GrupoReclamantesPJ_PESSOA_PESSOAPJIDPESSOA",
                        column: x => x.PESSOAPJIDPESSOA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA");
                    table.ForeignKey(
                        name: "FK_GrupoReclamantesPJ_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "GRUPOREPRESENTANTEATENDIMENTOJURIDICO",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMADA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATENDIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RECLAMACAOIDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRUPOREPRESENTANTEATENDIMENTOJURIDICO", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GRUPOREPRESENTANTEATENDIMENTOJURIDICO_ATENDIMENTO_IDATENDIMENTO",
                        column: x => x.IDATENDIMENTO,
                        principalTable: "ATENDIMENTO",
                        principalColumn: "IDATENDIMENTO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOREPRESENTANTEATENDIMENTOJURIDICO_PESSOA_IDRECLAMADA",
                        column: x => x.IDRECLAMADA,
                        principalTable: "PESSOA",
                        principalColumn: "IDPESSOA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GRUPOREPRESENTANTEATENDIMENTOJURIDICO_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                        column: x => x.RECLAMACAOIDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO");
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICACAO",
                columns: table => new
                {
                    IDNOTIFICACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTROLENOTIFICACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TIPONOTIFICACAO = table.Column<int>(type: "int", nullable: false),
                    TEXTO = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    NUMEROPROCESSO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    ANOPROCESSO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DATAATUALIZACAO = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICACAO", x => x.IDNOTIFICACAO);
                    table.ForeignKey(
                        name: "FK_NOTIFICACAO_CONTROLENOTIFICACAO_IDCONTROLENOTIFICACAO",
                        column: x => x.IDCONTROLENOTIFICACAO,
                        principalTable: "CONTROLENOTIFICACAO",
                        principalColumn: "IDCONTROLENOTIFICACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NOTIFICACAO_RECLAMACAO_IDRECLAMACAO",
                        column: x => x.IDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NOTIFICACAO_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICAOINTIMACAO_HISTORICO",
                columns: table => new
                {
                    IDHISTORICONOTIFICACAOINTIMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDNOTIFICACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTROLENOTIFICACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAALTERACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TIPOALTERACAO = table.Column<string>(type: "VARCHAR(50)", unicode: false, maxLength: 250, nullable: false),
                    OBSERVACOES = table.Column<string>(type: "VARCHAR(255)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICAOINTIMACAO_HISTORICO", x => x.IDHISTORICONOTIFICACAOINTIMACAO);
                    table.ForeignKey(
                        name: "FK_NotificacaoIntimacaoHistorico_ControleNotificacao",
                        column: x => x.IDCONTROLENOTIFICACAO,
                        principalTable: "CONTROLENOTIFICACAO",
                        principalColumn: "IDCONTROLENOTIFICACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NotificacaoIntimacaoHistorico_Usuario",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NotificaoIntimacaoHistorico_Reclamacao",
                        column: x => x.IDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PAADMIN",
                columns: table => new
                {
                    IDPA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PANUMERO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    ANO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDLOCAIS = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DATACADASTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    STATUS = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PAADMIN", x => x.IDPA);
                    table.ForeignKey(
                        name: "FK_PAADMIN_LOCAIS_IDLOCAIS",
                        column: x => x.IDLOCAIS,
                        principalTable: "LOCAIS",
                        principalColumn: "IDLOCAIS",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PAADMIN_RECLAMACAO_IDRECLAMACAO",
                        column: x => x.IDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PAADMIN_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RECLAMACAO_HISTORICO",
                columns: table => new
                {
                    IDHISTORICORECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAALTERACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TIPOALTERACAO = table.Column<string>(type: "VARCHAR(50)", unicode: false, maxLength: 250, nullable: false),
                    OBSERVACOES = table.Column<string>(type: "VARCHAR(255)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RECLAMACAO_HISTORICO", x => x.IDHISTORICORECLAMACAO);
                    table.ForeignKey(
                        name: "FK_ReclamacaoHistorico_Reclamacao",
                        column: x => x.IDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReclamacaoHistorico_Usuario",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ATAAUDIENCIAHISTORICO",
                columns: table => new
                {
                    IDHISTORICOATA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDATA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDACORDO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAALTERACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TIPOALTERACAO = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    OBSERVACOES = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATAAUDIENCIAHISTORICO", x => x.IDHISTORICOATA);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIAHISTORICO_ACORDOS_IDACORDO",
                        column: x => x.IDACORDO,
                        principalTable: "ACORDOS",
                        principalColumn: "IDACORDO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIAHISTORICO_ATAAUDIENCIA_IDATA",
                        column: x => x.IDATA,
                        principalTable: "ATAAUDIENCIA",
                        principalColumn: "IDATA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ATAAUDIENCIAHISTORICO_USUARIOS_IDUSUARIO",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PAADMIN_HISTORICO",
                columns: table => new
                {
                    IDHISTORICOPAADMIN = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDPA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDRECLAMACAO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDUSUARIO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDLOCAIS = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAALTERACAO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TIPOALTERACAO = table.Column<string>(type: "VARCHAR(50)", unicode: false, maxLength: 250, nullable: false),
                    OBSERVACOES = table.Column<string>(type: "VARCHAR(255)", unicode: false, maxLength: 250, nullable: false),
                    DADOSANTES = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false),
                    DADOSDEPOIS = table.Column<string>(type: "VARCHAR(MAX)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PAADMIN_HISTORICO", x => x.IDHISTORICOPAADMIN);
                    table.ForeignKey(
                        name: "FK_PaAdminHistorico_Locais",
                        column: x => x.IDLOCAIS,
                        principalTable: "LOCAIS",
                        principalColumn: "IDLOCAIS",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaAdminHistorico_PaAdmin",
                        column: x => x.IDPA,
                        principalTable: "PAADMIN",
                        principalColumn: "IDPA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaAdminHistorico_Reclamacao",
                        column: x => x.IDRECLAMACAO,
                        principalTable: "RECLAMACAO",
                        principalColumn: "IDRECLAMACAO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaAdminHistorico_Usuario",
                        column: x => x.IDUSUARIO,
                        principalTable: "USUARIOS",
                        principalColumn: "IDUSUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ARTIGO_ATENDIMENTOIDATENDIMENTO",
                table: "ARTIGO",
                column: "ATENDIMENTOIDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_ARTIGO_RECLAMACAOIDRECLAMACAO",
                table: "ARTIGO",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIA_IDACORDO",
                table: "ATAAUDIENCIA",
                column: "IDACORDO");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIA_IDCONTROLEATA",
                table: "ATAAUDIENCIA",
                column: "IDCONTROLEATA");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIA_IDRECLAMACAO",
                table: "ATAAUDIENCIA",
                column: "IDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIA_IDSETORES",
                table: "ATAAUDIENCIA",
                column: "IDSETORES");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIA_IDUSUARIO",
                table: "ATAAUDIENCIA",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIAHISTORICO_IDACORDO",
                table: "ATAAUDIENCIAHISTORICO",
                column: "IDACORDO");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIAHISTORICO_IDATA",
                table: "ATAAUDIENCIAHISTORICO",
                column: "IDATA");

            migrationBuilder.CreateIndex(
                name: "IX_ATAAUDIENCIAHISTORICO_IDUSUARIO",
                table: "ATAAUDIENCIAHISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_ARTIGOIDARTIGO",
                table: "ATENDIMENTO",
                column: "ARTIGOIDARTIGO");

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_IDATENDIMENTOSTATUS",
                table: "ATENDIMENTO",
                column: "IDATENDIMENTOSTATUS");

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_IDCONTROLEATENDIMENTO",
                table: "ATENDIMENTO",
                column: "IDCONTROLEATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_IDUSUARIO",
                table: "ATENDIMENTO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_HISTORICO_IDATENDIMENTO",
                table: "ATENDIMENTO_HISTORICO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_HISTORICO_IDUSUARIO",
                table: "ATENDIMENTO_HISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_IDCONTROLEDENUNCIA",
                table: "DENUNCIA",
                column: "IDCONTROLEDENUNCIA");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_IDUSUARIO",
                table: "DENUNCIA",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_HISTORICO_CONTROLEDENUNCIAIDCONTROLEDENUNCIA",
                table: "DENUNCIA_HISTORICO",
                column: "CONTROLEDENUNCIAIDCONTROLEDENUNCIA");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_HISTORICO_EMPRESAIDPESSOA",
                table: "DENUNCIA_HISTORICO",
                column: "EMPRESAIDPESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_HISTORICO_GRUPOARTIGOSDENUNCIAID",
                table: "DENUNCIA_HISTORICO",
                column: "GRUPOARTIGOSDENUNCIAID");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_HISTORICO_IDDENUNCIA",
                table: "DENUNCIA_HISTORICO",
                column: "IDDENUNCIA");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_HISTORICO_IDUSUARIO",
                table: "DENUNCIA_HISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_DENUNCIA_HISTORICO_RECLAMANTEIDPESSOA",
                table: "DENUNCIA_HISTORICO",
                column: "RECLAMANTEIDPESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_ENDERECO_IDPESSOA",
                table: "ENDERECO",
                column: "IDPESSOA",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FAILEDLOGINATTEMPTS_IDUSUARIO",
                table: "FAILEDLOGINATTEMPTS",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_FOTOS_IDUSUARIO",
                table: "FOTOS",
                column: "IDUSUARIO",
                unique: true,
                filter: "[IDUSUARIO] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOARTIGOSATENDIMENTO_IDARTIGO",
                table: "GRUPOARTIGOSATENDIMENTO",
                column: "IDARTIGO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOARTIGOSATENDIMENTO_IDATENDIMENTO",
                table: "GRUPOARTIGOSATENDIMENTO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOARTIGOSATENDIMENTO_RECLAMACAOIDRECLAMACAO",
                table: "GRUPOARTIGOSATENDIMENTO",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOARTIGOSDENUNCIA_IDARTIGO",
                table: "GRUPOARTIGOSDENUNCIA",
                column: "IDARTIGO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOARTIGOSDENUNCIA_IDDENUNCIA",
                table: "GRUPOARTIGOSDENUNCIA",
                column: "IDDENUNCIA");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPONIVEL_IDNIVEL",
                table: "GRUPONIVEL",
                column: "IDNIVEL");

            migrationBuilder.CreateIndex(
                name: "IX_GrupoReclamadas_PESSOAJURIDICAIDPESSOA",
                table: "GrupoReclamadas",
                column: "PESSOAJURIDICAIDPESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_GrupoReclamadas_RECLAMACAOIDRECLAMACAO",
                table: "GrupoReclamadas",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMADASATENDIMENTO_IDATENDIMENTO",
                table: "GRUPORECLAMADASATENDIMENTO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMADASATENDIMENTO_IDRECLAMADA",
                table: "GRUPORECLAMADASATENDIMENTO",
                column: "IDRECLAMADA");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMADASATENDIMENTO_RECLAMACAOIDRECLAMACAO",
                table: "GRUPORECLAMADASATENDIMENTO",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMADASDENUNCIA_IDDENUNCIA",
                table: "GRUPORECLAMADASDENUNCIA",
                column: "IDDENUNCIA");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMADASDENUNCIA_IDRECLAMADA",
                table: "GRUPORECLAMADASDENUNCIA",
                column: "IDRECLAMADA");

            migrationBuilder.CreateIndex(
                name: "IX_GrupoReclamantes_PESSOAFISICAIDPESSOA",
                table: "GrupoReclamantes",
                column: "PESSOAFISICAIDPESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_GrupoReclamantes_RECLAMACAOIDRECLAMACAO",
                table: "GrupoReclamantes",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTO_IDATENDIMENTO",
                table: "GRUPORECLAMANTESATENDIMENTO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTO_IDRECLAMANTE",
                table: "GRUPORECLAMANTESATENDIMENTO",
                column: "IDRECLAMANTE");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTO_RECLAMACAOIDRECLAMACAO",
                table: "GRUPORECLAMANTESATENDIMENTO",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTOFISICO_IDATENDIMENTO",
                table: "GRUPORECLAMANTESATENDIMENTOFISICO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTOFISICO_IDRECLAMANTE",
                table: "GRUPORECLAMANTESATENDIMENTOFISICO",
                column: "IDRECLAMANTE");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTOFISICO_RECLAMACAOIDRECLAMACAO",
                table: "GRUPORECLAMANTESATENDIMENTOFISICO",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTOPJ_IDATENDIMENTO",
                table: "GRUPORECLAMANTESATENDIMENTOPJ",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESATENDIMENTOPJ_IDRECLAMANTE",
                table: "GRUPORECLAMANTESATENDIMENTOPJ",
                column: "IDRECLAMANTE");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESDENUNCIA_IDDENUNCIA",
                table: "GRUPORECLAMANTESDENUNCIA",
                column: "IDDENUNCIA");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPORECLAMANTESDENUNCIA_IDRECLAMANTE",
                table: "GRUPORECLAMANTESDENUNCIA",
                column: "IDRECLAMANTE");

            migrationBuilder.CreateIndex(
                name: "IX_GrupoReclamantesPJ_PESSOAPJIDPESSOA",
                table: "GrupoReclamantesPJ",
                column: "PESSOAPJIDPESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_GrupoReclamantesPJ_RECLAMACAOIDRECLAMACAO",
                table: "GrupoReclamantesPJ",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOREPRESENTANTEATENDIMENTOJURIDICO_IDATENDIMENTO",
                table: "GRUPOREPRESENTANTEATENDIMENTOJURIDICO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOREPRESENTANTEATENDIMENTOJURIDICO_IDRECLAMADA",
                table: "GRUPOREPRESENTANTEATENDIMENTOJURIDICO",
                column: "IDRECLAMADA");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOREPRESENTANTEATENDIMENTOJURIDICO_RECLAMACAOIDRECLAMACAO",
                table: "GRUPOREPRESENTANTEATENDIMENTOJURIDICO",
                column: "RECLAMACAOIDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_GRUPOSETORES_IDSETOR",
                table: "GRUPOSETORES",
                column: "IDSETOR");

            migrationBuilder.CreateIndex(
                name: "IX_LOGINHISTORY_IDUSUARIO",
                table: "LOGINHISTORY",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICACAO_IDCONTROLENOTIFICACAO",
                table: "NOTIFICACAO",
                column: "IDCONTROLENOTIFICACAO");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICACAO_IDRECLAMACAO",
                table: "NOTIFICACAO",
                column: "IDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICACAO_IDUSUARIO",
                table: "NOTIFICACAO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICAOINTIMACAO_HISTORICO_IDCONTROLENOTIFICACAO",
                table: "NOTIFICAOINTIMACAO_HISTORICO",
                column: "IDCONTROLENOTIFICACAO");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICAOINTIMACAO_HISTORICO_IDRECLAMACAO",
                table: "NOTIFICAOINTIMACAO_HISTORICO",
                column: "IDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_NOTIFICAOINTIMACAO_HISTORICO_IDUSUARIO",
                table: "NOTIFICAOINTIMACAO_HISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_IDLOCAIS",
                table: "PAADMIN",
                column: "IDLOCAIS");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_IDRECLAMACAO",
                table: "PAADMIN",
                column: "IDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_IDUSUARIO",
                table: "PAADMIN",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_HISTORICO_IDLOCAIS",
                table: "PAADMIN_HISTORICO",
                column: "IDLOCAIS");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_HISTORICO_IDPA",
                table: "PAADMIN_HISTORICO",
                column: "IDPA");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_HISTORICO_IDRECLAMACAO",
                table: "PAADMIN_HISTORICO",
                column: "IDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_PAADMIN_HISTORICO_IDUSUARIO",
                table: "PAADMIN_HISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_EMAIL",
                table: "PESSOA",
                column: "EMAIL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_IDSEXO",
                table: "PESSOA",
                column: "IDSEXO");

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_HISTORICO_IDPESSOA",
                table: "PESSOA_HISTORICO",
                column: "IDPESSOA");

            migrationBuilder.CreateIndex(
                name: "IX_PESSOA_HISTORICO_IDUSUARIO",
                table: "PESSOA_HISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_RECLAMACAO_IDATENDIMENTO",
                table: "RECLAMACAO",
                column: "IDATENDIMENTO");

            migrationBuilder.CreateIndex(
                name: "IX_RECLAMACAO_IDCONTROLERECLAMACAO",
                table: "RECLAMACAO",
                column: "IDCONTROLERECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_RECLAMACAO_IDUSUARIO",
                table: "RECLAMACAO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_RECLAMACAO_HISTORICO_IDRECLAMACAO",
                table: "RECLAMACAO_HISTORICO",
                column: "IDRECLAMACAO");

            migrationBuilder.CreateIndex(
                name: "IX_RECLAMACAO_HISTORICO_IDUSUARIO",
                table: "RECLAMACAO_HISTORICO",
                column: "IDUSUARIO");

            migrationBuilder.CreateIndex(
                name: "IX_SEXO_NOMESEXO",
                table: "SEXO",
                column: "NOMESEXO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_IDPESSOA",
                table: "USUARIOS",
                column: "IDPESSOA",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ARTIGO_ATENDIMENTO_ATENDIMENTOIDATENDIMENTO",
                table: "ARTIGO",
                column: "ATENDIMENTOIDATENDIMENTO",
                principalTable: "ATENDIMENTO",
                principalColumn: "IDATENDIMENTO");

            migrationBuilder.AddForeignKey(
                name: "FK_ARTIGO_RECLAMACAO_RECLAMACAOIDRECLAMACAO",
                table: "ARTIGO",
                column: "RECLAMACAOIDRECLAMACAO",
                principalTable: "RECLAMACAO",
                principalColumn: "IDRECLAMACAO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ARTIGO_ATENDIMENTO_ATENDIMENTOIDATENDIMENTO",
                table: "ARTIGO");

            migrationBuilder.DropForeignKey(
                name: "FK_RECLAMACAO_ATENDIMENTO_IDATENDIMENTO",
                table: "RECLAMACAO");

            migrationBuilder.DropTable(
                name: "ATAAUDIENCIAHISTORICO");

            migrationBuilder.DropTable(
                name: "ATENDIMENTO_HISTORICO");

            migrationBuilder.DropTable(
                name: "DENUNCIA_HISTORICO");

            migrationBuilder.DropTable(
                name: "ENDERECO");

            migrationBuilder.DropTable(
                name: "FAILEDLOGINATTEMPTS");

            migrationBuilder.DropTable(
                name: "FOTOS");

            migrationBuilder.DropTable(
                name: "GRUPOARTIGOSATENDIMENTO");

            migrationBuilder.DropTable(
                name: "GRUPONIVEL");

            migrationBuilder.DropTable(
                name: "GrupoReclamadas");

            migrationBuilder.DropTable(
                name: "GRUPORECLAMADASATENDIMENTO");

            migrationBuilder.DropTable(
                name: "GRUPORECLAMADASDENUNCIA");

            migrationBuilder.DropTable(
                name: "GrupoReclamantes");

            migrationBuilder.DropTable(
                name: "GRUPORECLAMANTESATENDIMENTO");

            migrationBuilder.DropTable(
                name: "GRUPORECLAMANTESATENDIMENTOFISICO");

            migrationBuilder.DropTable(
                name: "GRUPORECLAMANTESATENDIMENTOPJ");

            migrationBuilder.DropTable(
                name: "GRUPORECLAMANTESDENUNCIA");

            migrationBuilder.DropTable(
                name: "GrupoReclamantesPJ");

            migrationBuilder.DropTable(
                name: "GRUPOREPRESENTANTEATENDIMENTOJURIDICO");

            migrationBuilder.DropTable(
                name: "GRUPOSETORES");

            migrationBuilder.DropTable(
                name: "LOGINHISTORY");

            migrationBuilder.DropTable(
                name: "NOTIFICACAO");

            migrationBuilder.DropTable(
                name: "NOTIFICAOINTIMACAO_HISTORICO");

            migrationBuilder.DropTable(
                name: "PAADMIN_HISTORICO");

            migrationBuilder.DropTable(
                name: "PESSOA_HISTORICO");

            migrationBuilder.DropTable(
                name: "RECLAMACAO_HISTORICO");

            migrationBuilder.DropTable(
                name: "RESULTADO");

            migrationBuilder.DropTable(
                name: "ATAAUDIENCIA");

            migrationBuilder.DropTable(
                name: "GRUPOARTIGOSDENUNCIA");

            migrationBuilder.DropTable(
                name: "NIVEL");

            migrationBuilder.DropTable(
                name: "CONTROLENOTIFICACAO");

            migrationBuilder.DropTable(
                name: "PAADMIN");

            migrationBuilder.DropTable(
                name: "ACORDOS");

            migrationBuilder.DropTable(
                name: "CONTROLEATA");

            migrationBuilder.DropTable(
                name: "SETORES");

            migrationBuilder.DropTable(
                name: "DENUNCIA");

            migrationBuilder.DropTable(
                name: "LOCAIS");

            migrationBuilder.DropTable(
                name: "CONTROLEDENUNCIA");

            migrationBuilder.DropTable(
                name: "ATENDIMENTO");

            migrationBuilder.DropTable(
                name: "ARTIGO");

            migrationBuilder.DropTable(
                name: "ATENDIMENTOSTATOS");

            migrationBuilder.DropTable(
                name: "CONTROLEATENDIMENTO");

            migrationBuilder.DropTable(
                name: "RECLAMACAO");

            migrationBuilder.DropTable(
                name: "CONTROLERECLAMACAO");

            migrationBuilder.DropTable(
                name: "USUARIOS");

            migrationBuilder.DropTable(
                name: "PESSOA");

            migrationBuilder.DropTable(
                name: "SEXO");
        }
    }
}
