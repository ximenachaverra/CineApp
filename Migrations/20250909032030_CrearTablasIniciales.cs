using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CineApp.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablasIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calificaciones_AspNetUsers_UsuarioId",
                table: "Calificaciones");

            migrationBuilder.DropIndex(
                name: "IX_Calificaciones_UsuarioId",
                table: "Calificaciones");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Calificaciones");

            migrationBuilder.RenameColumn(
                name: "Puntuacion",
                table: "Calificaciones",
                newName: "Puntaje");

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "Calificaciones",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Usuario",
                table: "Calificaciones",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Peliculas",
                columns: new[] { "Id", "Director", "Genero", "PosterUrl", "Sinopsis", "Titulo" },
                values: new object[,]
                {
                    { 1, "Director A", "Acción", "https://via.placeholder.com/300x450?text=1", "Una aventura épica...", "La Aventura 1" },
                    { 2, "Director B", "Romance", "https://via.placeholder.com/300x450?text=2", "Una historia romántica...", "Romance en la Ciudad" },
                    { 3, "Director C", "Misterio", "https://via.placeholder.com/300x450?text=3", "Un misterio que atrapa...", "Misterio Nocturno" },
                    { 4, "Director D", "Comedia", "https://via.placeholder.com/300x450?text=4", "Risas aseguradas...", "Comedia Casual" },
                    { 5, "Director E", "Ciencia Ficción", "https://via.placeholder.com/300x450?text=5", "Tecnología y futuro...", "Ciencia Ficción X" },
                    { 6, "Director F", "Drama", "https://via.placeholder.com/300x450?text=6", "Emociones al límite...", "Drama Intenso" },
                    { 7, "Director G", "Animación", "https://via.placeholder.com/300x450?text=7", "Diversión para toda la familia...", "Animación Feliz" },
                    { 8, "Director H", "Thriller", "https://via.placeholder.com/300x450?text=8", "Suspenso y tensión...", "Thriller No.8" },
                    { 9, "Director I", "Documental", "https://via.placeholder.com/300x450?text=9", "Historia real contada...", "Documental Real" },
                    { 10, "Director J", "Acción", "https://via.placeholder.com/300x450?text=10", "Héroes y viajes...", "Aventura Épica" },
                    { 11, "Director K", "Romance", "https://via.placeholder.com/300x450?text=11", "Amor contra todo...", "Historia de Amor 2" },
                    { 12, "Director L", "Fantasía", "https://via.placeholder.com/300x450?text=12", "Mundos imaginarios...", "Fantasía Mágica" },
                    { 13, "Director M", "Suspenso", "https://via.placeholder.com/300x450?text=13", "Un final inesperado...", "Suspenso Final" },
                    { 14, "Director N", "Comedia", "https://via.placeholder.com/300x450?text=14", "Risas y corazones...", "Comedia Romántica" },
                    { 15, "Director O", "Indie", "https://via.placeholder.com/300x450?text=15", "Cine independiente...", "Indie Reflexión" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Peliculas",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "Calificaciones");

            migrationBuilder.DropColumn(
                name: "Usuario",
                table: "Calificaciones");

            migrationBuilder.RenameColumn(
                name: "Puntaje",
                table: "Calificaciones",
                newName: "Puntuacion");

            migrationBuilder.AddColumn<string>(
                name: "UsuarioId",
                table: "Calificaciones",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_UsuarioId",
                table: "Calificaciones",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Calificaciones_AspNetUsers_UsuarioId",
                table: "Calificaciones",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
