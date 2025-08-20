using Microsoft.EntityFrameworkCore;

using HYS.Data;

using HYS.Data.Repositories;
using HYS.Core.Abstractions;
using HYS.Service.Services;

namespace HYS.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IUsersService, UsersService>();
            builder.Services.AddScoped<IUsersRepository, UsersRepository>();
            builder.Services.AddScoped<IMeetingsService, MeetingsService>();
            builder.Services.AddScoped<IMeetingsRepository, MeetingsRepository>();
            builder.Services.AddScoped<IMeetingSchedulerService, MeetingSchedulerService>();
            builder.Services.AddScoped<IMeetingSchedulerRepository, MeetingSchedulerRepository>();
            builder.Services.AddDbContext<MeetingDbContext>(options =>
                options.UseInMemoryDatabase("MeetingDb"));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
