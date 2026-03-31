using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowAngularApp");
app.UseHttpsRedirection();

// Create database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudentDbContext>();
    db.Database.EnsureCreated();
}

// Student CRUD endpoints
var group = app.MapGroup("/api/students").WithName("Students");

// GET all students
group.MapGet("/", async (StudentDbContext db) =>
{
    var students = await db.Students.ToListAsync();
    return Results.Ok(students);
})
.WithName("GetAllStudents")
.Produces<List<Student>>();

// GET student by ID
group.MapGet("/{id}", async (int id, StudentDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null)
        return Results.NotFound(new { message = "Student not found" });
    return Results.Ok(student);
})
.WithName("GetStudentById")
.Produces<Student>();

// POST create student
group.MapPost("/", async (Student student, StudentDbContext db) =>
{
    // Validate DOB is not in future
    if (student.DOB > DateTime.Now)
        return Results.BadRequest(new { message = "Date of birth cannot be in the future" });

    db.Students.Add(student);
    await db.SaveChangesAsync();
    return Results.Created($"/api/students/{student.Id}", student);
})
.WithName("CreateStudent")
.Produces<Student>(StatusCodes.Status201Created);

// PUT update student
group.MapPut("/{id}", async (int id, Student inputStudent, StudentDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null)
        return Results.NotFound(new { message = "Student not found" });

    // Validate DOB is not in future
    if (inputStudent.DOB > DateTime.Now)
        return Results.BadRequest(new { message = "Date of birth cannot be in the future" });

    student.Name = inputStudent.Name;
    student.DOB = inputStudent.DOB;
    student.TotalMarks = inputStudent.TotalMarks;
    student.CGPA = inputStudent.CGPA;
    student.Mobile = inputStudent.Mobile;
    student.Address = inputStudent.Address;
    student.Email = inputStudent.Email;
    student.Course = inputStudent.Course;
    student.GraduationYear = inputStudent.GraduationYear;

    await db.SaveChangesAsync();
    return Results.Ok(student);
})
.WithName("UpdateStudent")
.Produces<Student>();

// DELETE student
group.MapDelete("/{id}", async (int id, StudentDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null)
        return Results.NotFound(new { message = "Student not found" });

    db.Students.Remove(student);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Student deleted successfully" });
})
.WithName("DeleteStudent");

app.Run();
