using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TUcasita_Backend.Migrations
{
    /// <inheritdoc />
    public partial class FixRelaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ciudades_Paises_PaisId_Pais",
                table: "Ciudades");

            migrationBuilder.DropForeignKey(
                name: "FK_PropiedadComodidades_Comodidades_ComodidadId_Comodidad",
                table: "PropiedadComodidades");

            migrationBuilder.DropForeignKey(
                name: "FK_PropiedadComodidades_Propiedades_PropiedadId_Propiedad",
                table: "PropiedadComodidades");

            migrationBuilder.DropForeignKey(
                name: "FK_Propiedades_Ciudades_CiudadId_Ciudad",
                table: "Propiedades");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_EstadosReserva_EstadoId_Estado",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioRoles_Roles_RolId_Rol",
                table: "UsuarioRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioRoles_Usuarios_UsuarioId_Usuario",
                table: "UsuarioRoles");

            migrationBuilder.DropIndex(
                name: "IX_UsuarioRoles_RolId_Rol",
                table: "UsuarioRoles");

            migrationBuilder.DropIndex(
                name: "IX_UsuarioRoles_UsuarioId_Usuario",
                table: "UsuarioRoles");

            migrationBuilder.DropIndex(
                name: "IX_Reservas_EstadoId_Estado",
                table: "Reservas");

            migrationBuilder.DropIndex(
                name: "IX_Propiedades_CiudadId_Ciudad",
                table: "Propiedades");

            migrationBuilder.DropIndex(
                name: "IX_PropiedadComodidades_ComodidadId_Comodidad",
                table: "PropiedadComodidades");

            migrationBuilder.DropIndex(
                name: "IX_PropiedadComodidades_PropiedadId_Propiedad",
                table: "PropiedadComodidades");

            migrationBuilder.DropIndex(
                name: "IX_Ciudades_PaisId_Pais",
                table: "Ciudades");

            migrationBuilder.DropColumn(
                name: "RolId_Rol",
                table: "UsuarioRoles");

            migrationBuilder.DropColumn(
                name: "UsuarioId_Usuario",
                table: "UsuarioRoles");

            migrationBuilder.DropColumn(
                name: "EstadoId_Estado",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "CiudadId_Ciudad",
                table: "Propiedades");

            migrationBuilder.DropColumn(
                name: "ComodidadId_Comodidad",
                table: "PropiedadComodidades");

            migrationBuilder.DropColumn(
                name: "PropiedadId_Propiedad",
                table: "PropiedadComodidades");

            migrationBuilder.DropColumn(
                name: "PaisId_Pais",
                table: "Ciudades");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRoles_Id_Rol",
                table: "UsuarioRoles",
                column: "Id_Rol");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_Id_Estado",
                table: "Reservas",
                column: "Id_Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_Id_Ciudad",
                table: "Propiedades",
                column: "Id_Ciudad");

            migrationBuilder.CreateIndex(
                name: "IX_PropiedadComodidades_Id_Comodidad",
                table: "PropiedadComodidades",
                column: "Id_Comodidad");

            migrationBuilder.CreateIndex(
                name: "IX_Ciudades_Id_Pais",
                table: "Ciudades",
                column: "Id_Pais");

            migrationBuilder.AddForeignKey(
                name: "FK_Ciudades_Paises_Id_Pais",
                table: "Ciudades",
                column: "Id_Pais",
                principalTable: "Paises",
                principalColumn: "Id_Pais",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropiedadComodidades_Comodidades_Id_Comodidad",
                table: "PropiedadComodidades",
                column: "Id_Comodidad",
                principalTable: "Comodidades",
                principalColumn: "Id_Comodidad",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropiedadComodidades_Propiedades_Id_Propiedad",
                table: "PropiedadComodidades",
                column: "Id_Propiedad",
                principalTable: "Propiedades",
                principalColumn: "Id_Propiedad",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Propiedades_Ciudades_Id_Ciudad",
                table: "Propiedades",
                column: "Id_Ciudad",
                principalTable: "Ciudades",
                principalColumn: "Id_Ciudad",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_EstadosReserva_Id_Estado",
                table: "Reservas",
                column: "Id_Estado",
                principalTable: "EstadosReserva",
                principalColumn: "Id_Estado",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioRoles_Roles_Id_Rol",
                table: "UsuarioRoles",
                column: "Id_Rol",
                principalTable: "Roles",
                principalColumn: "Id_Rol",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioRoles_Usuarios_Id_Usuario",
                table: "UsuarioRoles",
                column: "Id_Usuario",
                principalTable: "Usuarios",
                principalColumn: "Id_Usuario",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ciudades_Paises_Id_Pais",
                table: "Ciudades");

            migrationBuilder.DropForeignKey(
                name: "FK_PropiedadComodidades_Comodidades_Id_Comodidad",
                table: "PropiedadComodidades");

            migrationBuilder.DropForeignKey(
                name: "FK_PropiedadComodidades_Propiedades_Id_Propiedad",
                table: "PropiedadComodidades");

            migrationBuilder.DropForeignKey(
                name: "FK_Propiedades_Ciudades_Id_Ciudad",
                table: "Propiedades");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_EstadosReserva_Id_Estado",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioRoles_Roles_Id_Rol",
                table: "UsuarioRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioRoles_Usuarios_Id_Usuario",
                table: "UsuarioRoles");

            migrationBuilder.DropIndex(
                name: "IX_UsuarioRoles_Id_Rol",
                table: "UsuarioRoles");

            migrationBuilder.DropIndex(
                name: "IX_Reservas_Id_Estado",
                table: "Reservas");

            migrationBuilder.DropIndex(
                name: "IX_Propiedades_Id_Ciudad",
                table: "Propiedades");

            migrationBuilder.DropIndex(
                name: "IX_PropiedadComodidades_Id_Comodidad",
                table: "PropiedadComodidades");

            migrationBuilder.DropIndex(
                name: "IX_Ciudades_Id_Pais",
                table: "Ciudades");

            migrationBuilder.AddColumn<int>(
                name: "RolId_Rol",
                table: "UsuarioRoles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioId_Usuario",
                table: "UsuarioRoles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstadoId_Estado",
                table: "Reservas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CiudadId_Ciudad",
                table: "Propiedades",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ComodidadId_Comodidad",
                table: "PropiedadComodidades",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PropiedadId_Propiedad",
                table: "PropiedadComodidades",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PaisId_Pais",
                table: "Ciudades",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRoles_RolId_Rol",
                table: "UsuarioRoles",
                column: "RolId_Rol");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRoles_UsuarioId_Usuario",
                table: "UsuarioRoles",
                column: "UsuarioId_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_EstadoId_Estado",
                table: "Reservas",
                column: "EstadoId_Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_CiudadId_Ciudad",
                table: "Propiedades",
                column: "CiudadId_Ciudad");

            migrationBuilder.CreateIndex(
                name: "IX_PropiedadComodidades_ComodidadId_Comodidad",
                table: "PropiedadComodidades",
                column: "ComodidadId_Comodidad");

            migrationBuilder.CreateIndex(
                name: "IX_PropiedadComodidades_PropiedadId_Propiedad",
                table: "PropiedadComodidades",
                column: "PropiedadId_Propiedad");

            migrationBuilder.CreateIndex(
                name: "IX_Ciudades_PaisId_Pais",
                table: "Ciudades",
                column: "PaisId_Pais");

            migrationBuilder.AddForeignKey(
                name: "FK_Ciudades_Paises_PaisId_Pais",
                table: "Ciudades",
                column: "PaisId_Pais",
                principalTable: "Paises",
                principalColumn: "Id_Pais",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropiedadComodidades_Comodidades_ComodidadId_Comodidad",
                table: "PropiedadComodidades",
                column: "ComodidadId_Comodidad",
                principalTable: "Comodidades",
                principalColumn: "Id_Comodidad",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropiedadComodidades_Propiedades_PropiedadId_Propiedad",
                table: "PropiedadComodidades",
                column: "PropiedadId_Propiedad",
                principalTable: "Propiedades",
                principalColumn: "Id_Propiedad",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Propiedades_Ciudades_CiudadId_Ciudad",
                table: "Propiedades",
                column: "CiudadId_Ciudad",
                principalTable: "Ciudades",
                principalColumn: "Id_Ciudad",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_EstadosReserva_EstadoId_Estado",
                table: "Reservas",
                column: "EstadoId_Estado",
                principalTable: "EstadosReserva",
                principalColumn: "Id_Estado",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioRoles_Roles_RolId_Rol",
                table: "UsuarioRoles",
                column: "RolId_Rol",
                principalTable: "Roles",
                principalColumn: "Id_Rol",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioRoles_Usuarios_UsuarioId_Usuario",
                table: "UsuarioRoles",
                column: "UsuarioId_Usuario",
                principalTable: "Usuarios",
                principalColumn: "Id_Usuario",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
