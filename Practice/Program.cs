using Microsoft.EntityFrameworkCore;
using Practice.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => options.AddPolicy("corspolicy", build =>

{

    build.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();

}));

string connection = "Server=(localdb)\\MSSQLLocalDB;Database=bookshopDb;Trusted_Connection=True;";
builder.Services.AddDbContext<ApplicationContext>(options => options.UseSqlServer(connection));


builder.Services.AddControllers();


var app = builder.Build();


app.UseCors("corspolicy");

app.MapControllers();

app.Run();

/*
 Вам необходимо создать RESTful API для онлайн магазина книг, которое позволит пользователям просматривать доступные книги, добавлять их в корзину, оформлять заказы и просматривать историю своих заказов.
API должно предоставлять следующие конечные точки: 
 
1) Получение списка всех книг. 
2) Получение информации о конкретной книге по её ID. 
3) Добавление книги в корзину пользователя. 
4) Получение содержимого корзины пользователя. 
5) Оформление заказа на основе содержимого корзины.
6)  Получение истории заказов пользователя.
7) Реализуйте возможность поиска книг по различным параметрам, таким как название, автор, жанр и т.д.
 */