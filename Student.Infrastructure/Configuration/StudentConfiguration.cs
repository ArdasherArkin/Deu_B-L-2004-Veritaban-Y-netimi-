using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentApp.Domain;

namespace StudentApp.Infrastructure.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<StudentApp.Domain.Student>
{
    public void Configure(EntityTypeBuilder<StudentApp.Domain.Student> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Surname)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(s => s.Email)
               .IsRequired();

        // 👇 GradeBook Owned of Student
        builder.OwnsOne(s => s.GradeBook, gb =>
        {
            gb.OwnsMany(g => g.Lectures, l =>
            {
                l.WithOwner().HasForeignKey("StudentId");

                l.Property<int>("Id");
                l.HasKey("Id");

                l.Property(p => p.Name).IsRequired();
                l.Property(p => p.Credit).IsRequired();
                l.Property(p => p.Score).IsRequired();
            });
        });
    }
}