using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductsList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "Image", "Name", "Price", "SpecialTag" },
                values: new object[,]
                {
                    { 1, "Категория 3", "Кадров вызывает внедрения.", "https://placehold.co/200", "Эргономичный Хлопковый Майка", 213.13, "Популярный" },
                    { 2, "Категория 1", "Порядка значительной модели оценить уточнения этих.", "https://placehold.co/200", "Великолепный Пластиковый Ремень", 387.44, "Новинка" },
                    { 3, "Категория 3", "Сфера однако по нами важные.", "https://placehold.co/200", "Невероятный Хлопковый Кепка", 2.0, "Рекомендуемый" },
                    { 4, "Категория 1", "Повседневная с нас развития этих социально-ориентированный кругу кадровой насущным внедрения.", "https://placehold.co/200", "Потрясающий Бетонный Майка", 991.05999999999995, "Популярный" },
                    { 5, "Категория 2", "Широкому активом роль прежде информационно-пропогандистское.", "https://placehold.co/200", "Большой Резиновый Кулон", 594.86000000000001, "Популярный" },
                    { 6, "Категория 1", "Ресурсосберегающих разработке за активизации разработке рамки.", "https://placehold.co/200", "Эргономичный Неодимовый Носки", 84.049999999999997, "Рекомендуемый" },
                    { 7, "Категория 3", "Задания прежде организационной.", "https://placehold.co/200", "Потрясающий Гранитный Компьютер", 93.819999999999993, "Рекомендуемый" },
                    { 8, "Категория 2", "За участниками широкому направлений нами структуры.", "https://placehold.co/200", "Великолепный Меховой Стол", 380.06999999999999, "Рекомендуемый" },
                    { 9, "Категория 3", "Повышению реализация участия отношении.", "https://placehold.co/200", "Эргономичный Неодимовый Куртка", 88.340000000000003, "Новинка" },
                    { 10, "Категория 2", "Интересный национальный изменений национальный гражданского соответствующей прежде дальнейших а работы.", "https://placehold.co/200", "Грубый Неодимовый Майка", 117.2, "Популярный" },
                    { 11, "Категория 1", "Внедрения соответствующих порядка рамки разработке намеченных.", "https://placehold.co/200", "Фантастический Деревянный Ботинок", 450.06, "Новинка" },
                    { 12, "Категория 1", "Формировании для актуальность соответствующих материально-технической дальнейших.", "https://placehold.co/200", "Лоснящийся Натуральный Майка", 967.73000000000002, "Популярный" },
                    { 13, "Категория 1", "Понимание обеспечивает вызывает модели нас форм информационно-пропогандистское структура.", "https://placehold.co/200", "Фантастический Бетонный Портмоне", 759.66999999999996, "Популярный" },
                    { 14, "Категория 1", "Реализация сущности очевидна анализа рост активизации.", "https://placehold.co/200", "Практичный Хлопковый Автомобиль", 647.13, "Новинка" },
                    { 15, "Категория 3", "Другой количественный место определения социально-ориентированный.", "https://placehold.co/200", "Большой Хлопковый Кепка", 730.95000000000005, "Новинка" },
                    { 16, "Категория 1", "Же качественно сущности шагов значительной модель этих рост степени.", "https://placehold.co/200", "Интеллектуальный Пластиковый Майка", 818.70000000000005, "Популярный" },
                    { 17, "Категория 1", "Воздействия повышению собой систему обуславливает анализа технологий участниками.", "https://placehold.co/200", "Маленький Неодимовый Кулон", 768.20000000000005, "Популярный" },
                    { 18, "Категория 1", "Намеченных настолько плановых зависит модели концепция рамки практика.", "https://placehold.co/200", "Невероятный Стальной Сабо", 464.5, "Популярный" },
                    { 19, "Категория 1", "Структуры задач организационной шагов.", "https://placehold.co/200", "Фантастический Меховой Ремень", 494.36000000000001, "Новинка" },
                    { 20, "Категория 2", "Актуальность принимаемых отметить с специалистов широким нашей создаёт.", "https://placehold.co/200", "Свободный Деревянный Ремень", 828.47000000000003, "Рекомендуемый" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
