using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AccesoDatos.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Compra",
                columns: table => new
                {
                    CompraId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha = table.Column<DateTime>(nullable: false),
                    precioTotal = table.Column<decimal>(type: "money", nullable: false),
                    Discriminator = table.Column<string>(nullable: false),
                    impuestoImportacion = table.Column<decimal>(type: "money", nullable: true),
                    americaDelSur = table.Column<bool>(nullable: true),
                    descripcionSanitaria = table.Column<string>(nullable: true),
                    tasaArencelada = table.Column<decimal>(type: "money", nullable: true),
                    iva = table.Column<decimal>(type: "decimal", nullable: true),
                    flete = table.Column<bool>(nullable: true),
                    costoFlete = table.Column<decimal>(type: "money", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compra", x => x.CompraId);
                });

            migrationBuilder.CreateTable(
                name: "Iluminacion",
                columns: table => new
                {
                    IluminacionId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tipo = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Iluminacion", x => x.IluminacionId);
                });

            migrationBuilder.CreateTable(
                name: "Tipo",
                columns: table => new
                {
                    TipoId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(nullable: false),
                    descripcion = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tipo", x => x.TipoId);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mail = table.Column<string>(nullable: false),
                    password = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.UsuarioId);
                });

            migrationBuilder.CreateTable(
                name: "Planta",
                columns: table => new
                {
                    PlantaId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    descripcion = table.Column<string>(nullable: false),
                    nombreCientifico = table.Column<string>(nullable: false),
                    nombreVulgar = table.Column<string>(nullable: false),
                    ambiente = table.Column<string>(nullable: false),
                    alturaMaxima = table.Column<int>(nullable: false),
                    foto = table.Column<string>(nullable: false),
                    TipoId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Planta", x => x.PlantaId);
                    table.ForeignKey(
                        name: "FK_Planta_Tipo_TipoId",
                        column: x => x.TipoId,
                        principalTable: "Tipo",
                        principalColumn: "TipoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FichaCuidados",
                columns: table => new
                {
                    FichaCuidadosId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    frecuenciaRiego = table.Column<int>(nullable: false),
                    unidadRiego = table.Column<string>(nullable: true),
                    temperatura = table.Column<decimal>(type: "decimal(5, 2)", nullable: false),
                    IluminacionId = table.Column<int>(nullable: true),
                    PlantaId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FichaCuidados", x => x.FichaCuidadosId);
                    table.ForeignKey(
                        name: "FK_FichaCuidados_Iluminacion_IluminacionId",
                        column: x => x.IluminacionId,
                        principalTable: "Iluminacion",
                        principalColumn: "IluminacionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FichaCuidados_Planta_PlantaId",
                        column: x => x.PlantaId,
                        principalTable: "Planta",
                        principalColumn: "PlantaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemCompra",
                columns: table => new
                {
                    ItemCompraId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantaId = table.Column<int>(nullable: false),
                    CompraId = table.Column<int>(nullable: true),
                    cantidad = table.Column<int>(nullable: false),
                    precioUnitario = table.Column<decimal>(type: "money", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCompra", x => x.ItemCompraId);
                    table.ForeignKey(
                        name: "FK_ItemCompra_Compra_CompraId",
                        column: x => x.CompraId,
                        principalTable: "Compra",
                        principalColumn: "CompraId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemCompra_Planta_PlantaId",
                        column: x => x.PlantaId,
                        principalTable: "Planta",
                        principalColumn: "PlantaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FichaCuidados_IluminacionId",
                table: "FichaCuidados",
                column: "IluminacionId");

            migrationBuilder.CreateIndex(
                name: "IX_FichaCuidados_PlantaId",
                table: "FichaCuidados",
                column: "PlantaId",
                unique: true,
                filter: "[PlantaId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompra_CompraId",
                table: "ItemCompra",
                column: "CompraId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompra_PlantaId",
                table: "ItemCompra",
                column: "PlantaId");

            migrationBuilder.CreateIndex(
                name: "IX_Planta_TipoId",
                table: "Planta",
                column: "TipoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FichaCuidados");

            migrationBuilder.DropTable(
                name: "ItemCompra");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Iluminacion");

            migrationBuilder.DropTable(
                name: "Compra");

            migrationBuilder.DropTable(
                name: "Planta");

            migrationBuilder.DropTable(
                name: "Tipo");
        }
    }
}
