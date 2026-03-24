
using LibraryMgmt_2_Api.Data;
using LibraryMgmt_2_Api.Repositories;

namespace LibraryMgmt_2_Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Add services to the container
            builder.Services.AddScoped<ISeatAssignmentService, SeatAssignmentService>();

            builder.Services.AddControllers();
            builder.Services.AddScoped<ILibraryRepository, LibraryRepository>();

            builder.Services.AddSingleton<DapperContext>();
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();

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


            app.UseStaticFiles();
            app.MapControllers();

            app.Run();
        }
    }
}
